namespace EngineeringBim.Application.Features.StoryViews;

public sealed record StoryViewResolution(IReadOnlyList<PlannedStoryView> Views, IReadOnlyList<string> Problems, IReadOnlyList<string> Warnings);

/// <summary>ADR-036: turns the file into views with their boxes. Nothing is assumed for a missing value.</summary>
public static class StoryViewResolver
{
    public const int MaximumScale = 24000; // limit of the Revit API
    private const string InvalidNameCharacters = @"\:{}[]|;<>?`~";

    public static StoryViewResolution Resolve(StoryViewConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        configuration.ValidateStructure();
        var problems = FindProblems(configuration).ToArray();
        if (problems.Length > 0) return new([], problems, []);

        int scale = configuration.Scale!.Value;
        var area = configuration.Area!;
        double x = area.OriginXMillimeters!.Value, y = area.OriginYMillimeters!.Value, margin = area.MarginMillimeters!.Value;
        double endX = x + area.WidthMillimeters!.Value, endY = y + area.DepthMillimeters!.Value;
        var crop = new ModelBox(x - margin, y - margin, 0, endX + margin, endY + margin, 0);

        var views = new List<PlannedStoryView>();
        foreach (var story in configuration.Stories!)
        {
            double elevation = story.ProjectElevationMillimeters!.Value, clip = story.ClipHeightMillimeters!.Value;
            if (story.FloorPlanName is not null)
                views.Add(new(StoryViewKind.FloorPlan, story.Code!, story.FloorPlanName, scale, crop with { MinZ = elevation, MaxZ = elevation + clip },
                    story.Level, story.CutHeightMillimeters!.Value, clip));
            if (story.View3DName is not null)
                views.Add(new(StoryViewKind.View3D, story.Code!, story.View3DName, scale,
                    crop with { MinZ = elevation - story.BelowLevelMillimeters!.Value, MaxZ = elevation + clip }));
        }

        if (configuration.Heights is { } heights)
            crop = crop with { MinZ = heights.BottomProjectElevationMillimeters!.Value, MaxZ = heights.TopProjectElevationMillimeters!.Value };
        foreach (var section in configuration.Sections ?? [])
        {
            var look = ParseLook(section.LookTo)!.Value;
            double plane = (IsAlongX(look) ? x : y) + section.PositionMillimeters!.Value;
            views.Add(new(StoryViewKind.Section, section.Code!, section.Name!, scale, StartAt(crop, look, plane), Look: look));
        }
        foreach (var elevation in configuration.Elevations ?? [])
        {
            // Half the margin keeps the marker outside the building and inside the crop of the floor plan.
            var look = ParseLook(elevation.LookTo)!.Value;
            double plane = look switch
            {
                LookDirection.PositiveX => x - margin / 2,
                LookDirection.NegativeX => endX + margin / 2,
                LookDirection.PositiveY => y - margin / 2,
                _ => endY + margin / 2
            };
            views.Add(new(StoryViewKind.Elevation, elevation.Code!, elevation.Name!, scale, StartAt(crop, look, plane), Look: look,
                PlaneToleranceMillimeters: margin / 2));
        }
        return new(views, [], [.. FindOverlappingClips(configuration.Stories!)]);
    }

    public static bool IsAlongX(LookDirection look) => look is LookDirection.PositiveX or LookDirection.NegativeX;

    private static LookDirection? ParseLook(string? value) => value switch
    {
        "+X" => LookDirection.PositiveX,
        "-X" => LookDirection.NegativeX,
        "+Y" => LookDirection.PositiveY,
        "-Y" => LookDirection.NegativeY,
        _ => null
    };

    private static ModelBox StartAt(ModelBox box, LookDirection look, double plane) => look switch
    {
        LookDirection.PositiveX => box with { MinX = plane },
        LookDirection.NegativeX => box with { MaxX = plane },
        LookDirection.PositiveY => box with { MinY = plane },
        _ => box with { MaxY = plane }
    };

    private static IEnumerable<string> FindProblems(StoryViewConfiguration configuration)
    {
        var stories = configuration.Stories!;
        var sections = configuration.Sections ?? [];
        var elevations = configuration.Elevations ?? [];
        var area = configuration.Area!;

        if (configuration.Scale is not (>= 1 and <= MaximumScale)) yield return $"Informe em scale a escala entre 1 e {MaximumScale}. Para 1:50, use 50.";
        if (!IsFinite(area.OriginXMillimeters) || !IsFinite(area.OriginYMillimeters)) yield return "Informe a origem da área em X e Y.";
        if (!IsPositive(area.WidthMillimeters) || !IsPositive(area.DepthMillimeters)) yield return "A largura e a profundidade da área devem ser maiores que zero.";
        if (!IsPositive(area.MarginMillimeters)) yield return "A margem da área deve ser maior que zero.";

        foreach (var story in stories)
        {
            string label = $"Pavimento {story.Code}";
            if (string.IsNullOrWhiteSpace(story.Level)) yield return $"{label}: informe o nível.";
            if (!IsFinite(story.ProjectElevationMillimeters)) yield return $"{label}: informe a cota do nível.";
            if (story.FloorPlanName is null && story.View3DName is null) yield return $"{label}: informe o nome da planta, da vista 3D ou das duas.";
            if (!IsPositive(story.ClipHeightMillimeters)) yield return $"{label}: a altura do recorte deve ser maior que zero.";
            else if (story.FloorPlanName is not null && !(story.CutHeightMillimeters > 0 && story.CutHeightMillimeters <= story.ClipHeightMillimeters))
                yield return $"{label}: a altura de corte da planta deve ser maior que zero e não pode passar da altura do recorte.";
            if (story.View3DName is not null && !(IsFinite(story.BelowLevelMillimeters) && story.BelowLevelMillimeters >= 0))
                yield return $"{label}: informe quanto a vista 3D mostra abaixo do nível. Use 0 para começar no nível.";
        }

        if (sections.Length + elevations.Length > 0
            && !(IsFinite(configuration.Heights?.BottomProjectElevationMillimeters) && IsFinite(configuration.Heights?.TopProjectElevationMillimeters)
                && configuration.Heights!.TopProjectElevationMillimeters > configuration.Heights.BottomProjectElevationMillimeters))
            yield return "Cortes e elevações exigem heights com a cota inferior menor que a superior.";
        foreach (var section in sections)
        {
            if (ParseLook(section.LookTo) is not { } look) yield return $"Corte {section.Code}: lookTo deve ser +X, -X, +Y ou -Y.";
            else if (!(section.PositionMillimeters > 0 && section.PositionMillimeters < (IsAlongX(look) ? area.WidthMillimeters : area.DepthMillimeters)))
                yield return $"Corte {section.Code}: a posição deve ficar dentro da área.";
        }
        foreach (var elevation in elevations)
            if (ParseLook(elevation.LookTo) is null) yield return $"Elevação {elevation.Code}: lookTo deve ser +X, -X, +Y ou -Y.";
        if (elevations.Length > 0 && stories.All(story => story.FloorPlanName is null))
            yield return "Elevações exigem pelo menos uma planta no arquivo, que recebe o símbolo da elevação.";

        foreach (var (list, codes) in new[] { ("stories", stories.Select(item => item.Code)), ("sections", sections.Select(item => item.Code)), ("elevations", elevations.Select(item => item.Code)) })
        {
            if (codes.Any(code => string.IsNullOrEmpty(code) || !code.All(char.IsAsciiLetterOrDigit)))
                yield return $"Os códigos de {list} são obrigatórios e aceitam só letras sem acento e números.";
            if (FindRepeated(codes) is { } repeated) yield return $"O código {repeated} está repetido em {list}.";
        }
        if (FindRepeated(stories.Select(story => story.Level)) is { } level) yield return $"O nível {level} está repetido em stories.";

        string?[] names = [.. stories.SelectMany(story => new[] { story.FloorPlanName, story.View3DName }).Where(name => name is not null),
            .. sections.Select(item => item.Name), .. elevations.Select(item => item.Name)];
        foreach (var name in names.Where(name => !IsValidName(name))) yield return $"O nome de vista \"{name}\" está vazio ou tem caracteres que o Revit não aceita.";
        if (FindRepeated(names) is { } repeatedName) yield return $"O nome de vista {repeatedName} está repetido.";
    }

    private static IEnumerable<string> FindOverlappingClips(StoryViewStory[] stories)
    {
        var ordered = stories.OrderBy(story => story.ProjectElevationMillimeters).ToArray();
        return ordered.Zip(ordered.Skip(1))
            .Where(pair => pair.First.ProjectElevationMillimeters + pair.First.ClipHeightMillimeters > pair.Second.ProjectElevationMillimeters + StoryViewPlanner.ToleranceMillimeters)
            .Select(pair => $"O recorte de {pair.First.Level} passa do nível {pair.Second.Level}. A vista 3D mostrará parte do pavimento de cima.");
    }

    private static string? FindRepeated(IEnumerable<string?> values) =>
        values.Where(value => value is not null).GroupBy(value => value, StringComparer.OrdinalIgnoreCase).FirstOrDefault(group => group.Count() > 1)?.Key;

    private static bool IsValidName(string? name) => !string.IsNullOrWhiteSpace(name) && name == name.Trim()
        && !name.Any(char.IsControl) && name.IndexOfAny(InvalidNameCharacters.ToCharArray()) < 0;

    private static bool IsFinite(double? value) => value is { } number && double.IsFinite(number);
    private static bool IsPositive(double? value) => IsFinite(value) && value > 0;
}

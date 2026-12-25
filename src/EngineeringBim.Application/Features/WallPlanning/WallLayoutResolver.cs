namespace EngineeringBim.Application.Features.WallPlanning;

/// <summary>Turns the measures into wall axes. Collects every problem, so the user can fix the file at once.</summary>
public static class WallLayoutResolver
{
    public const double ToleranceMillimeters = 1;
    private const string CharactersRefusedByRevit = @"\:{}[]|;<>?`~";

    private sealed record Line(string Id, bool IsVertical, string WallType, double Thickness, double Position)
    {
        public double Near => Position - Thickness / 2;
        public double Far => Position + Thickness / 2;
    }

    private sealed record Segment(string Mark, Line Line, Line Start, Line End);

    public static WallLayoutResult Resolve(WallPlanConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        configuration.ValidateStructure();
        var problems = new List<string>();
        CheckGeneralData(configuration, problems);
        var thicknesses = ReadThicknesses(configuration.WallTypes!, problems);
        CheckUnique(configuration.VerticalLines!.Concat(configuration.HorizontalLines!).Select(line => line.Id), "Linha", problems);
        CheckUnique(configuration.Walls!.Select(wall => wall.Mark), "Parede", problems);
        CheckUnique((configuration.Openings ?? []).Select(opening => opening.Mark), "Vão", problems);
        if (problems.Count > 0) return new(null, problems);

        var lines = ResolveLines(configuration.VerticalLines!, true, configuration.Origin!.XMillimeters!.Value, thicknesses, problems)
            .Concat(ResolveLines(configuration.HorizontalLines!, false, configuration.Origin.YMillimeters!.Value, thicknesses, problems))
            .ToDictionary(line => line.Id, StringComparer.OrdinalIgnoreCase);
        if (problems.Count > 0) return new(null, problems);

        var segments = configuration.Walls!.Select(wall => ResolveSegment(wall, lines, problems)).OfType<Segment>().ToArray();
        CheckOverlappingWalls(segments, problems);
        if (problems.Count > 0) return new(null, problems);

        double height = configuration.WallHeightMillimeters!.Value;
        var openings = ResolveOpenings(configuration.Openings ?? [], segments, lines, height, problems);
        if (problems.Count > 0) return new(null, problems);

        return new(BuildLayout(configuration, lines.Values, segments, openings, height), []);
    }

    private static void CheckGeneralData(WallPlanConfiguration configuration, List<string> problems)
    {
        if (!IsFinite(configuration.Origin?.XMillimeters) || !IsFinite(configuration.Origin?.YMillimeters))
            problems.Add("Informe a origem X e Y em milímetros.");
        if (string.IsNullOrWhiteSpace(configuration.BaseLevel)) problems.Add("Informe o nível de base.");
        if (string.IsNullOrWhiteSpace(configuration.Phase)) problems.Add("Informe a fase das paredes.");
        if (!IsPositive(configuration.WallHeightMillimeters)) problems.Add("Informe a altura das paredes, maior que zero.");
        if (IsInvalidTotal(configuration.Checks?.TotalWidthMillimeters) || IsInvalidTotal(configuration.Checks?.TotalDepthMillimeters))
            problems.Add("As medidas totais para conferência devem ser maiores que zero.");
    }

    private static Dictionary<string, double> ReadThicknesses(WallPlanType[] types, List<string> problems)
    {
        CheckUnique(types.Select(type => type.Name), "Tipo de parede", problems);
        foreach (var type in types.Where(type => HasCharactersRefusedByRevit(type.Name)))
            problems.Add($"Tipo de parede {type.Name}: o nome tem caracteres que o Revit não aceita.");
        foreach (var type in types.Where(type => !IsPositive(type.ThicknessMillimeters)))
            problems.Add($"Tipo de parede {type.Name}: informe a espessura, maior que zero.");
        return problems.Count > 0 ? [] : types.ToDictionary(type => type.Name!, type => type.ThicknessMillimeters!.Value, StringComparer.OrdinalIgnoreCase);
    }

    internal static bool HasCharactersRefusedByRevit(string? name) => name?.IndexOfAny(CharactersRefusedByRevit.ToCharArray()) >= 0;

    internal static void CheckUnique(IEnumerable<string?> names, string label, List<string> problems)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in names)
        {
            if (IsInvalidName(name))
                problems.Add($"{label} sem nome ou com nome inválido.");
            else if (!seen.Add(name!)) problems.Add($"{label} {name}: nome repetido.");
        }
    }

    internal static bool IsInvalidName(string? name) => string.IsNullOrWhiteSpace(name) || name != name.Trim() || name.Any(char.IsControl);

    private static List<Line> ResolveLines(WallPlanLine[] definitions, bool isVertical, double origin,
        Dictionary<string, double> thicknesses, List<string> problems)
    {
        var direction = isVertical ? "verticais" : "horizontais";
        if (definitions.Count(line => line.From is null) != 1)
            problems.Add($"As linhas {direction} precisam de exatamente uma linha inicial, sem referência.");
        foreach (var line in definitions) CheckLine(line, definitions, thicknesses, problems);
        if (problems.Count > 0) return [];

        var resolved = new Dictionary<string, Line>(StringComparer.OrdinalIgnoreCase);
        var pending = definitions.ToList();
        while (pending.Count > 0)
        {
            var ready = pending.Where(line => line.From is null || resolved.ContainsKey(line.From)).ToArray();
            if (ready.Length == 0)
            {
                problems.Add($"Referência circular entre as linhas {string.Join(", ", pending.Select(line => line.Id))}.");
                return [];
            }
            foreach (var line in ready)
            {
                double thickness = thicknesses[line.WallType!];
                double near = line.From is null ? origin : resolved[line.From].Far + line.ClearMillimeters!.Value;
                resolved.Add(line.Id!, new(line.Id!, isVertical, line.WallType!, thickness, near + thickness / 2));
                pending.Remove(line);
            }
        }
        return [.. resolved.Values];
    }

    private static void CheckLine(WallPlanLine line, WallPlanLine[] sameDirection, Dictionary<string, double> thicknesses, List<string> problems)
    {
        if (line.WallType is null || !thicknesses.ContainsKey(line.WallType))
            problems.Add($"Linha {line.Id}: o tipo de parede não está na lista de tipos.");
        if (line.From is null)
        {
            if (line.ClearMillimeters is not null) problems.Add($"Linha {line.Id}: há vão livre, mas falta a linha de referência.");
            return;
        }
        if (!sameDirection.Any(other => SameName(other.Id, line.From)))
            problems.Add($"Linha {line.Id}: a referência {line.From} não existe na mesma direção.");
        if (!IsPositive(line.ClearMillimeters)) problems.Add($"Linha {line.Id}: informe o vão livre, maior que zero.");
    }

    private static Segment? ResolveSegment(WallPlanWall wall, Dictionary<string, Line> lines, List<string> problems)
    {
        if (Find(lines, wall.Line) is not { } line || Find(lines, wall.Start) is not { } start || Find(lines, wall.End) is not { } end)
        {
            problems.Add($"Parede {wall.Mark}: linha não encontrada.");
            return null;
        }
        if (start.IsVertical == line.IsVertical || end.IsVertical == line.IsVertical)
        {
            problems.Add($"Parede {wall.Mark}: início e fim devem ser linhas perpendiculares à linha {line.Id}.");
            return null;
        }
        if (start.Position > end.Position) (start, end) = (end, start);
        if (end.Near - start.Far <= ToleranceMillimeters)
        {
            problems.Add($"Parede {wall.Mark}: não há comprimento livre entre {start.Id} e {end.Id}.");
            return null;
        }
        return new(wall.Mark!, line, start, end);
    }

    private static void CheckOverlappingWalls(Segment[] segments, List<string> problems)
    {
        // Pairwise is fine: one floor has tens of walls.
        for (int i = 0; i < segments.Length; i++)
            foreach (var other in segments.Skip(i + 1).Where(other => other.Line.IsVertical == segments[i].Line.IsVertical))
                if (Overlaps(segments[i].Line.Near, segments[i].Line.Far, other.Line.Near, other.Line.Far)
                    && Overlaps(segments[i].Start.Position, segments[i].End.Position, other.Start.Position, other.End.Position))
                    problems.Add($"Paredes {segments[i].Mark} e {other.Mark}: ocupam o mesmo lugar.");
    }

    private static ILookup<string, LayoutOpening> ResolveOpenings(WallPlanOpening[] definitions, Segment[] segments,
        Dictionary<string, Line> lines, double wallHeight, List<string> problems)
    {
        var accepted = new List<(Segment Wall, LayoutOpening Opening)>();
        foreach (var definition in definitions)
        {
            var wall = segments.FirstOrDefault(segment => SameName(segment.Mark, definition.Wall));
            var opening = wall is null ? null : ResolveOpening(definition, wall, lines);
            var problem = wall is null ? $"a parede {definition.Wall} não existe"
                : opening is null ? "informe uma linha perpendicular à parede e medidas válidas"
                : FindOpeningProblem(opening, wall, segments, wallHeight, accepted);
            if (problem is not null) problems.Add($"Vão {definition.Mark}: {problem}.");
            else accepted.Add((wall!, opening!));
        }
        return accepted.ToLookup(item => item.Wall.Mark, item => item.Opening);
    }

    private static LayoutOpening? ResolveOpening(WallPlanOpening definition, Segment wall, Dictionary<string, Line> lines)
    {
        if (Find(lines, definition.FromLine) is not { } from || from.IsVertical == wall.Line.IsVertical
            || !IsZeroOrMore(definition.ClearMillimeters) || !IsZeroOrMore(definition.SillMillimeters)
            || !IsPositive(definition.WidthMillimeters) || !IsPositive(definition.HeightMillimeters)) return null;
        double start = from.Far + definition.ClearMillimeters!.Value - wall.Start.Position;
        return new(definition.Mark!, start, definition.WidthMillimeters!.Value, definition.HeightMillimeters!.Value, definition.SillMillimeters!.Value);
    }

    private static string? FindOpeningProblem(LayoutOpening opening, Segment wall, Segment[] segments, double wallHeight,
        List<(Segment Wall, LayoutOpening Opening)> accepted)
    {
        double start = wall.Start.Position + opening.StartMillimeters, end = wall.Start.Position + opening.EndMillimeters;
        if (start < wall.Start.Position || end > wall.End.Position) return $"sai do comprimento da parede {wall.Mark}";
        if (opening.TopMillimeters > wallHeight) return $"passa da altura da parede {wall.Mark}";
        var crossing = segments.FirstOrDefault(other => Meets(other, wall) && Overlaps(start, end, other.Line.Near, other.Line.Far));
        if (crossing is not null) return $"fica no encontro com a parede {crossing.Mark}";
        var overlapped = accepted.FirstOrDefault(item => item.Wall == wall
            && Overlaps(opening.StartMillimeters, opening.EndMillimeters, item.Opening.StartMillimeters, item.Opening.EndMillimeters)
            && Overlaps(opening.SillMillimeters, opening.TopMillimeters, item.Opening.SillMillimeters, item.Opening.TopMillimeters));
        return overlapped.Opening is null ? null : $"ocupa o mesmo lugar do vão {overlapped.Opening.Mark}";
    }

    private static WallLayout BuildLayout(WallPlanConfiguration configuration, IEnumerable<Line> lines, Segment[] segments,
        ILookup<string, LayoutOpening> openings, double height)
    {
        var all = lines.ToArray();
        double width = Extent(all.Where(line => line.IsVertical)), depth = Extent(all.Where(line => !line.IsVertical));
        return new([.. segments.Select(segment => ToWall(segment, height, [.. openings[segment.Mark]]))], width, depth,
            width - configuration.Checks?.TotalWidthMillimeters, depth - configuration.Checks?.TotalDepthMillimeters, FindFreeEnds(segments),
            [.. all.Select(line => new LayoutLine(line.Id, line.IsVertical, line.Position, line.Thickness))]);
    }

    private static LayoutWall ToWall(Segment segment, double height, LayoutOpening[] openings)
    {
        var (line, start, end) = (segment.Line, segment.Start.Position, segment.End.Position);
        return line.IsVertical
            ? new(segment.Mark, line.WallType, line.Thickness, height, line.Position, start, line.Position, end, openings)
            : new(segment.Mark, line.WallType, line.Thickness, height, start, line.Position, end, line.Position, openings);
    }

    private static string[] FindFreeEnds(Segment[] segments) =>
        [.. segments.SelectMany(wall => new[] { wall.Start, wall.End }
            .Where(end => !segments.Any(other => other.Line == end && Meets(other, wall))
                && !segments.Any(other => other != wall && other.Line == wall.Line && (other.Start == end || other.End == end)))
            .Select(end => $"Parede {wall.Mark}: a ponta na linha {end.Id} não encontra outra parede do arquivo e termina no eixo da linha."))];

    // A perpendicular wall meets this one when it reaches the band of this wall, at an end or in the middle.
    private static bool Meets(Segment other, Segment wall) => other.Line.IsVertical != wall.Line.IsVertical
        && other.Start.Position <= wall.Line.Far && other.End.Position >= wall.Line.Near
        && other.Line.Position >= wall.Start.Position && other.Line.Position <= wall.End.Position;

    private static double Extent(IEnumerable<Line> lines)
    {
        var sameDirection = lines.ToArray();
        return sameDirection.Max(line => line.Far) - sameDirection.Min(line => line.Near);
    }

    private static Line? Find(Dictionary<string, Line> lines, string? id) => id is null ? null : lines.GetValueOrDefault(id);
    private static bool SameName(string? left, string? right) => string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
    private static bool Overlaps(double startA, double endA, double startB, double endB) =>
        Math.Min(endA, endB) - Math.Max(startA, startB) > ToleranceMillimeters;
    internal static bool IsFinite(double? value) => value is double number && double.IsFinite(number);
    internal static bool IsPositive(double? value) => IsFinite(value) && value > 0;
    private static bool IsZeroOrMore(double? value) => IsFinite(value) && value >= 0;
    private static bool IsInvalidTotal(double? value) => value is not null && !IsPositive(value);
}

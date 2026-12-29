using EngineeringBim.Application.Features.FloorPlanning;
using EngineeringBim.Application.Features.InsertPlanning;

namespace EngineeringBim.Application.Features.WallPlanning;

public sealed record ExistingLevel(string Name, double ProjectElevationMillimeters);
public sealed record ExistingWallType(string Name, bool IsBasic, double ThicknessMillimeters);

/// <summary>Straight wall read from the model, starting at the end with the lowest X, then Y. Curved walls are not listed.</summary>
public sealed record ExistingWall(long Id, string? Key, string TypeName, string PhaseCreated, double ThicknessMillimeters,
    double BaseElevationMillimeters, double HeightMillimeters, double StartX, double StartY, double EndX, double EndY,
    IReadOnlyList<LayoutOpening> Openings, bool IsDemolished = false);

/// <summary>Floors and Inserts are null when they were not read. A file that has them is refused then.</summary>
public sealed record WallPlanInventory(IReadOnlyList<ExistingLevel> Levels, IReadOnlyList<string> Phases,
    IReadOnlyList<ExistingWallType> WallTypes, IReadOnlyList<ExistingWall> Walls, double MinimumTypeThicknessMillimeters = 0,
    FloorPlanInventory? Floors = null, InsertPlanInventory? Inserts = null);

public enum WallPlanAction { Create, Reuse, Conflict }

public sealed record WallPlanItem(LayoutWall Wall, string Key, WallPlanAction Action, long? ExistingId, string Explanation);

public sealed record WallPlanPreviewResult(WallLayout? Layout, IReadOnlyList<WallPlanItem> Items,
    IReadOnlyList<WallPlanType> TypesToCreate, IReadOnlyList<string> Conflicts, IReadOnlyList<string> Warnings,
    FloorPlanPreviewResult? Floors = null, InsertPlanPreviewResult? Inserts = null)
{
    public bool CanApply => Layout is not null && Conflicts.Count == 0 && Items.All(item => item.Action != WallPlanAction.Conflict)
        && Floors?.CanApply != false && Inserts?.CanApply != false;

    /// <summary>True when applying the file again would create nothing.</summary>
    public bool IsAlreadyInTheModel => CanApply && TypesToCreate.Count == 0 && Items.All(item => item.Action == WallPlanAction.Reuse)
        && (Floors is null || Floors.TypesToCreate.Count == 0 && Floors.Items.All(item => item.Action == WallPlanAction.Reuse))
        && (Inserts is null || Inserts.Items.All(item => item.Action == WallPlanAction.Reuse));

    /// <summary>Openings that are created or kept without a door or window.</summary>
    public IEnumerable<LayoutOpening> EmptyOpeningsOf(LayoutWall wall)
    {
        ArgumentNullException.ThrowIfNull(wall);
        return wall.Openings.Where(opening => Inserts?.Items.Any(item => item.Insert.Opening == opening) != true);
    }
}

/// <summary>ADR-030: compares the measures with the model. Existing walls are never changed, only reused or reported.</summary>
public static class WallPlanPreview
{
    public const double ToleranceMillimeters = WallLayoutResolver.ToleranceMillimeters;
    public const double ThicknessToleranceMillimeters = 0.1;
    private const char KeySeparator = '|'; // refused in project codes and in Revit level names

    public static WallPlanPreviewResult Create(WallPlanConfiguration configuration, WallPlanInventory inventory)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(inventory);
        var (layout, problems) = WallLayoutResolver.Resolve(configuration);
        if (layout is null) return new(null, [], [], [.. problems, .. FloorPlanValidator.FindProblems(configuration.Floors ?? []),
            .. InsertPlanValidator.FindProblems(configuration.Inserts ?? [], (configuration.Openings ?? []).Select(opening => opening.Mark))], []);

        var conflicts = new List<string>();
        var level = inventory.Levels.FirstOrDefault(item => item.Name == configuration.BaseLevel);
        if (level is null) conflicts.Add($"O nível {configuration.BaseLevel} não existe no projeto.");
        if (!inventory.Phases.Contains(configuration.Phase!)) conflicts.Add($"A fase {configuration.Phase} não existe no projeto.");
        var typesToCreate = CompareTypes(configuration.WallTypes!, inventory, conflicts);
        var floors = PreviewFloors(configuration, layout, level?.ProjectElevationMillimeters, inventory.Floors);
        if (level is null) return new(layout, [], typesToCreate, conflicts, layout.Warnings, floors, PreviewInserts(configuration, layout, [], inventory));

        var items = layout.Walls.Select(wall => Evaluate(wall, configuration, level.ProjectElevationMillimeters, inventory.Walls)).ToArray();
        return new(layout, items, typesToCreate, conflicts, [.. layout.Warnings, .. FindWallsOutOfTheFile(configuration, items, inventory.Walls)], floors,
            PreviewInserts(configuration, layout, items, inventory));
    }

    private static InsertPlanPreviewResult? PreviewInserts(WallPlanConfiguration configuration, WallLayout layout, WallPlanItem[] walls, WallPlanInventory inventory)
    {
        if (inventory.Inserts is not null) return InsertPlanPreview.Create(configuration, layout, walls, inventory.Walls, inventory.Inserts);
        return configuration.Inserts is null or [] ? null : throw new InvalidOperationException("As portas e janelas do modelo não foram lidas.");
    }

    private static FloorPlanPreviewResult? PreviewFloors(WallPlanConfiguration configuration, WallLayout layout, double? baseElevation, FloorPlanInventory? inventory)
    {
        var floors = configuration.Floors ?? [];
        if (inventory is not null) return FloorPlanPreview.Create(configuration, floors, layout, baseElevation, inventory);
        return floors.Length == 0 ? null : throw new InvalidOperationException("Os pisos do modelo não foram lidos.");
    }

    public static string KeyOf(WallPlanConfiguration configuration, string mark) => KeyPrefix(configuration) + mark;

    /// <summary>Text for the Mark parameter, only for people to read. The wall is recognised by its key.</summary>
    public static string VisibleMarkOf(string projectCode, string mark) => $"{projectCode}-{mark}";

    internal static string KeyPrefix(WallPlanConfiguration configuration) =>
        $"{configuration.ProjectCode}{KeySeparator}{configuration.BaseLevel}{KeySeparator}";

    private static WallPlanType[] CompareTypes(WallPlanType[] requested, WallPlanInventory inventory, List<string> conflicts)
    {
        var missing = new List<WallPlanType>();
        foreach (var type in requested)
        {
            var match = inventory.WallTypes.FirstOrDefault(item => string.Equals(item.Name, type.Name, StringComparison.OrdinalIgnoreCase));
            if (match is null && type.ThicknessMillimeters!.Value < inventory.MinimumTypeThicknessMillimeters)
                conflicts.Add($"O tipo {type.Name} não pode ser criado: a menor espessura aceita pelo Revit é {WallPlanSummary.Number(inventory.MinimumTypeThicknessMillimeters)} mm.");
            else if (match is null) missing.Add(type);
            else if (!match.IsBasic) conflicts.Add($"O tipo {type.Name} existe, mas não é uma parede básica.");
            else if (Math.Abs(match.ThicknessMillimeters - type.ThicknessMillimeters!.Value) > ThicknessToleranceMillimeters)
                conflicts.Add($"O tipo {type.Name} existe com outra espessura.");
        }
        return [.. missing];
    }

    private static WallPlanItem Evaluate(LayoutWall wall, WallPlanConfiguration configuration, double baseElevation, IReadOnlyList<ExistingWall> existing)
    {
        var key = KeyOf(configuration, wall.Mark);
        var managed = existing.Where(item => string.Equals(item.Key, key, StringComparison.OrdinalIgnoreCase)).ToArray();
        WallPlanItem Item(WallPlanAction action, long? id, string explanation) => new(wall, key, action, id, explanation);

        if (managed.Length > 1) return Item(WallPlanAction.Conflict, null, "Há mais de uma parede com esta marca no modelo.");
        if (managed.Length == 1)
            return FindDifference(wall, configuration, baseElevation, managed[0]) is { } difference
                ? Item(WallPlanAction.Conflict, managed[0].Id, $"A parede do modelo não confere com o arquivo: {difference}.")
                : Item(WallPlanAction.Reuse, managed[0].Id, "Parede existente compatível.");

        var occupied = existing.FirstOrDefault(item => !item.IsDemolished && SharesPlace(wall, baseElevation, item));
        return occupied is null
            ? Item(WallPlanAction.Create, null, "Nova parede proposta.")
            : Item(WallPlanAction.Conflict, occupied.Id, "Já existe outra parede no mesmo lugar.");
    }

    private static string? FindDifference(LayoutWall wall, WallPlanConfiguration configuration, double baseElevation, ExistingWall existing)
    {
        if (!IsSameAxis(wall, existing)) return "posição ou comprimento";
        if (!string.Equals(wall.WallType, existing.TypeName, StringComparison.OrdinalIgnoreCase)) return "tipo";
        if (!IsClose(wall.HeightMillimeters, existing.HeightMillimeters) || !IsClose(baseElevation, existing.BaseElevationMillimeters)) return "altura ou base";
        if (configuration.Phase != existing.PhaseCreated) return "fase";
        if (existing.IsDemolished) return "demolição";
        return HasSameOpenings(wall.Openings, existing.Openings, configuration.Inserts ?? []) ? null : "vãos";
    }

    private static bool IsSameAxis(LayoutWall wall, ExistingWall existing) =>
        IsClose(wall.StartX, existing.StartX) && IsClose(wall.StartY, existing.StartY) && IsClose(wall.EndX, existing.EndX) && IsClose(wall.EndY, existing.EndY);

    // Marks are not compared: a rectangular opening has no mark in the model. An opening that receives a door or window may be
    // missing here, and an empty one left in its place is reported by InsertPlanPreview, which explains what to do.
    private static bool HasSameOpenings(IReadOnlyList<LayoutOpening> planned, IReadOnlyList<LayoutOpening> existing, InsertPlanItem[] inserts)
    {
        var remaining = existing.ToList();
        foreach (var opening in planned)
        {
            int index = remaining.FindIndex(item => IsSamePlace(opening, item));
            if (index >= 0) remaining.RemoveAt(index);
            else if (!inserts.Any(insert => string.Equals(insert.Opening, opening.Mark, StringComparison.OrdinalIgnoreCase))) return false;
        }
        return remaining.Count == 0;
    }

    // Side-by-side or crossing walls are allowed. Only a wall running inside the band of the planned one shares its place.
    private static bool SharesPlace(LayoutWall wall, double baseElevation, ExistingWall existing)
    {
        double directionX = (wall.EndX - wall.StartX) / wall.LengthMillimeters, directionY = (wall.EndY - wall.StartY) / wall.LengthMillimeters;
        double Along(double x, double y) => (x - wall.StartX) * directionX + (y - wall.StartY) * directionY;
        double Aside(double x, double y) => Math.Abs((y - wall.StartY) * directionX - (x - wall.StartX) * directionY);
        double first = Along(existing.StartX, existing.StartY), second = Along(existing.EndX, existing.EndY);
        double reach = (wall.ThicknessMillimeters + existing.ThicknessMillimeters) / 2 - ToleranceMillimeters;
        return Aside(existing.StartX, existing.StartY) < reach && Aside(existing.EndX, existing.EndY) < reach
            && Common(0, wall.LengthMillimeters, Math.Min(first, second), Math.Max(first, second)) > ToleranceMillimeters
            && Common(baseElevation, baseElevation + wall.HeightMillimeters, existing.BaseElevationMillimeters,
                existing.BaseElevationMillimeters + existing.HeightMillimeters) > ToleranceMillimeters;
    }

    private static IEnumerable<string> FindWallsOutOfTheFile(WallPlanConfiguration configuration, WallPlanItem[] items, IReadOnlyList<ExistingWall> existing)
    {
        var prefix = KeyPrefix(configuration);
        return existing.Where(wall => wall.Key?.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) == true
                && !items.Any(item => string.Equals(item.Key, wall.Key, StringComparison.OrdinalIgnoreCase)))
            .Select(wall => $"Parede {wall.Key![prefix.Length..]}: está no modelo, mas não está mais no arquivo. Ela não será alterada.");
    }

    internal static bool IsSamePlace(LayoutOpening left, LayoutOpening right) =>
        IsClose(left.StartMillimeters, right.StartMillimeters) && IsClose(left.WidthMillimeters, right.WidthMillimeters)
        && IsClose(left.HeightMillimeters, right.HeightMillimeters) && IsClose(left.SillMillimeters, right.SillMillimeters);

    internal static double Common(double startA, double endA, double startB, double endB) => Math.Min(endA, endB) - Math.Max(startA, startB);
    internal static bool IsClose(double left, double right) => Math.Abs(left - right) <= ToleranceMillimeters;
}

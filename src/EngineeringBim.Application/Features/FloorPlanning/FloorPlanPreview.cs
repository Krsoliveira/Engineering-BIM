using EngineeringBim.Application.Features.WallPlanning;

namespace EngineeringBim.Application.Features.FloorPlanning;

/// <summary>ADR-032: compares the floors with the model. Existing floors are never changed, only reused or reported.</summary>
public static class FloorPlanPreview
{
    /// <param name="baseElevation">Elevation of the base level from the internal origin, in millimeters. Null when the level
    /// does not exist: the outline is still found, but nothing is compared.</param>
    public static FloorPlanPreviewResult Create(WallPlanConfiguration configuration, IReadOnlyList<FloorPlanItem> floors,
        WallLayout layout, double? baseElevation, FloorPlanInventory inventory)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(floors);
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(inventory);
        var outOfTheFile = FindFloorsOutOfTheFile(configuration, floors, inventory.Floors);
        if (floors.Count == 0) return new(null, [], [], [], outOfTheFile);

        var problems = FloorPlanValidator.FindProblems(floors);
        var (outline, outlineProblems) = FloorOutlineResolver.Resolve(layout);
        if (outline is null || problems.Count > 0) return new(outline, [], [], [.. problems, .. outlineProblems], outOfTheFile);
        if (baseElevation is not double elevation) return new(outline, [], [], [], outOfTheFile);

        var planned = floors.Select(floor => Plan(floor, elevation)).ToArray();
        var conflicts = new List<string>();
        var typesToCreate = CompareTypes(planned, inventory, conflicts);
        var items = planned.Select(floor => Evaluate(floor, outline, configuration, inventory.Floors)).ToArray();
        return new(outline, items, typesToCreate, conflicts, outOfTheFile);
    }

    private static PlannedFloor Plan(FloorPlanItem floor, double baseElevation) =>
        new(floor.Mark!, new(floor.FloorType!, floor.ThicknessMillimeters!.Value), floor.TopOffsetMillimeters!.Value, baseElevation + floor.TopOffsetMillimeters.Value);

    private static FloorType[] CompareTypes(PlannedFloor[] planned, FloorPlanInventory inventory, List<string> conflicts)
    {
        var missing = new List<FloorType>();
        foreach (var type in planned.Select(floor => floor.Type).DistinctBy(type => type.Name, StringComparer.OrdinalIgnoreCase))
        {
            var match = inventory.FloorTypes.FirstOrDefault(item => SameName(item.Name, type.Name));
            if (match is null && type.ThicknessMillimeters < inventory.MinimumTypeThicknessMillimeters)
                conflicts.Add($"O tipo de piso {type.Name} não pode ser criado: a menor espessura aceita pelo Revit é {WallPlanSummary.Number(inventory.MinimumTypeThicknessMillimeters)} mm.");
            else if (match is null) missing.Add(type);
            else if (match.IsFoundation) conflicts.Add($"O tipo {type.Name} existe, mas é de laje de fundação.");
            else if (Math.Abs(match.ThicknessMillimeters - type.ThicknessMillimeters) > WallPlanPreview.ThicknessToleranceMillimeters)
                conflicts.Add($"O tipo de piso {type.Name} existe com outra espessura.");
        }
        return [.. missing];
    }

    private static FloorPreviewItem Evaluate(PlannedFloor floor, FloorOutline outline, WallPlanConfiguration configuration, IReadOnlyList<ExistingFloor> existing)
    {
        var key = WallPlanPreview.KeyOf(configuration, floor.Mark);
        var managed = existing.Where(item => SameName(item.Key, key)).ToArray();
        FloorPreviewItem Item(WallPlanAction action, long? id, string explanation) => new(floor, key, action, id, explanation);

        if (managed.Length > 1) return Item(WallPlanAction.Conflict, null, "Há mais de um piso com esta marca no modelo.");
        if (managed.Length == 1 && FindDifference(floor, outline, configuration.Phase!, managed[0]) is { } difference)
            return Item(WallPlanAction.Conflict, managed[0].Id, $"O piso do modelo não confere com o arquivo: {difference}.");

        var occupied = existing.FirstOrDefault(item => !managed.Contains(item) && !item.IsDemolished && SharesPlace(floor, outline, item));
        if (occupied is not null) return Item(WallPlanAction.Conflict, occupied.Id, "Já existe outro piso no mesmo lugar.");
        return managed.Length == 1
            ? Item(WallPlanAction.Reuse, managed[0].Id, "Piso existente compatível.")
            : Item(WallPlanAction.Create, null, "Novo piso proposto.");
    }

    private static string? FindDifference(PlannedFloor floor, FloorOutline outline, string phase, ExistingFloor existing)
    {
        if (existing.Corners is null || !PlanPolygon.HasSameCorners(outline.Corners, existing.Corners)) return "contorno";
        if (!SameName(floor.Type.Name, existing.TypeName)) return "tipo";
        if (!WallPlanPreview.IsClose(floor.TopElevationMillimeters, existing.TopElevationMillimeters)
            || !WallPlanPreview.IsClose(floor.BottomElevationMillimeters, existing.BottomElevationMillimeters)) return "altura ou espessura";
        if (phase != existing.PhaseCreated) return "fase";
        return existing.IsDemolished ? "demolição" : null;
    }

    private static bool SharesPlace(PlannedFloor floor, FloorOutline outline, ExistingFloor existing) =>
        WallPlanPreview.Common(floor.BottomElevationMillimeters, floor.TopElevationMillimeters,
            existing.BottomElevationMillimeters, existing.TopElevationMillimeters) > WallPlanPreview.ToleranceMillimeters
        && PlanPolygon.Overlaps(outline.Corners, existing.Corners ?? PlanPolygon.CornersOf(existing.Bounds), WallPlanPreview.ToleranceMillimeters);

    private static string[] FindFloorsOutOfTheFile(WallPlanConfiguration configuration, IReadOnlyList<FloorPlanItem> floors, IReadOnlyList<ExistingFloor> existing)
    {
        var prefix = WallPlanPreview.KeyPrefix(configuration);
        return [.. existing.Where(floor => floor.Key?.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) == true
                && !floors.Any(item => SameName(prefix + item.Mark, floor.Key)))
            .Select(floor => $"Piso {floor.Key![prefix.Length..]}: está no modelo, mas não está mais no arquivo. Ele não será alterado.")];
    }

    private static bool SameName(string? left, string? right) => string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
}

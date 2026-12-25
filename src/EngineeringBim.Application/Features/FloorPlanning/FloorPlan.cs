using EngineeringBim.Application.Features.WallPlanning;

namespace EngineeringBim.Application.Features.FloorPlanning;

/// <summary>ADR-032: one floor as informed by the user. Top is measured from the base level: 0 or below.</summary>
public sealed record FloorPlanItem(string? Mark, string? FloorType, double? ThicknessMillimeters, string? Outline, double? TopOffsetMillimeters)
{
    public const string OuterFaceOfWalls = "Face externa das paredes";
}

public sealed record FloorType(string Name, double ThicknessMillimeters);

/// <summary>Floor ready to be created. Elevations are measured from the internal origin of the model.</summary>
public sealed record PlannedFloor(string Mark, FloorType Type, double TopOffsetMillimeters, double TopElevationMillimeters)
{
    public double BottomElevationMillimeters => TopElevationMillimeters - Type.ThicknessMillimeters;
}

public sealed record ExistingFloorType(string Name, bool IsFoundation, double ThicknessMillimeters);

/// <summary>
/// Floor read from the model. Corners is null when the outline has curves, slopes, holes or more than one loop: then only
/// the enclosing Bounds are known.
/// </summary>
public sealed record ExistingFloor(long Id, string? Key, string TypeName, string PhaseCreated, double BottomElevationMillimeters,
    double TopElevationMillimeters, PlanArea Bounds, IReadOnlyList<PlanPoint>? Corners, bool IsDemolished = false);

public sealed record FloorPlanInventory(IReadOnlyList<ExistingFloorType> FloorTypes, IReadOnlyList<ExistingFloor> Floors,
    double MinimumTypeThicknessMillimeters = 0);

public sealed record FloorPreviewItem(PlannedFloor Floor, string Key, WallPlanAction Action, long? ExistingId, string Explanation);

public sealed record FloorPlanPreviewResult(FloorOutline? Outline, IReadOnlyList<FloorPreviewItem> Items,
    IReadOnlyList<FloorType> TypesToCreate, IReadOnlyList<string> Conflicts, IReadOnlyList<string> Warnings)
{
    public bool CanApply => Conflicts.Count == 0 && Items.All(item => item.Action != WallPlanAction.Conflict);
}

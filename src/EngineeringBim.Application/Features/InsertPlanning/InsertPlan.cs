using EngineeringBim.Application.Features.WallPlanning;

namespace EngineeringBim.Application.Features.InsertPlanning;

/// <summary>ADR-035: the door or window of the project that goes in one opening of the file.</summary>
public sealed record InsertPlanItem(string? Opening, string? Family, string? Type);

/// <summary>Door or window ready to be created. The size and the place are the ones of the opening.</summary>
public sealed record PlannedInsert(LayoutWall Wall, LayoutOpening Opening, string Family, string Type);

/// <summary>Type of door or window loaded in the project. The size is null when the type does not have it.</summary>
public sealed record ExistingInsertType(string Family, string Type, bool IsDoor, bool IsWallHosted, double? WidthMillimeters, double? HeightMillimeters);

/// <summary>
/// Door or window read from the model. Place is measured like the openings of ExistingWall, from the start and the base of
/// the host wall. It is null when the host is not a straight wall of the inventory or the size is unknown.
/// </summary>
public sealed record ExistingInsert(long Id, string? Key, long WallId, string Family, string Type, string PhaseCreated,
    LayoutOpening? Place, bool IsDemolished = false);

public sealed record InsertPlanInventory(IReadOnlyList<ExistingInsertType> Types, IReadOnlyList<ExistingInsert> Inserts);

/// <summary>IsDoor is null when the type is not loaded.</summary>
public sealed record InsertPreviewItem(PlannedInsert Insert, string Key, bool? IsDoor, WallPlanAction Action, long? ExistingId, string Explanation);

public sealed record InsertPlanPreviewResult(IReadOnlyList<InsertPreviewItem> Items, IReadOnlyList<string> Conflicts, IReadOnlyList<string> Warnings)
{
    public bool CanApply => Conflicts.Count == 0 && Items.All(item => item.Action != WallPlanAction.Conflict);
}

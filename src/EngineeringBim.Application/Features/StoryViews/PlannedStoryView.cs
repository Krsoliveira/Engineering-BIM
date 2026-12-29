namespace EngineeringBim.Application.Features.StoryViews;

/// <summary>The names are part of the key saved in the models. Do not rename them.</summary>
public enum StoryViewKind { FloorPlan, View3D, Section, Elevation }

public enum LookDirection { PositiveX, NegativeX, PositiveY, NegativeY }

/// <summary>Box aligned to the model axes, in millimetres from the internal origin.</summary>
public sealed record ModelBox(double MinX, double MinY, double MinZ, double MaxX, double MaxY, double MaxZ);

/// <summary>In sections and elevations, the box starts at the view plane and goes on in the direction of Look.</summary>
public sealed record PlannedStoryView(StoryViewKind Kind, string Code, string Name, int Scale, ModelBox Box,
    string? Level = null, double CutHeightMillimeters = 0, double TopHeightMillimeters = 0, LookDirection? Look = null,
    double PlaneToleranceMillimeters = StoryViewPlanner.ToleranceMillimeters);

/// <summary>What a managed view shows in the model. Kind is null when the element is another kind of view.</summary>
public sealed record StoryViewState(StoryViewKind? Kind, int Scale, bool IsClipped, ModelBox Box,
    string? Level = null, double? CutHeightMillimeters = null, double? TopHeightMillimeters = null, LookDirection? Look = null);

/// <summary>Key and State are null in views that were not created by the plugin.</summary>
public sealed record ExistingStoryView(string UniqueId, string Name, string? Key = null, StoryViewState? State = null);

public sealed record StoryViewLevel(string Name, double ProjectElevationMillimeters);

/// <summary>ViewTypes has the name of the type used for each kind. A missing kind has no type in the project.</summary>
public sealed record StoryViewInventory(IReadOnlyList<StoryViewLevel> Levels, IReadOnlyList<ExistingStoryView> Views,
    IReadOnlyDictionary<StoryViewKind, string> ViewTypes, ModelBox? Walls = null);

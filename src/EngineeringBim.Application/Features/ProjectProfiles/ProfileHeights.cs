namespace EngineeringBim.Application.Features.ProjectProfiles;

/// <summary>Names used by the profile file and the elevation of each informed height.</summary>
public static class ProfileHeights
{
    public const string FinishedFloor = "FINISHED_FLOOR";
    public const string WallTop = "WALL_TOP";
    public const string BeamTop = "BEAM_TOP";
    public const string Eaves = "EAVES";
    public const string Roof = "ROOF";

    public const string AboveLevel = "ABOVE_LEVEL";
    public const string AboveFinishedFloor = "ABOVE_FINISHED_FLOOR";
    public const string ProjectElevation = "PROJECT_ELEVATION";
    public const string NotApplicable = "NOT_APPLICABLE";

    public static IReadOnlyList<string> Elements { get; } = [FinishedFloor, WallTop, BeamTop, Eaves, Roof];

    public static string Describe(string? element) => element switch
    {
        FinishedFloor => "Piso acabado",
        WallTop => "Topo das paredes",
        BeamTop => "Topo de viga",
        Eaves => "Beiral",
        Roof => "Cobertura",
        _ => "Elemento desconhecido"
    };

    /// <summary>Elevation relative to the project origin, or null when the file does not have enough data.</summary>
    public static double? ResolveElevation(ProfileStory story, ProfileHeight height)
    {
        ArgumentNullException.ThrowIfNull(story);
        ArgumentNullException.ThrowIfNull(height);
        if (height.Status == NotApplicable || height.ValueMillimeters is not double value) return null;
        double? elevation = height.Measure switch
        {
            ProjectElevation => value,
            AboveLevel => story.ProjectElevation + value,
            AboveFinishedFloor when height.Element != FinishedFloor => ResolveFinishedFloor(story) + value,
            _ => null
        };
        return elevation is double result && double.IsFinite(result) ? result : null;
    }

    private static double? ResolveFinishedFloor(ProfileStory story) =>
        story.Heights?.FirstOrDefault(height => height?.Element == FinishedFloor) is { } floor
            ? ResolveElevation(story, floor) : null;
}

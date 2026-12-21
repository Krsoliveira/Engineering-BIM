namespace EngineeringBim.Application.Features.LevelInventory;

public sealed record LevelPlan(string Name, string ViewType);

public sealed record LevelInfo(
    long Id,
    string Name,
    double ElevationMillimeters,
    double ProjectElevationMillimeters,
    IReadOnlyList<LevelPlan> Plans,
    int ElementsWithLevelId,
    int WallsAtBase,
    int WallsAtTop);

public sealed record LevelInventory(string DocumentTitle, IReadOnlyList<LevelInfo> Levels);
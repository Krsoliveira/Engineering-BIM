namespace EngineeringBim.Application.Features.StoryViews;

/// <summary>Each difference has the value of the file and the value of the model.</summary>
public static class StoryViewComparison
{
    public static IReadOnlyList<string> FindDifferences(PlannedStoryView planned, StoryViewState actual)
    {
        ArgumentNullException.ThrowIfNull(planned);
        ArgumentNullException.ThrowIfNull(actual);
        if (actual.Kind != planned.Kind) return ["tipo de vista"];

        var differences = new List<string>();
        void Compare(string label, double expected, double? found, double tolerance = StoryViewPlanner.ToleranceMillimeters)
        {
            // Written so that a missing or invalid value counts as a difference.
            if (!(Math.Abs(expected - (found ?? double.NaN)) <= tolerance))
                differences.Add($"{label} (arquivo {StoryViewSummary.Number(expected)}, modelo {(found is { } value ? StoryViewSummary.Number(value) : "sem valor")})");
        }

        if (!actual.IsClipped) differences.Add("recorte desligado");
        if (actual.Scale != planned.Scale) differences.Add($"escala (arquivo 1:{planned.Scale}, modelo 1:{actual.Scale})");
        if (planned.Kind == StoryViewKind.FloorPlan)
        {
            if (actual.Level != planned.Level) differences.Add($"nível (arquivo {planned.Level}, modelo {actual.Level})");
            Compare("altura de corte", planned.CutHeightMillimeters, actual.CutHeightMillimeters);
            Compare("altura do recorte", planned.TopHeightMillimeters, actual.TopHeightMillimeters);
        }
        if (actual.Look != planned.Look)
        {
            differences.Add("direção");
            return differences; // the limits below depend on the direction
        }

        foreach (var (label, side, expected, found) in Limits(planned.Box, actual.Box))
        {
            if (IsVertical(side) && planned.Kind == StoryViewKind.FloorPlan) continue; // given by the heights above
            if (side == FarSide(planned.Look) && planned.Kind == StoryViewKind.Elevation) continue; // elevations have no far limit
            Compare(side == PlaneSide(planned.Look) ? "plano da vista" : label, expected, found,
                side == PlaneSide(planned.Look) ? planned.PlaneToleranceMillimeters : StoryViewPlanner.ToleranceMillimeters);
        }
        return differences;
    }

    private enum Side { MinX, MaxX, MinY, MaxY, MinZ, MaxZ }

    private static (string Label, Side Side, double Expected, double Found)[] Limits(ModelBox expected, ModelBox found) =>
    [
        ("limite inicial em X", Side.MinX, expected.MinX, found.MinX), ("limite final em X", Side.MaxX, expected.MaxX, found.MaxX),
        ("limite inicial em Y", Side.MinY, expected.MinY, found.MinY), ("limite final em Y", Side.MaxY, expected.MaxY, found.MaxY),
        ("cota inferior", Side.MinZ, expected.MinZ, found.MinZ), ("cota superior", Side.MaxZ, expected.MaxZ, found.MaxZ)
    ];

    private static bool IsVertical(Side side) => side is Side.MinZ or Side.MaxZ;

    private static Side? PlaneSide(LookDirection? look) => look switch
    {
        LookDirection.PositiveX => Side.MinX,
        LookDirection.NegativeX => Side.MaxX,
        LookDirection.PositiveY => Side.MinY,
        LookDirection.NegativeY => Side.MaxY,
        _ => null
    };

    private static Side? FarSide(LookDirection? look) => look switch
    {
        LookDirection.PositiveX => Side.MaxX,
        LookDirection.NegativeX => Side.MinX,
        LookDirection.PositiveY => Side.MaxY,
        LookDirection.NegativeY => Side.MinY,
        _ => null
    };
}

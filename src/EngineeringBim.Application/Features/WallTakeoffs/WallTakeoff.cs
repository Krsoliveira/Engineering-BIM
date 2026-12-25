using EngineeringBim.Domain.Quantities;

namespace EngineeringBim.Application.Features.WallTakeoffs;

/// <summary>An opening has either its measures or the reason why they are pending.</summary>
public sealed record WallOpening(string? GlobalId, string? Tag, double? WidthMillimeters, double? HeightMillimeters, string? PendingReason)
{
    public double? AreaSquareMeters => WidthMillimeters * HeightMillimeters / 1e6;
}

public sealed record WallQuantities(string? GlobalId, string? Tag, string? TypeName, string? Storey, double? ThicknessMillimeters,
    double? NetAreaSquareMeters, double? NetVolumeCubicMeters, IReadOnlyList<WallOpening> Openings, string? PendingReason)
{
    public WallPhase Phase { get; init; } = WallPhase.NotInformed;
}

public sealed record WallTakeoffLine(WallQuantities Wall, string Category, WallNetAreaCheck Check)
{
    public bool CountsInSubtotal => Check.Status == WallAreaStatus.Confirmed;
}

public sealed record WallTakeoffSubtotal(string Category, string? TypeName, double? ThicknessMillimeters,
    int MeasuredWalls, double NetAreaSquareMeters, double OpeningAreaSquareMeters, int WallsForReview,
    WallPhaseStatus PhaseStatus, string? CreatedPhase);

/// <summary>Applies ADR-028 to the walls of one IFC, with subtotals by creation phase (ADR-029).</summary>
public sealed record WallTakeoff(IReadOnlyList<WallTakeoffLine> Lines, IReadOnlyList<WallTakeoffSubtotal> Subtotals)
{
    private const int ThicknessDecimals = 1; // 0.1 mm, only to group walls of the same thickness

    public double MasonryNetAreaSquareMeters =>
        Subtotals.Where(s => s.Category == WallClassification.Masonry).Sum(s => s.NetAreaSquareMeters);

    public static WallTakeoff Build(IReadOnlyList<WallQuantities> walls, WallClassification classification)
    {
        ArgumentNullException.ThrowIfNull(walls);
        ArgumentNullException.ThrowIfNull(classification);
        var lines = walls.Select(wall => new WallTakeoffLine(wall, classification.CategoryOf(wall.TypeName), CheckArea(wall))).ToArray();
        var subtotals = lines
            .GroupBy(line => (line.Category, line.Wall.TypeName, Thickness: Rounded(line.Wall.ThicknessMillimeters),
                PhaseStatus: line.Wall.Phase.Status, CreatedPhase: line.Wall.Phase.Created))
            .Select(group => Summarize(group.ToArray()))
            .OrderBy(s => s.Category, StringComparer.Ordinal).ThenBy(s => s.TypeName, StringComparer.Ordinal)
            .ThenBy(s => s.ThicknessMillimeters)
            .ThenBy(s => s.PhaseStatus).ThenBy(s => s.CreatedPhase, StringComparer.Ordinal).ToArray();
        return new(lines, subtotals);
    }

    private static WallNetAreaCheck CheckArea(WallQuantities wall) => wall.PendingReason is null
        ? WallNetAreaCheck.Evaluate(wall.NetAreaSquareMeters, wall.NetVolumeCubicMeters, wall.ThicknessMillimeters / 1000)
        : new(WallAreaStatus.Incomplete, null, null);

    private static WallTakeoffSubtotal Summarize(WallTakeoffLine[] lines)
    {
        var (wall, category) = (lines[0].Wall, lines[0].Category); // every line of the group has the same key
        var measured = lines.Where(line => line.CountsInSubtotal).ToArray();
        return new(category, wall.TypeName, Rounded(wall.ThicknessMillimeters), measured.Length,
            measured.Sum(line => line.Wall.NetAreaSquareMeters!.Value),
            measured.SelectMany(line => line.Wall.Openings).Sum(opening => opening.AreaSquareMeters ?? 0),
            lines.Length - measured.Length, wall.Phase.Status, wall.Phase.Created);
    }

    private static double? Rounded(double? thickness) => thickness is double value ? Math.Round(value, ThicknessDecimals) : null;
}

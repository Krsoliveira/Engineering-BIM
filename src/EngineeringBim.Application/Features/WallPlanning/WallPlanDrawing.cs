using EngineeringBim.Application.Features.FloorPlanning;

namespace EngineeringBim.Application.Features.WallPlanning;

/// <summary>Area seen from above, in millimeters. Bottom is the lower Y of the model.</summary>
public sealed record PlanArea(double Left, double Bottom, double Right, double Top)
{
    public double Width => Right - Left;
    public double Depth => Top - Bottom;
}

/// <summary>Action is null when the walls could not be compared with the model.</summary>
public sealed record DrawnWall(string Mark, bool IsVertical, WallPlanAction? Action, PlanArea Area, double LabelX, double LabelY);

/// <summary>Insert is null when the opening stays empty. Otherwise it tells what happens to its door or window.</summary>
public sealed record DrawnOpening(string Mark, bool IsVertical, bool ReachesFloor, PlanArea Area, WallPlanAction? Insert = null);

/// <summary>Floor plan of the preview. FloorOutline is null without floors or when it was refused. It only reads the layout that creates the walls, so both always agree.</summary>
public sealed record WallPlanDrawing(PlanArea Bounds, IReadOnlyList<DrawnWall> Walls, IReadOnlyList<DrawnOpening> Openings,
    IReadOnlyList<LayoutLine> Lines, string WidthLabel, string DepthLabel, IReadOnlyList<PlanPoint>? FloorOutline = null)
{
    /// <summary>Returns null when the measures do not form a layout.</summary>
    public static WallPlanDrawing? Create(WallPlanPreviewResult preview)
    {
        ArgumentNullException.ThrowIfNull(preview);
        if (preview.Layout is not { } layout) return null;
        var actions = preview.Items.ToDictionary(item => item.Wall.Mark, item => item.Action, StringComparer.OrdinalIgnoreCase);
        var inserts = (preview.Inserts?.Items ?? []).ToDictionary(item => item.Insert.Opening.Mark, item => item.Action, StringComparer.OrdinalIgnoreCase);
        return new(FindBounds(layout.Lines),
            [.. layout.Walls.Select(wall => DrawWall(wall, layout.Walls, actions.TryGetValue(wall.Mark, out var action) ? action : null))],
            [.. layout.Walls.SelectMany(wall => wall.Openings.Select(opening => DrawOpening(wall, opening, inserts.TryGetValue(opening.Mark, out var insert) ? insert : null)))],
            layout.Lines, $"{WallPlanSummary.Number(layout.WidthMillimeters)} mm", $"{WallPlanSummary.Number(layout.DepthMillimeters)} mm", preview.Floors?.Outline?.Corners);
    }

    private static PlanArea FindBounds(IReadOnlyList<LayoutLine> lines)
    {
        var (vertical, horizontal) = (lines.Where(line => line.IsVertical).ToArray(), lines.Where(line => !line.IsVertical).ToArray());
        return new(vertical.Min(line => line.NearMillimeters), horizontal.Min(line => line.NearMillimeters),
            vertical.Max(line => line.FarMillimeters), horizontal.Max(line => line.FarMillimeters));
    }

    private static DrawnWall DrawWall(LayoutWall wall, IReadOnlyList<LayoutWall> walls, WallPlanAction? action)
    {
        // Pairwise is fine: one floor has tens of walls.
        var crossing = FindCrossing(wall, walls);
        double label = FindLabelPosition(wall, crossing);
        return new(wall.Mark, IsVertical(wall), action, FootprintOf(wall, walls),
            IsVertical(wall) ? wall.StartX : label, IsVertical(wall) ? label : wall.StartY);
    }

    /// <summary>Place taken by the wall in plan, with its corners closed.</summary>
    internal static PlanArea FootprintOf(LayoutWall wall, IReadOnlyList<LayoutWall> walls)
    {
        var crossing = FindCrossing(wall, walls);
        return Area(wall, Start(wall) - CornerAt(Start(wall), crossing), End(wall) + CornerAt(End(wall), crossing));
    }

    private static LayoutWall[] FindCrossing(LayoutWall wall, IReadOnlyList<LayoutWall> walls) =>
        [.. walls.Where(other => IsVertical(other) != IsVertical(wall) && Reaches(other, wall))];

    private static DrawnOpening DrawOpening(LayoutWall wall, LayoutOpening opening, WallPlanAction? insert) => new(opening.Mark, IsVertical(wall),
        opening.SillMillimeters == 0, Area(wall, Start(wall) + opening.StartMillimeters, Start(wall) + opening.EndMillimeters), insert);

    // The axis stops at the axis of the wall it meets. Half of that wall is added to close the corner.
    private static double CornerAt(double end, LayoutWall[] crossing) =>
        crossing.Where(other => Math.Abs(Axis(other) - end) <= WallLayoutResolver.ToleranceMillimeters)
            .Select(other => other.ThicknessMillimeters / 2).DefaultIfEmpty(0).Max();

    // Middle of the longest stretch without another wall, so the mark is not written over a crossing.
    private static double FindLabelPosition(LayoutWall wall, LayoutWall[] crossing)
    {
        double[] cuts = [Start(wall), .. crossing.Select(Axis).Where(axis => axis > Start(wall) && axis < End(wall)).Order(), End(wall)];
        var (from, to) = cuts.Zip(cuts.Skip(1)).MaxBy(stretch => stretch.Second - stretch.First);
        return (from + to) / 2;
    }

    private static bool Reaches(LayoutWall other, LayoutWall wall) =>
        Start(other) <= Axis(wall) + wall.ThicknessMillimeters / 2 && End(other) >= Axis(wall) - wall.ThicknessMillimeters / 2;

    private static PlanArea Area(LayoutWall wall, double start, double end)
    {
        double near = Axis(wall) - wall.ThicknessMillimeters / 2, far = Axis(wall) + wall.ThicknessMillimeters / 2;
        return IsVertical(wall) ? new(near, start, far, end) : new(start, near, end, far);
    }

    internal static bool IsVertical(LayoutWall wall) => wall.StartX == wall.EndX;
    private static double Axis(LayoutWall wall) => IsVertical(wall) ? wall.StartX : wall.StartY;
    private static double Start(LayoutWall wall) => IsVertical(wall) ? wall.StartY : wall.StartX;
    private static double End(LayoutWall wall) => IsVertical(wall) ? wall.EndY : wall.EndX;
}

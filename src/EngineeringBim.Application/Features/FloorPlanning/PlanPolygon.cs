using EngineeringBim.Application.Features.WallPlanning;

namespace EngineeringBim.Application.Features.FloorPlanning;

internal static class PlanPolygon
{
    private const double SmallestAreaSquareMillimeters = 1; // below it, only rounding remains

    /// <summary>Area by the coordinates of the corners, in any direction.</summary>
    internal static double AreaOf(IReadOnlyList<PlanPoint> corners)
    {
        double doubled = 0;
        for (int i = 0; i < corners.Count; i++)
        {
            var (current, next) = (corners[i], corners[(i + 1) % corners.Count]);
            doubled += current.X * next.Y - next.X * current.Y;
        }
        return Math.Abs(doubled) / 2;
    }

    internal static PlanPoint[] CornersOf(PlanArea area) =>
        [new(area.Left, area.Bottom), new(area.Right, area.Bottom), new(area.Right, area.Top), new(area.Left, area.Top)];

    /// <summary>The same outline may start at another corner or run the other way.</summary>
    internal static bool HasSameCorners(IReadOnlyList<PlanPoint> left, IReadOnlyList<PlanPoint> right)
    {
        int count = left.Count;
        bool Matches(int offset, int step) => Enumerable.Range(0, count).All(i => IsSamePoint(left[i], right[((offset + step * i) % count + count) % count]));
        return count == right.Count && Enumerable.Range(0, count).Any(offset => Matches(offset, 1) || Matches(offset, -1));
    }

    /// <summary>Tells whether a polygon enters an outline with only horizontal and vertical edges by more than the tolerance.</summary>
    internal static bool Overlaps(IReadOnlyList<PlanPoint> outline, IReadOnlyList<PlanPoint> polygon, double tolerance) =>
        SplitIntoRectangles(outline).Select(area => new PlanArea(area.Left + tolerance, area.Bottom + tolerance, area.Right - tolerance, area.Top - tolerance))
            .Any(area => area.Left < area.Right && area.Bottom < area.Top && AreaOf(Clip(polygon, area)) > SmallestAreaSquareMillimeters);

    // Between two neighbouring corner heights the outline is a row of rectangles, bounded by pairs of vertical edges.
    private static IEnumerable<PlanArea> SplitIntoRectangles(IReadOnlyList<PlanPoint> outline)
    {
        var heights = outline.Select(corner => corner.Y).Distinct().Order().ToArray();
        foreach (var (bottom, top) in heights.Zip(heights.Skip(1)))
        {
            var sides = outline.Select((corner, i) => (Start: corner, End: outline[(i + 1) % outline.Count]))
                .Where(edge => Math.Min(edge.Start.Y, edge.End.Y) <= bottom && Math.Max(edge.Start.Y, edge.End.Y) >= top)
                .Select(edge => edge.Start.X).Order().ToArray();
            for (int i = 0; i + 1 < sides.Length; i += 2) yield return new(sides[i], bottom, sides[i + 1], top);
        }
    }

    // Sutherland-Hodgman: cuts the polygon by one side of the rectangle at a time. The area is right for concave polygons too.
    private static IReadOnlyList<PlanPoint> Clip(IReadOnlyList<PlanPoint> polygon, PlanArea area) =>
        Cut(Cut(Cut(Cut(polygon, point => point.X - area.Left), point => area.Right - point.X), point => point.Y - area.Bottom), point => area.Top - point.Y);

    private static List<PlanPoint> Cut(IReadOnlyList<PlanPoint> polygon, Func<PlanPoint, double> distanceInside)
    {
        var kept = new List<PlanPoint>();
        for (int i = 0; i < polygon.Count; i++)
        {
            var (current, next) = (polygon[i], polygon[(i + 1) % polygon.Count]);
            double from = distanceInside(current), to = distanceInside(next);
            if (from >= 0) kept.Add(current);
            if (from >= 0 == to >= 0) continue;
            double part = from / (from - to);
            kept.Add(new(current.X + part * (next.X - current.X), current.Y + part * (next.Y - current.Y)));
        }
        return kept;
    }

    private static bool IsSamePoint(PlanPoint left, PlanPoint right) =>
        WallPlanPreview.IsClose(left.X, right.X) && WallPlanPreview.IsClose(left.Y, right.Y);
}

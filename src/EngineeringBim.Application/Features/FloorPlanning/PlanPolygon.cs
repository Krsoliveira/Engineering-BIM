namespace EngineeringBim.Application.Features.FloorPlanning;

internal static class PlanPolygon
{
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
}

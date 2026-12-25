namespace EngineeringBim.Application.Features.FloorPlanning;

/// <summary>Point in plan, in millimeters, from the internal origin of the model.</summary>
public sealed record PlanPoint(double X, double Y);

/// <summary>Outer face of the walls that enclose the house. Corners run counterclockwise from the lowest Y, then X.</summary>
public sealed record FloorOutline(IReadOnlyList<PlanPoint> Corners, int EnclosedSpaces)
{
    public double AreaSquareMeters => PlanPolygon.AreaOf(Corners) / 1e6;
}

/// <summary>Either an outline or the reasons that prevent it, never both.</summary>
public sealed record FloorOutlineResult(FloorOutline? Outline, IReadOnlyList<string> Problems);

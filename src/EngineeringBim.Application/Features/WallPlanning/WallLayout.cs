namespace EngineeringBim.Application.Features.WallPlanning;

/// <summary>Opening position measured along the wall axis, from its start point.</summary>
public sealed record LayoutOpening(string Mark, double StartMillimeters, double WidthMillimeters,
    double HeightMillimeters, double SillMillimeters)
{
    public double EndMillimeters => StartMillimeters + WidthMillimeters;
    public double TopMillimeters => SillMillimeters + HeightMillimeters;
}

/// <summary>Straight wall by its axis. Coordinates refer to the internal origin of the model.</summary>
public sealed record LayoutWall(string Mark, string WallType, double ThicknessMillimeters, double HeightMillimeters,
    double StartX, double StartY, double EndX, double EndY, IReadOnlyList<LayoutOpening> Openings)
{
    public double LengthMillimeters => Math.Abs(EndX - StartX) + Math.Abs(EndY - StartY); // axis-aligned
}

public sealed record WallLayout(IReadOnlyList<LayoutWall> Walls, double WidthMillimeters, double DepthMillimeters,
    double? WidthDifferenceMillimeters, double? DepthDifferenceMillimeters, IReadOnlyList<string> Warnings);

/// <summary>Either a layout or the reasons that prevent it, never both.</summary>
public sealed record WallLayoutResult(WallLayout? Layout, IReadOnlyList<string> Problems);

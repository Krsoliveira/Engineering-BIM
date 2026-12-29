using EngineeringBim.Application.Features.WallPlanning;

namespace EngineeringBim.Application.Features.InsertPlanning;

/// <summary>ADR-035: the area that the wall lost must be the area of the openings. A family may cut more, less or nothing.</summary>
public static class WallCutCheck
{
    public const double ToleranceSquareMeters = 0.01;
    private const double SquareMillimetersPerSquareMeter = 1_000_000;

    /// <summary>Returns null when the areas match.</summary>
    public static string? Describe(string wallMark, double areaBeforeSquareMeters, double areaAfterSquareMeters, IEnumerable<LayoutOpening> openings)
    {
        ArgumentNullException.ThrowIfNull(openings);
        double expected = openings.Sum(opening => opening.WidthMillimeters * opening.HeightMillimeters) / SquareMillimetersPerSquareMeter;
        double cut = areaBeforeSquareMeters - areaAfterSquareMeters;
        return Math.Abs(cut - expected) <= ToleranceSquareMeters ? null
            : $"Parede {wallMark}: as portas e janelas descontaram {WallPlanSummary.Area(cut)} m², e os vãos do arquivo somam {WallPlanSummary.Area(expected)} m².";
    }
}

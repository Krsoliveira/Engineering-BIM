namespace EngineeringBim.Domain.Quantities;

public enum WallAreaStatus { Confirmed, Divergent, Incomplete }

/// <summary>ADR-028, rule 7: the declared net area must match the net volume divided by the thickness.</summary>
public sealed record WallNetAreaCheck(WallAreaStatus Status, double? AreaFromVolumeSquareMeters, double? DifferenceSquareMeters)
{
    public const double ToleranceSquareMeters = 0.01;
    private const int RoundingDecimals = 9; // keeps binary noise from failing a difference equal to the tolerance

    public static WallNetAreaCheck Evaluate(double? netAreaSquareMeters, double? netVolumeCubicMeters, double? thicknessMeters)
    {
        if (!IsPositive(netAreaSquareMeters) || !IsPositive(netVolumeCubicMeters) || !IsPositive(thicknessMeters))
            return new(WallAreaStatus.Incomplete, null, null);
        double fromVolume = netVolumeCubicMeters!.Value / thicknessMeters!.Value;
        double difference = Math.Round(Math.Abs(netAreaSquareMeters!.Value - fromVolume), RoundingDecimals);
        return new(difference > ToleranceSquareMeters ? WallAreaStatus.Divergent : WallAreaStatus.Confirmed, fromVolume, difference);
    }

    private static bool IsPositive(double? value) => value is double number && double.IsFinite(number) && number > 0;
}

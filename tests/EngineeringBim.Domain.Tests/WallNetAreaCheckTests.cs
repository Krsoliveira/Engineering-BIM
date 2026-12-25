using EngineeringBim.Domain.Quantities;
using Xunit;

namespace EngineeringBim.Domain.Tests;

public sealed class WallNetAreaCheckTests
{
    [Theory]
    [InlineData(13.34, 2.001, WallAreaStatus.Confirmed)]
    [InlineData(1.01, 0.15, WallAreaStatus.Confirmed)] // difference equal to the tolerance
    [InlineData(0.99, 0.15, WallAreaStatus.Confirmed)]
    [InlineData(1.011, 0.15, WallAreaStatus.Divergent)]
    [InlineData(1.56, 0.2106, WallAreaStatus.Divergent)] // walls 9538 and 9542 of the pilot
    public void ComparesNetAreaWithVolumeOverThickness(double area, double volume, WallAreaStatus expected) =>
        Assert.Equal(expected, WallNetAreaCheck.Evaluate(area, volume, 0.15).Status);

    [Fact]
    public void ReportsTheAreaFromVolumeAndTheDifference()
    {
        var check = WallNetAreaCheck.Evaluate(1.56, 0.2106, 0.15);
        Assert.Equal(1.404, check.AreaFromVolumeSquareMeters!.Value, 9);
        Assert.Equal(0.156, check.DifferenceSquareMeters!.Value, 9);
    }

    [Theory]
    [InlineData(null, 2.0, 0.15)]
    [InlineData(13.0, null, 0.15)]
    [InlineData(13.0, 2.0, null)]
    [InlineData(13.0, 2.0, 0.0)]
    [InlineData(-13.0, 2.0, 0.15)]
    [InlineData(double.NaN, 2.0, 0.15)]
    public void MissingOrInvalidDataIsIncomplete(double? area, double? volume, double? thickness) =>
        Assert.Equal(new WallNetAreaCheck(WallAreaStatus.Incomplete, null, null), WallNetAreaCheck.Evaluate(area, volume, thickness));
}

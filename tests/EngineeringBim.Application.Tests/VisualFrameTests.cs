using EngineeringBim.Application.Features.VisualExports;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class VisualFrameTests
{
    [Fact]
    public void FitCentersContentAndPreservesAspectRatio()
    {
        var frame = VisualFrame.Fit(100, 50, 200, 200, 0.1);
        Assert.Equal(20, frame.X, 6);
        Assert.Equal(60, frame.Y, 6);
        Assert.Equal(160, frame.Width, 6);
        Assert.Equal(80, frame.Height, 6);
    }

    [Fact]
    public void FitUsesHeightForPortraitContent()
    {
        var frame = VisualFrame.Fit(50, 100, 200, 100, 0.1);
        Assert.Equal(80, frame.X, 6);
        Assert.Equal(10, frame.Y, 6);
        Assert.Equal(40, frame.Width, 6);
        Assert.Equal(80, frame.Height, 6);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void FitRejectsInvalidDimensions(double width)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => VisualFrame.Fit(width, 10, 100, 100));
    }

    [Fact]
    public void FitRejectsInvalidMargin()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => VisualFrame.Fit(10, 10, 100, 100, 0.5));
    }
}

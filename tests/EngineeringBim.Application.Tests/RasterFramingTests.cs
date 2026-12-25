using EngineeringBim.Application.Features.VisualExports;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class RasterFramingTests
{
    private static byte[] Image(int width, int height, int x0, int y0, int x1, int y1)
    {
        var pixels = new byte[width * height * 4];
        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
        {
            var i = (y * width + x) * 4;
            var value = x >= x0 && x <= x1 && y >= y0 && y <= y1 ? (byte)220 : (byte)34;
            pixels[i] = pixels[i + 1] = pixels[i + 2] = value;
            pixels[i + 3] = 255;
        }
        return pixels;
    }

    [Fact]
    public void CenteredImageIsAccepted()
    {
        var pixels = Image(100, 100, 20, 20, 79, 79);
        Assert.Equal(RasterFramingResult.Centered, RasterFraming.Inspect(pixels, 100, 100, 400));
    }

    [Fact]
    public void ContentAtUpperLeftLikePilotIsRejected()
    {
        var pixels = Image(100, 100, 0, 0, 56, 53);
        Assert.Equal(RasterFramingResult.OffCenter, RasterFraming.Inspect(pixels, 100, 100, 400));
    }

    [Fact]
    public void OffsetContentWithoutEdgeContactIsRejected()
    {
        var pixels = Image(100, 100, 3, 15, 50, 75);
        Assert.Equal(RasterFramingResult.OffCenter, RasterFraming.Inspect(pixels, 100, 100, 400));
    }

    // Casa CAIXA 42 m²: os níveis de 30 m deixaram a casa em 20% x 23% da V02, com desvio dentro da tolerância.
    [Fact]
    public void SmallContentWithinCenterToleranceIsRejected()
    {
        var pixels = Image(1000, 1000, 500, 270, 696, 499);
        Assert.Equal(RasterFramingResult.TooSmall, RasterFraming.Inspect(pixels, 1000, 1000, 4000));
    }

    [Theory]
    [InlineData(26, 26, 74, 74, RasterFramingResult.TooSmall)]
    [InlineData(25, 25, 74, 74, RasterFramingResult.Centered)]
    [InlineData(10, 40, 89, 59, RasterFramingResult.Centered)]
    [InlineData(40, 10, 59, 89, RasterFramingResult.Centered)]
    public void OccupancyIsRequiredInOnlyOneDirection(int x0, int y0, int x1, int y1, RasterFramingResult expected)
    {
        var pixels = Image(100, 100, x0, y0, x1, y1);
        Assert.Equal(expected, RasterFraming.Inspect(pixels, 100, 100, 400));
    }

    // Vista superior ajustada à casa: os quatro cantos são parede, não fundo.
    [Fact]
    public void KnownBackgroundIsUsedWhenContentTouchesTheCorners()
    {
        var pixels = Image(100, 100, 10, 10, 89, 89);
        var interior = new RasterColor(220, 220, 220, 255);

        var analysis = RasterFraming.Analyze(pixels, 100, 100, 400, interior);

        Assert.Equal(RasterFramingResult.OffCenter, analysis.Result);
        Assert.Equal(new RasterBounds(0, 0, 99, 99), analysis.Bounds);
        Assert.Equal(interior, analysis.Background);
    }

    [Fact]
    public void KnownBackgroundKeepsCenteredImageAccepted()
    {
        var pixels = Image(100, 100, 20, 20, 79, 79);
        Assert.Equal(RasterFramingResult.Centered,
            RasterFraming.Inspect(pixels, 100, 100, 400, new RasterColor(34, 34, 34, 255)));
    }

    [Fact]
    public void EmptyAndNonUniformImagesAreDistinguished()
    {
        var pixels = Image(100, 100, 1, 1, 0, 0);
        Assert.Equal(RasterFramingResult.Empty, RasterFraming.Inspect(pixels, 100, 100, 400));
        pixels[99 * 4] = 200;
        Assert.Equal(RasterFramingResult.NonUniformBackground, RasterFraming.Inspect(pixels, 100, 100, 400));
    }

    [Fact]
    public void InvalidBufferIsRejected()
    {
        Assert.Throws<ArgumentException>(() => RasterFraming.Inspect(new byte[4], 100, 100, 400));
    }
}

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

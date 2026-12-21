namespace EngineeringBim.Application.Features.VisualExports;

public enum RasterFramingResult
{
    Centered,
    OffCenter,
    Empty,
    NonUniformBackground
}

public readonly record struct RasterBounds(int Left, int Top, int Right, int Bottom);
public readonly record struct RasterAnalysis(RasterFramingResult Result, RasterBounds? Bounds,
    byte Blue, byte Green, byte Red, byte Alpha);

public static class RasterFraming
{
    // Pixels BGRA de uma imagem reduzida para inspeção.
    public static RasterFramingResult Inspect(ReadOnlySpan<byte> pixels, int width, int height, int stride) =>
        Analyze(pixels, width, height, stride).Result;

    public static RasterAnalysis Analyze(ReadOnlySpan<byte> pixels, int width, int height, int stride)
    {
        if (width < 3 || height < 3 || stride < checked(width * 4)
            || pixels.Length < checked(stride * height))
            throw new ArgumentException("Dimensões ou dados de imagem inválidos.");

        int bottomRight = (height - 1) * stride + (width - 1) * 4;
        int topRight = (width - 1) * 4;
        int bottomLeft = (height - 1) * stride;
        var b = pixels[bottomRight];
        var g = pixels[bottomRight + 1];
        var r = pixels[bottomRight + 2];
        var a = pixels[bottomRight + 3];
        if (!Similar(pixels, bottomRight, topRight) || !Similar(pixels, bottomRight, bottomLeft))
            return new RasterAnalysis(RasterFramingResult.NonUniformBackground, null, b, g, r, a);

        int minX = width, minY = height, maxX = -1, maxY = -1;
        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
        {
            var offset = y * stride + x * 4;
            if (Similar(pixels, bottomRight, offset)) continue;
            minX = Math.Min(minX, x);
            minY = Math.Min(minY, y);
            maxX = Math.Max(maxX, x);
            maxY = Math.Max(maxY, y);
        }

        if (maxX < 0) return new RasterAnalysis(RasterFramingResult.Empty, null, b, g, r, a);
        var marginX = Math.Max(1, width * 0.01);
        var marginY = Math.Max(1, height * 0.01);
        var centerOffsetX = Math.Abs((minX + maxX + 1) / 2.0 - width / 2.0) / width;
        var centerOffsetY = Math.Abs((minY + maxY + 1) / 2.0 - height / 2.0) / height;
        var result = minX < marginX || minY < marginY || width - 1 - maxX < marginX
            || height - 1 - maxY < marginY || centerOffsetX > 0.12 || centerOffsetY > 0.12
            ? RasterFramingResult.OffCenter : RasterFramingResult.Centered;
        return new RasterAnalysis(result, new RasterBounds(minX, minY, maxX, maxY), b, g, r, a);
    }

    private static bool Similar(ReadOnlySpan<byte> pixels, int a, int b) =>
        (pixels[a + 3] < 20 && pixels[b + 3] < 20)
        || (Math.Abs(pixels[a] - pixels[b]) + Math.Abs(pixels[a + 1] - pixels[b + 1])
        + Math.Abs(pixels[a + 2] - pixels[b + 2]) <= 45
        && Math.Abs(pixels[a + 3] - pixels[b + 3]) <= 20);
}

namespace EngineeringBim.Application.Features.VisualExports;

public enum RasterFramingResult
{
    Centered,
    OffCenter,
    TooSmall,
    Empty,
    NonUniformBackground
}

public readonly record struct RasterBounds(int Left, int Top, int Right, int Bottom);
public readonly record struct RasterColor(byte Blue, byte Green, byte Red, byte Alpha);
public readonly record struct RasterAnalysis(RasterFramingResult Result, RasterBounds? Bounds, RasterColor Background);

public static class RasterFraming
{
    private const double MinimumOccupancy = 0.5;

    // Pixels BGRA de uma imagem reduzida para inspeção.
    public static RasterFramingResult Inspect(ReadOnlySpan<byte> pixels, int width, int height, int stride,
        RasterColor? knownBackground = null) =>
        Analyze(pixels, width, height, stride, knownBackground).Result;

    public static RasterAnalysis Analyze(ReadOnlySpan<byte> pixels, int width, int height, int stride,
        RasterColor? knownBackground = null)
    {
        if (width < 3 || height < 3 || stride < checked(width * 4)
            || pixels.Length < checked(stride * height))
            throw new ArgumentException("Dimensões ou dados de imagem inválidos.");

        // Os cantos só indicam o fundo quando o conteúdo não os alcança. A cor conhecida evita essa suposição.
        var corner = ColorAt(pixels, (height - 1) * stride + (width - 1) * 4);
        if (knownBackground is null
            && (!Similar(corner, ColorAt(pixels, (width - 1) * 4)) || !Similar(corner, ColorAt(pixels, (height - 1) * stride))))
            return new RasterAnalysis(RasterFramingResult.NonUniformBackground, null, corner);
        var background = knownBackground ?? corner;

        int minX = width, minY = height, maxX = -1, maxY = -1;
        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
        {
            var offset = y * stride + x * 4;
            if (Similar(background, ColorAt(pixels, offset))) continue;
            minX = Math.Min(minX, x);
            minY = Math.Min(minY, y);
            maxX = Math.Max(maxX, x);
            maxY = Math.Max(maxY, y);
        }

        if (maxX < 0) return new RasterAnalysis(RasterFramingResult.Empty, null, background);
        var marginX = Math.Max(1, width * 0.01);
        var marginY = Math.Max(1, height * 0.01);
        var centerOffsetX = Math.Abs((minX + maxX + 1) / 2.0 - width / 2.0) / width;
        var centerOffsetY = Math.Abs((minY + maxY + 1) / 2.0 - height / 2.0) / height;
        var result = minX < marginX || minY < marginY || width - 1 - maxX < marginX
            || height - 1 - maxY < marginY || centerOffsetX > 0.12 || centerOffsetY > 0.12
            ? RasterFramingResult.OffCenter
            : maxX - minX + 1 < width * MinimumOccupancy && maxY - minY + 1 < height * MinimumOccupancy
                ? RasterFramingResult.TooSmall : RasterFramingResult.Centered;
        return new RasterAnalysis(result, new RasterBounds(minX, minY, maxX, maxY), background);
    }

    private static RasterColor ColorAt(ReadOnlySpan<byte> pixels, int offset) =>
        new(pixels[offset], pixels[offset + 1], pixels[offset + 2], pixels[offset + 3]);

    private static bool Similar(RasterColor a, RasterColor b) =>
        (a.Alpha < 20 && b.Alpha < 20)
        || (Math.Abs(a.Blue - b.Blue) + Math.Abs(a.Green - b.Green) + Math.Abs(a.Red - b.Red) <= 45
        && Math.Abs(a.Alpha - b.Alpha) <= 20);
}

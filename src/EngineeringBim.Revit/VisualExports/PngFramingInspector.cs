using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using EngineeringBim.Application.Features.VisualExports;

namespace EngineeringBim.Revit.VisualExports;

internal static class PngFramingInspector
{
    internal static RasterFramingResult Inspect(string path, RasterColor? background) =>
        ReadSample(Load(path), background).Analysis.Result;

    internal static void Normalize(string sourcePath, string destinationPath, RasterColor? knownBackground)
    {
        var source = Load(sourcePath);
        var (analysis, sampleWidth, sampleHeight) = ReadSample(source, knownBackground);
        if (analysis.Result == RasterFramingResult.Empty)
            throw new InvalidDataException("O PNG exportado está vazio.");
        if (analysis.Result is RasterFramingResult.Centered or RasterFramingResult.NonUniformBackground)
        {
            File.Copy(sourcePath, destinationPath, overwrite: false);
            return;
        }

        var bounds = analysis.Bounds ?? throw new InvalidDataException("Não foi possível localizar o conteúdo.");
        // Inclui uma pequena margem na leitura para preservar bordas suavizadas.
        var left = Math.Max(0, (int)Math.Floor((bounds.Left - 2.0) * source.PixelWidth / sampleWidth));
        var top = Math.Max(0, (int)Math.Floor((bounds.Top - 2.0) * source.PixelHeight / sampleHeight));
        var right = Math.Min(source.PixelWidth, (int)Math.Ceiling((bounds.Right + 3.0) * source.PixelWidth / sampleWidth));
        var bottom = Math.Min(source.PixelHeight, (int)Math.Ceiling((bounds.Bottom + 3.0) * source.PixelHeight / sampleHeight));
        var content = new CroppedBitmap(source, new Int32Rect(left, top, right - left, bottom - top));
        var frame = VisualFrame.Fit(content.PixelWidth, content.PixelHeight, source.PixelWidth, source.PixelHeight);

        var visual = new DrawingVisual();
        RenderOptions.SetBitmapScalingMode(visual, BitmapScalingMode.HighQuality);
        using (var drawing = visual.RenderOpen())
        {
            var background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(
                analysis.Background.Alpha, analysis.Background.Red, analysis.Background.Green, analysis.Background.Blue));
            drawing.DrawRectangle(background, null, new Rect(0, 0, source.PixelWidth, source.PixelHeight));
            drawing.DrawImage(content, new Rect(frame.X, frame.Y, frame.Width, frame.Height));
        }
        var bitmap = new RenderTargetBitmap(source.PixelWidth, source.PixelHeight, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using (var output = new FileStream(destinationPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            encoder.Save(output);

        if (Inspect(destinationPath, knownBackground) != RasterFramingResult.Centered)
            throw new InvalidDataException("O PNG normalizado ainda não passou na verificação de enquadramento.");
    }

    private static BitmapSource Load(string path)
    {
        using var stream = File.OpenRead(path);
        var decoder = new PngBitmapDecoder(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
        return decoder.Frames[0];
    }

    private static (RasterAnalysis Analysis, int Width, int Height) ReadSample(
        BitmapSource source, RasterColor? knownBackground)
    {
        var scale = Math.Min(1.0, 768.0 / Math.Max(source.PixelWidth, source.PixelHeight));
        BitmapSource sample = scale < 1 ? new TransformedBitmap(source, new ScaleTransform(scale, scale)) : source;
        var bgra = new FormatConvertedBitmap(sample, PixelFormats.Bgra32, null, 0);
        var stride = checked(bgra.PixelWidth * 4);
        var pixels = new byte[checked(stride * bgra.PixelHeight)];
        bgra.CopyPixels(pixels, stride, 0);
        return (RasterFraming.Analyze(pixels, bgra.PixelWidth, bgra.PixelHeight, stride, knownBackground), bgra.PixelWidth, bgra.PixelHeight);
    }
}

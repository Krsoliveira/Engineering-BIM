namespace EngineeringBim.Application.Features.VisualExports;

public readonly record struct VisualFrame(double X, double Y, double Width, double Height)
{
    public static VisualFrame Fit(double contentWidth, double contentHeight, double canvasWidth, double canvasHeight,
        double marginFraction = 0.06)
    {
        if (!double.IsFinite(contentWidth) || !double.IsFinite(contentHeight)
            || !double.IsFinite(canvasWidth) || !double.IsFinite(canvasHeight)
            || contentWidth <= 0 || contentHeight <= 0 || canvasWidth <= 0 || canvasHeight <= 0
            || !double.IsFinite(marginFraction) || marginFraction < 0 || marginFraction >= 0.5)
            throw new ArgumentOutOfRangeException(nameof(contentWidth), "Dimensões ou margem inválidas.");

        var scale = Math.Min(canvasWidth * (1 - 2 * marginFraction) / contentWidth,
            canvasHeight * (1 - 2 * marginFraction) / contentHeight);
        var width = contentWidth * scale;
        var height = contentHeight * scale;
        if (!double.IsFinite(width) || !double.IsFinite(height))
            throw new InvalidOperationException("O enquadramento excede os limites numéricos.");
        return new VisualFrame((canvasWidth - width) / 2, (canvasHeight - height) / 2, width, height);
    }
}

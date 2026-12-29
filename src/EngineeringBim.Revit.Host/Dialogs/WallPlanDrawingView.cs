using System.Globalization;
using System.Windows;
using System.Windows.Media;
using EngineeringBim.Application.Features.WallPlanning;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;
using Pen = System.Windows.Media.Pen;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace EngineeringBim.Revit.Host.Dialogs;

/// <summary>Draws the floor plan scaled to the space available. All positions come ready from the application layer.</summary>
internal sealed class WallPlanDrawingView : FrameworkElement
{
    private const double SideMargin = 78, TopMargin = 44, BottomMargin = 40;
    private const double TextGap = 3, LineNameGap = 26, MaximumTextWidth = 90;
    private const double MarkSize = 11, LineNameSize = 15;

    internal static readonly Brush CreateBrush = Frozen(0x4F, 0x5B, 0x66);
    internal static readonly Brush ReuseBrush = Frozen(0xA3, 0xB1, 0xBC);
    internal static readonly Brush ConflictBrush = Frozen(0xC6, 0x28, 0x28);
    internal static readonly Brush FloorOpeningBrush = Frozen(0xB4, 0x53, 0x09);
    internal static readonly Brush SillOpeningBrush = Frozen(0x15, 0x65, 0xC0);
    internal static readonly Brush InsertBrush = Frozen(0xFF, 0xD5, 0x4F);
    internal static readonly Brush FloorBrush = Frozen(0xE3, 0xF1, 0xE4);
    internal static readonly Brush FloorOutlineBrush = Frozen(0x2E, 0x7D, 0x32);
    internal const double FloorOutlineThickness = 3;
    private static readonly Typeface Regular = new("Segoe UI");
    private static readonly Typeface Bold = new(new System.Windows.Media.FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);

    private readonly WallPlanDrawing _drawing;

    internal WallPlanDrawingView(WallPlanDrawing drawing)
    {
        _drawing = drawing;
        ClipToBounds = true;
    }

    /// <summary>Walls that could not be compared use the neutral colour of the walls to create.</summary>
    internal static Brush BrushOf(WallPlanAction? action) => action switch
    {
        WallPlanAction.Reuse => ReuseBrush,
        WallPlanAction.Conflict => ConflictBrush,
        _ => CreateBrush
    };

    protected override void OnRender(DrawingContext context)
    {
        context.DrawRectangle(Brushes.White, null, new Rect(RenderSize));
        double scale = Math.Min((ActualWidth - 2 * SideMargin) / _drawing.Bounds.Width, (ActualHeight - TopMargin - BottomMargin) / _drawing.Bounds.Depth);
        if (scale <= 0) return;
        double left = (ActualWidth - _drawing.Bounds.Width * scale) / 2;
        double top = TopMargin + (ActualHeight - TopMargin - BottomMargin - _drawing.Bounds.Depth * scale) / 2;
        Point At(double x, double y) => new(left + (x - _drawing.Bounds.Left) * scale, top + (_drawing.Bounds.Top - y) * scale);
        Rect RectOf(PlanArea area) => new(At(area.Left, area.Top), At(area.Right, area.Bottom));

        // The outline runs along the outer face, so its inner half is hidden by the walls.
        if (_drawing.FloorOutline is { } outline)
            context.DrawGeometry(FloorBrush, new Pen(FloorOutlineBrush, 2 * FloorOutlineThickness), CreateOutline([.. outline.Select(corner => At(corner.X, corner.Y))]));

        // Conflicts are drawn last, so another wall never hides them at a corner.
        foreach (var wall in _drawing.Walls.OrderBy(wall => wall.Action == WallPlanAction.Conflict))
            context.DrawRectangle(BrushOf(wall.Action), null, RectOf(wall.Area));
        foreach (var opening in _drawing.Openings)
            context.DrawRectangle(FillOf(opening), new Pen(BrushOf(opening), 1.5), RectOf(opening.Area));

        // Wall marks go to one side of the wall and opening marks to the other, so they do not cover each other.
        foreach (var wall in _drawing.Walls)
        {
            var (band, at, text) = (RectOf(wall.Area), At(wall.LabelX, wall.LabelY), Text(wall.Mark, Bold, MarkSize, wall.Action == WallPlanAction.Conflict ? ConflictBrush : CreateBrush));
            DrawText(context, text, wall.IsVertical ? new(band.Left - TextGap - text.Width, at.Y - text.Height / 2) : new(at.X - text.Width / 2, band.Top - TextGap - text.Height));
        }
        foreach (var opening in _drawing.Openings)
        {
            var (band, text) = (RectOf(opening.Area), Text(opening.Mark, Regular, MarkSize, BrushOf(opening)));
            DrawText(context, text, opening.IsVertical ? new(band.Right + TextGap, band.Top + (band.Height - text.Height) / 2) : new(band.Left + (band.Width - text.Width) / 2, band.Bottom + TextGap));
        }
        DrawFrame(context, RectOf(_drawing.Bounds), At);
    }

    private static StreamGeometry CreateOutline(Point[] corners)
    {
        var geometry = new StreamGeometry();
        using (var path = geometry.Open())
        {
            path.BeginFigure(corners[0], isFilled: true, isClosed: true);
            path.PolyLineTo(corners[1..], isStroked: true, isSmoothJoin: false);
        }
        geometry.Freeze();
        return geometry;
    }

    private void DrawFrame(DrawingContext context, Rect house, Func<double, double, Point> at)
    {
        foreach (var line in _drawing.Lines)
        {
            var text = Text(line.Id, Bold, LineNameSize, Brushes.Black);
            var point = at(line.AxisMillimeters, line.AxisMillimeters);
            DrawText(context, text, line.IsVertical ? new(point.X - text.Width / 2, house.Top - LineNameGap - text.Height / 2) : new(house.Left - LineNameGap - text.Width, point.Y - text.Height / 2));
        }
        var (width, depth) = (Text(_drawing.WidthLabel, Regular, MarkSize, Brushes.Black), Text(_drawing.DepthLabel, Regular, MarkSize, Brushes.Black));
        DrawText(context, width, new(house.Left + (house.Width - width.Width) / 2, house.Bottom + LineNameGap - width.Height / 2));
        DrawText(context, depth, new(house.Right + LineNameGap, house.Top + (house.Height - depth.Height) / 2));
    }

    private static Brush FillOf(DrawnOpening opening) => opening.Insert switch
    {
        null => Brushes.White,
        WallPlanAction.Conflict => ConflictBrush,
        _ => InsertBrush
    };

    private static Brush BrushOf(DrawnOpening opening) => opening.ReachesFloor ? FloorOpeningBrush : SillOpeningBrush;

    private static void DrawText(DrawingContext context, FormattedText text, Point position)
    {
        context.DrawRectangle(Brushes.White, null, new Rect(position, new Size(text.Width, text.Height)));
        context.DrawText(text, position);
    }

    private FormattedText Text(string value, Typeface typeface, double size, Brush brush) =>
        new(value, CultureInfo.CurrentCulture, System.Windows.FlowDirection.LeftToRight, typeface, size, brush, VisualTreeHelper.GetDpi(this).PixelsPerDip)
        { MaxTextWidth = MaximumTextWidth, MaxLineCount = 1, Trimming = TextTrimming.CharacterEllipsis };

    private static SolidColorBrush Frozen(byte red, byte green, byte blue)
    {
        var brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(red, green, blue));
        brush.Freeze();
        return brush;
    }
}

using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using EngineeringBim.Application.Features.WallPlanning;
using Border = System.Windows.Controls.Border;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;
using Button = System.Windows.Controls.Button;
using HorizontalAlignment = System.Windows.HorizontalAlignment;
using Orientation = System.Windows.Controls.Orientation;
using TextBox = System.Windows.Controls.TextBox;

namespace EngineeringBim.Revit.Host.Dialogs;

/// <summary>Floor plan next to the text of the preview. Only the confirmation button closes it with a positive answer.</summary>
internal sealed class WallPlanPreviewDialog : Window
{
    private const double PreferredWidth = 1120, PreferredHeight = 740, TextColumnWidth = 380;
    private const double SmallestWidth = 840, SmallestHeight = 540; // below this the marks cover the plan
    private const string Notice = "Conferência das medidas. Não substitui o projeto.";

    internal WallPlanPreviewDialog(string title, string headline, string text, WallPlanPreviewResult preview, string? confirmation = null)
    {
        Title = title;
        Background = Brushes.White;
        Foreground = Brushes.Black;
        var screen = SystemParameters.WorkArea;
        (MinWidth, MinHeight) = (Math.Min(SmallestWidth, screen.Width), Math.Min(SmallestHeight, screen.Height));
        (Width, Height) = (Math.Min(PreferredWidth, screen.Width), Math.Min(PreferredHeight, screen.Height));
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ShowInTaskbar = false;

        var layout = new DockPanel { Margin = new Thickness(16) };
        AddDocked(layout, new TextBlock { Text = headline, FontSize = 18, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 12) }, Dock.Top);
        AddDocked(layout, CreateButtons(confirmation), Dock.Bottom);
        var walls = WallPlanSummary.FormatWalls(preview);
        var floors = WallPlanSummary.FormatFloors(preview);
        var inserts = WallPlanSummary.FormatInserts(preview);
        var details = CreateText((text + ListOf("Paredes", walls) + ListOf("Pisos", floors) + ListOf("Portas e janelas", inserts)).TrimStart());
        if (WallPlanDrawing.Create(preview) is { } drawing)
        {
            details.Width = TextColumnWidth;
            AddDocked(layout, details, Dock.Right);
            layout.Children.Add(CreatePlan(drawing, preview.CanApply));
        }
        else layout.Children.Add(details);
        Content = layout;
    }

    /// <summary>Closing the window by any other way than the confirmation button is a refusal.</summary>
    internal bool ShowOver(IntPtr owner)
    {
        if (owner != IntPtr.Zero) new WindowInteropHelper(this).Owner = owner;
        return ShowDialog() == true;
    }

    private static string ListOf(string title, string items) => items.Length == 0 ? "" : $"\n\n{title}:\n{items}";

    private static TextBox CreateText(string text)
    {
        var box = new TextBox
        {
            Text = text,
            IsReadOnly = true,
            TextWrapping = TextWrapping.Wrap,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Background = Brushes.White,
            Foreground = Brushes.Black,
            Padding = new Thickness(8)
        };
        AutomationProperties.SetName(box, "Resumo da prévia");
        return box;
    }

    private static DockPanel CreatePlan(WallPlanDrawing drawing, bool canApply)
    {
        var panel = new DockPanel { Margin = new Thickness(0, 0, 12, 0) };
        var legend = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
        foreach (var action in drawing.Walls.Select(wall => wall.Action).Distinct().Order())
            AddLegend(legend, WallPlanDrawingView.BrushOf(action), null, action is { } known ? WallPlanSummary.Describe(known, canApply) : "Parede não comparada");
        if (drawing.Openings.Any(opening => opening.ReachesFloor)) AddLegend(legend, Brushes.White, WallPlanDrawingView.FloorOpeningBrush, "Vão até o piso");
        if (drawing.Openings.Any(opening => !opening.ReachesFloor)) AddLegend(legend, Brushes.White, WallPlanDrawingView.SillOpeningBrush, "Vão com peitoril");
        if (drawing.Openings.Any(opening => opening.Insert is not (null or WallPlanAction.Conflict))) AddLegend(legend, WallPlanDrawingView.InsertBrush, null, "Porta ou janela de família");
        if (drawing.Openings.Any(opening => opening.Insert == WallPlanAction.Conflict)) AddLegend(legend, WallPlanDrawingView.ConflictBrush, null, "Porta ou janela em conflito");
        if (drawing.FloorOutline is not null) AddLegend(legend, WallPlanDrawingView.FloorBrush, WallPlanDrawingView.FloorOutlineBrush, "Contorno dos pisos");
        AddDocked(panel, legend, Dock.Bottom);
        var view = new WallPlanDrawingView(drawing);
        AutomationProperties.SetName(view, "Planta das paredes. O resumo ao lado lista as mesmas paredes em texto.");
        panel.Children.Add(new Border { BorderBrush = Brushes.LightGray, BorderThickness = new Thickness(1), Child = view });
        return panel;
    }

    private static void AddLegend(WrapPanel legend, Brush fill, Brush? border, string text)
    {
        var item = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 16, 4) };
        item.Children.Add(new Border
        {
            Width = 18,
            Height = 12,
            Margin = new Thickness(0, 0, 6, 0),
            Background = fill,
            BorderBrush = border,
            BorderThickness = new Thickness(border is null ? 0 : 1.5),
            VerticalAlignment = VerticalAlignment.Center
        });
        item.Children.Add(new TextBlock { Text = text });
        legend.Children.Add(item);
    }

    private DockPanel CreateButtons(string? confirmation)
    {
        var bar = new DockPanel { Margin = new Thickness(0, 12, 0, 0) };
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        if (confirmation is not null)
        {
            var confirm = CreateButton(confirmation);
            confirm.Click += (_, _) => DialogResult = true;
            buttons.Children.Add(confirm);
        }
        // Enter and Esc both refuse, as the previous confirmation did.
        var refuse = CreateButton(confirmation is null ? "Fechar" : "Não");
        (refuse.IsDefault, refuse.IsCancel) = (true, true);
        buttons.Children.Add(refuse);
        Loaded += (_, _) => refuse.Focus();
        AddDocked(bar, buttons, Dock.Right);
        bar.Children.Add(new TextBlock { Text = Notice, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap });
        return bar;
    }

    private static Button CreateButton(string text) =>
        new() { Content = text, MinWidth = 90, Padding = new Thickness(12, 5, 12, 5), Margin = new Thickness(8, 0, 0, 0) };

    private static void AddDocked(DockPanel panel, UIElement element, Dock side)
    {
        DockPanel.SetDock(element, side);
        panel.Children.Add(element);
    }
}

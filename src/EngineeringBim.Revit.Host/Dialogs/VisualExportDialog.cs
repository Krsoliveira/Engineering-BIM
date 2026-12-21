using System.IO;
using System.Windows;
using System.Windows.Controls;
using Button = System.Windows.Controls.Button;
using Orientation = System.Windows.Controls.Orientation;
using Panel = System.Windows.Controls.Panel;
using TextBox = System.Windows.Controls.TextBox;
using EngineeringBim.Application.Features.VisualExports;
using Microsoft.Win32;

namespace EngineeringBim.Revit.Host.Dialogs;

internal sealed class VisualExportDialog : Window
{
    private readonly TextBox _project = new() { MinWidth = 320 };
    private readonly TextBox _revision = new() { MinWidth = 320 };
    private readonly TextBox _folder = new() { MinWidth = 320, IsReadOnly = true };
    private readonly TextBlock _error = new() { TextWrapping = TextWrapping.Wrap };

    public VisualExportRequest? Request { get; private set; }

    public VisualExportDialog()
    {
        Title = "Preparar exportação V01 e V02";
        SizeToContent = SizeToContent.WidthAndHeight;
        ResizeMode = ResizeMode.NoResize;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;

        var panel = new StackPanel { Margin = new Thickness(20) };
        panel.Children.Add(new TextBlock
        {
            Text = "Informe o código e a revisão do projeto. Selecione uma pasta existente para os resultados.",
            TextWrapping = TextWrapping.Wrap,
            MaxWidth = 380,
            Margin = new Thickness(0, 0, 0, 12)
        });
        AddField(panel, "Código do projeto", _project);
        AddField(panel, "Revisão", _revision);
        AddField(panel, "Pasta de saída", _folder);

        var browse = new Button { Content = "Selecionar pasta", Margin = new Thickness(0, 0, 0, 12), Padding = new Thickness(8, 4, 8, 4) };
        browse.Click += (_, _) =>
        {
            var dialog = new OpenFolderDialog { Title = "Selecione a pasta de saída", Multiselect = false };
            if (Directory.Exists(_folder.Text)) dialog.InitialDirectory = _folder.Text;
            else if (Directory.Exists(@"D:\Engineering-BIM\sandbox")) dialog.InitialDirectory = @"D:\Engineering-BIM\sandbox";
            if (dialog.ShowDialog(this) == true) _folder.Text = dialog.FolderName;
        };
        panel.Children.Add(browse);
        _error.Margin = new Thickness(0, 0, 0, 8);
        panel.Children.Add(_error);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = System.Windows.HorizontalAlignment.Right };
        var cancel = new Button { Content = "Cancelar", IsCancel = true, Padding = new Thickness(12, 4, 12, 4), Margin = new Thickness(0, 0, 8, 0) };
        var next = new Button { Content = "Continuar", IsDefault = true, Padding = new Thickness(12, 4, 12, 4) };
        next.Click += (_, _) =>
        {
            try
            {
                var request = new VisualExportRequest(_project.Text.Trim(), _revision.Text.Trim(), _folder.Text);
                request.Validate();
                if (!Directory.Exists(request.OutputRoot))
                    throw new DirectoryNotFoundException("A pasta selecionada não existe.");
                Request = request;
                DialogResult = true;
            }
            catch (Exception error) when (error is InvalidOperationException or DirectoryNotFoundException or ArgumentException)
            {
                _error.Text = error.Message;
            }
        };
        buttons.Children.Add(cancel);
        buttons.Children.Add(next);
        panel.Children.Add(buttons);
        Content = panel;
    }

    private static void AddField(Panel panel, string label, UIElement field)
    {
        panel.Children.Add(new TextBlock { Text = label, Margin = new Thickness(0, 4, 0, 3) });
        if (field is FrameworkElement element) element.Margin = new Thickness(0, 0, 0, 8);
        panel.Children.Add(field);
    }
}
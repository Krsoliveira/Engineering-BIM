using System.IO;
using EngineeringBim.Application.Features.WallPlanning;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;

namespace EngineeringBim.Revit.Host.Dialogs;

internal static class WallPlanFileDialog
{
    /// <summary>Returns null when the user cancels.</summary>
    internal static WallPlanConfiguration? Select()
    {
        var file = new OpenFileDialog
        {
            Title = "Selecionar arquivo de medidas",
            Filter = "Configuração JSON (*.json)|*.json",
            CheckFileExists = true
        };
        return file.ShowDialog() == true ? WallPlanConfiguration.Parse(File.ReadAllText(file.FileName)) : null;
    }
}

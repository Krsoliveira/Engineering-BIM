using System.IO;
using EngineeringBim.Application.Features.WallPlanning;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;

namespace EngineeringBim.Revit.Host.Dialogs;

internal static class WallPlanFileDialog
{
    /// <summary>Returns null when the user cancels.</summary>
    internal static WallPlanFile? Select()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Selecionar arquivo de medidas",
            Filter = "Medidas (*.xlsx;*.json)|*.xlsx;*.json|Planilha do Excel (*.xlsx)|*.xlsx|Configuração JSON (*.json)|*.json",
            CheckFileExists = true
        };
        return dialog.ShowDialog() == true ? Read(dialog.FileName) : null;
    }

    // Excel keeps the file open for writing. Sharing it allows reading the last saved version.
    private static WallPlanFile Read(string path)
    {
        using var content = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        return WallPlanFile.Read(content, Path.GetFileName(path), File.GetLastWriteTime(path));
    }
}

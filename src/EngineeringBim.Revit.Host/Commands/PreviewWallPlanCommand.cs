using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using EngineeringBim.Application.Features.WallPlanning;
using EngineeringBim.Revit.Host.Dialogs;
using EngineeringBim.Revit.WallPlanning;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace EngineeringBim.Revit.Host.Commands;

[Transaction(TransactionMode.ReadOnly)]
public sealed class PreviewWallPlanCommand : IExternalCommand
{
    private const string Title = "Prévia de paredes";

    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            var document = commandData.Application.ActiveUIDocument?.Document;
            if (document is null || document.IsFamilyDocument)
            {
                TaskDialog.Show(Title, "Abra um projeto para comparar as paredes.");
                return Result.Cancelled;
            }
            if (WallPlanFileDialog.Select() is not { } file) return Result.Cancelled;
            var configuration = file.Configuration;

            var preview = WallPlanPreview.Create(configuration, RevitWallPlanReader.Read(document, configuration.Phase));
            new WallPlanPreviewDialog(Title, preview.CanApply ? $"{document.Title}: sem conflitos" : $"{document.Title}: há conflitos a resolver",
                $"{file.Description}\n{WallPlanSummary.Format(configuration, preview)}", preview).ShowOver(commandData.Application.MainWindowHandle);
            return Result.Succeeded;
        }
        catch (Autodesk.Revit.Exceptions.OperationCanceledException)
        {
            return Result.Cancelled;
        }
        catch (Exception error)
        {
            message = $"Não foi possível preparar a prévia de paredes. {error.Message}";
            return Result.Failed;
        }
    }
}

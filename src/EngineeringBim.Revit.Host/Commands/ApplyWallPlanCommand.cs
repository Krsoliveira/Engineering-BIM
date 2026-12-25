using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using EngineeringBim.Application.Features.ModelWriting;
using EngineeringBim.Application.Features.WallPlanning;
using EngineeringBim.Revit.Host.Dialogs;
using EngineeringBim.Revit.WallPlanning;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace EngineeringBim.Revit.Host.Commands;

[Transaction(TransactionMode.Manual)]
public sealed class ApplyWallPlanCommand : IExternalCommand
{
    private const string Title = "Criar paredes";

    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            var app = commandData.Application;
            var document = app.ActiveUIDocument?.Document;
            if (document is null || document.IsFamilyDocument)
            {
                TaskDialog.Show(Title, "Abra um projeto para criar as paredes.");
                return Result.Cancelled;
            }
            if (WallPlanFileDialog.Select() is not { } configuration) return Result.Cancelled;

            var service = new RevitWallPlanService(app);
            var preview = service.Preview(document, configuration);
            if (!preview.CanApply)
            {
                new WallPlanPreviewDialog(Title, "Nada foi criado: há conflitos a resolver", WallPlanSummary.Format(configuration, preview), preview)
                    .ShowOver(app.MainWindowHandle);
                return Result.Cancelled;
            }
            if (!Confirm(app, document, configuration, preview)) return Result.Cancelled;
            if (!document.IsValidObject || !document.Equals(app.ActiveUIDocument?.Document))
                throw new InvalidOperationException("O documento ativo mudou. Execute novamente.");

            var result = service.Apply(document, configuration);
            var warnings = ModelWarningSummary.Format(result.Warnings);
            TaskDialog.Show(Title,
                $"Paredes criadas: {result.CreatedWalls}\nVãos criados: {result.CreatedOpenings}\nTipos de parede criados: {result.CreatedTypes}\nParedes reutilizadas: {result.ReusedWalls}"
                + (warnings.Length == 0 ? "" : $"\n\n{warnings}")
                + "\n\nO arquivo não foi salvo.");
            return Result.Succeeded;
        }
        catch (Autodesk.Revit.Exceptions.OperationCanceledException)
        {
            return Result.Cancelled;
        }
        catch (Exception error)
        {
            message = $"Não foi possível criar as paredes. {error.Message}";
            return Result.Failed;
        }
    }

    private static bool Confirm(UIApplication app, Document document, WallPlanConfiguration configuration, WallPlanPreviewResult preview) =>
        new WallPlanPreviewDialog(Title, $"Criar paredes em {document.Title}?", WallPlanSummary.Format(configuration, preview)
            + "\n\nAs paredes existentes não serão alteradas. O arquivo não será salvo automaticamente.", preview, "Criar paredes").ShowOver(app.MainWindowHandle);
}

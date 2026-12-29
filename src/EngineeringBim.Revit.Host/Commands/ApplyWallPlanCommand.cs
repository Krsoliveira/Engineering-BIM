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
    private const string Title = "Criar paredes e pisos";

    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            var app = commandData.Application;
            var document = app.ActiveUIDocument?.Document;
            if (document is null || document.IsFamilyDocument)
            {
                TaskDialog.Show(Title, "Abra um projeto para criar paredes e pisos.");
                return Result.Cancelled;
            }
            if (WallPlanFileDialog.Select() is not { } file) return Result.Cancelled;
            var configuration = file.Configuration;

            var service = new RevitWallPlanService(app);
            var preview = service.Preview(document, configuration);
            var summary = $"{file.Description}\n{WallPlanSummary.Format(configuration, preview)}";
            if (!preview.CanApply)
            {
                new WallPlanPreviewDialog(Title, "Nada foi criado: há conflitos a resolver", summary, preview)
                    .ShowOver(app.MainWindowHandle);
                return Result.Cancelled;
            }
            if (!Confirm(app, document, summary, preview)) return Result.Cancelled;
            if (!document.IsValidObject || !document.Equals(app.ActiveUIDocument?.Document))
                throw new InvalidOperationException("O documento ativo mudou. Execute novamente.");

            var result = service.Apply(document, configuration);
            var warnings = ModelWarningSummary.Format(result.Warnings);
            TaskDialog.Show(Title,
                $"Paredes criadas: {result.CreatedWalls}\nVãos criados: {result.CreatedOpenings}\nTipos de parede criados: {result.CreatedTypes}\nParedes reutilizadas: {result.ReusedWalls}"
                + $"\nPisos criados: {result.CreatedFloors}\nTipos de piso criados: {result.CreatedFloorTypes}\nPisos reutilizados: {result.ReusedFloors}"
                + $"\nPortas e janelas criadas: {result.CreatedInserts}\nPortas e janelas reutilizadas: {result.ReusedInserts}"
                + (result.CreatedInserts == 0 ? "" : "\n\nConfira na planta o sentido de abertura das portas e janelas criadas.")
                + (result.CutDifferences.Count == 0 ? "" : $"\n\nConfira o recorte destas paredes:\n{string.Join("\n", result.CutDifferences)}")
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
            message = $"Não foi possível criar paredes e pisos. {error.Message}";
            return Result.Failed;
        }
    }

    private static bool Confirm(UIApplication app, Document document, string summary, WallPlanPreviewResult preview) =>
        new WallPlanPreviewDialog(Title, $"Criar paredes e pisos em {document.Title}?",
            summary + DescribeEffects(preview) + " O arquivo não será salvo automaticamente.", preview, Title).ShowOver(app.MainWindowHandle);

    // Uma porta ou janela nova recorta a parede que já existe. É o único efeito em um elemento existente.
    private static string DescribeEffects(WallPlanPreviewResult preview)
    {
        var walls = WallPlanSummary.FindExistingWallsToCut(preview);
        return "\n\nParedes, pisos, portas e janelas existentes não serão movidos, trocados nem apagados."
            + (walls.Count == 0 ? "" : $" Portas e janelas novas vão recortar paredes já criadas: {string.Join(", ", walls)}.");
    }
}

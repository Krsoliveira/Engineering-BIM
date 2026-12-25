using System.Globalization;
using System.IO;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using EngineeringBim.Application.Features.LevelPlanning;
using EngineeringBim.Application.Features.ModelWriting;
using EngineeringBim.Revit.LevelPlanning;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace EngineeringBim.Revit.Host.Commands;

[Transaction(TransactionMode.Manual)]
public sealed class ApplyLevelPlanCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            var app = commandData.Application;
            var document = app.ActiveUIDocument?.Document;
            if (document is null || document.IsFamilyDocument)
            {
                TaskDialog.Show("Criar níveis", "Abra um projeto para configurar os níveis.");
                return Result.Cancelled;
            }

            var file = new OpenFileDialog
            {
                Title = "Selecionar proposta de níveis",
                Filter = "Configuração JSON (*.json)|*.json",
                CheckFileExists = true
            };
            if (file.ShowDialog() != true) return Result.Cancelled;

            var configuration = LevelPlanConfiguration.Parse(File.ReadAllText(file.FileName));
            var service = new RevitLevelPlanService(app);
            var plan = service.Preview(document, configuration);
            if (plan.Any(item => item.Action == LevelPlanAction.Conflict))
            {
                TaskDialog.Show("Criar níveis", "A proposta contém conflitos. Use a prévia para revisá-los.");
                return Result.Cancelled;
            }

            var lines = plan.Select(item =>
                $"{item.Definition.Name} · {item.Definition.ProjectElevationMillimeters!.Value.ToString("0.###", CultureInfo.GetCultureInfo("pt-BR"))} mm · " +
                $"{(item.Action == LevelPlanAction.Create ? "Criar nível" : "Reutilizar nível")}" +
                $"{(item.NeedsFloorPlan ? " · Criar planta" : "")}");
            using var dialog = new TaskDialog("Criar níveis e plantas")
            {
                TitleAutoPrefix = false,
                MainInstruction = $"Aplicar proposta em {document.Title}?",
                MainContent = string.Join("\n", lines) + "\n\nConfira as cotas relativas ao projeto. O arquivo não será salvo automaticamente.",
                CommonButtons = TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No,
                DefaultButton = TaskDialogResult.No
            };
            if (dialog.Show() != TaskDialogResult.Yes) return Result.Cancelled;
            if (!document.IsValidObject || !document.Equals(app.ActiveUIDocument?.Document))
                throw new InvalidOperationException("O documento ativo mudou. Execute novamente.");

            var result = service.Apply(document, configuration);
            var warnings = ModelWarningSummary.Format(result.Warnings);
            TaskDialog.Show("Criar níveis",
                $"Níveis criados: {result.CreatedLevels}\nPlantas criadas: {result.CreatedPlans}\nNíveis reutilizados: {result.ReusedLevels}"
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
            message = $"Não foi possível criar níveis e plantas. {error.Message}";
            return Result.Failed;
        }
    }
}
using System.Globalization;
using System.IO;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using EngineeringBim.Application.Features.LevelPlanning;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace EngineeringBim.Revit.Host.Commands;

[Transaction(TransactionMode.ReadOnly)]
public sealed class PreviewLevelPlanCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            var inventory = Bootstrap.CompositionRoot.CreateLevelInventory(commandData.Application).Execute();
            if (inventory is null)
            {
                TaskDialog.Show("Prévia de níveis", "Abra um projeto para comparar os níveis.");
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
            var plan = LevelPlanPreview.Create(configuration, inventory);
            var details = new StringBuilder();
            foreach (var item in plan)
            {
                var elevation = item.Definition.ProjectElevationMillimeters?.ToString("0.###",
                    CultureInfo.GetCultureInfo("pt-BR")) ?? "Não informada";
                var action = item.Action switch
                {
                    LevelPlanAction.Reuse => "Reutilizar",
                    LevelPlanAction.Create => "Criar",
                    _ => "Conflito"
                };
                details.AppendLine($"{item.Definition.Name} · {elevation} mm · {action}");
                details.AppendLine(item.Explanation);
                if (item.NeedsFloorPlan) details.AppendLine("Planta de piso proposta.");
                details.AppendLine();
            }

            using var dialog = new TaskDialog("Prévia de níveis")
            {
                TitleAutoPrefix = false,
                MainInstruction = inventory.DocumentTitle,
                MainContent = $"Propostas: {plan.Count}. Conflitos: {plan.Count(item => item.Action == LevelPlanAction.Conflict)}. " +
                    "Consulte os detalhes para revisar as cotas relativas ao projeto.",
                ExpandedContent = details.ToString(),
                FooterText = "Engineering BIM · Consulta somente leitura",
                CommonButtons = TaskDialogCommonButtons.Close
            };
            dialog.Show();
            return Result.Succeeded;
        }
        catch (Autodesk.Revit.Exceptions.OperationCanceledException)
        {
            return Result.Cancelled;
        }
        catch (Exception error)
        {
            message = $"Não foi possível preparar a prévia de níveis. {error.Message}";
            return Result.Failed;
        }
    }
}
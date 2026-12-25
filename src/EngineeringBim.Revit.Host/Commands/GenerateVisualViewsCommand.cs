using System.IO;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;
using EngineeringBim.Application.Features.ModelWriting;
using EngineeringBim.Application.Features.VisualViews;
using EngineeringBim.Revit.VisualViews;

namespace EngineeringBim.Revit.Host.Commands;

[Transaction(TransactionMode.Manual)]
public sealed class GenerateVisualViewsCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            var application = commandData.Application;
            var document = application.ActiveUIDocument?.Document;
            if (document is null)
            {
                TaskDialog.Show("V01 / V02", "Abra um projeto para gerenciar as vistas.");
                return Result.Cancelled;
            }

            var path = Path.Combine(Path.GetDirectoryName(typeof(GenerateVisualViewsCommand).Assembly.Location)!,
                "visualization-views.json");
            var configuration = VisualViewConfiguration.Parse(File.ReadAllText(path));
            var service = new RevitVisualViewService();
            var plan = service.Preview(document, configuration);
            var details = string.Join("\n", plan.Select(item =>
                $"{item.Definition.Name} — {(item.ExistingUniqueId is null ? "criar" : "conferir e atualizar se necessário")}"));

            using var confirmation = new TaskDialog("V01 / V02")
            {
                TitleAutoPrefix = false,
                MainInstruction = $"Gerenciar vistas em {document.Title}?",
                MainContent = details + "\n\nA operação altera apenas as vistas gerenciadas neste documento. O arquivo não será salvo automaticamente.",
                CommonButtons = TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No,
                DefaultButton = TaskDialogResult.No
            };
            if (confirmation.Show() != TaskDialogResult.Yes) return Result.Cancelled;

            var active = application.ActiveUIDocument?.Document;
            if (!document.IsValidObject || active is null || !active.Equals(document))
                throw new InvalidOperationException("O documento ativo mudou. Execute o comando novamente.");

            var result = service.Apply(document, configuration);
            var warnings = ModelWarningSummary.Format(result.Warnings);
            TaskDialog.Show("V01 / V02",
                $"Criadas {result.Created} · Atualizadas {result.Updated} · Sem alteração {result.Unchanged}."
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
            message = $"Não foi possível gerenciar as vistas. {error.Message}";
            return Result.Failed;
        }
    }
}

using System.IO;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using EngineeringBim.Application.Features.ModelWriting;
using EngineeringBim.Application.Features.StoryViews;
using EngineeringBim.Revit.StoryViews;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace EngineeringBim.Revit.Host.Commands;

[Transaction(TransactionMode.Manual)]
public sealed class CreateStoryViewsCommand : IExternalCommand
{
    private const string Title = "Vistas por pavimento";

    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            var app = commandData.Application;
            var document = app.ActiveUIDocument?.Document;
            if (document is null || document.IsFamilyDocument)
            {
                TaskDialog.Show(Title, "Abra um projeto para criar as vistas.");
                return Result.Cancelled;
            }

            var file = new OpenFileDialog
            {
                Title = "Selecionar arquivo de vistas",
                Filter = "Configuração JSON (*.json)|*.json",
                CheckFileExists = true
            };
            if (file.ShowDialog() != true) return Result.Cancelled;

            var configuration = StoryViewConfiguration.Parse(File.ReadAllText(file.FileName));
            var service = new RevitStoryViewService(app);
            var plan = service.Preview(document, configuration);
            var summary = StoryViewSummary.Format(configuration, plan);
            if (!plan.CanApply || !plan.HasViewsToCreate)
            {
                TaskDialog.Show(Title, summary + "\n\nNenhuma vista foi criada.");
                return Result.Cancelled;
            }

            using var confirmation = new TaskDialog(Title)
            {
                TitleAutoPrefix = false,
                MainInstruction = $"Criar vistas em {document.Title}?",
                MainContent = summary + "\n\nAs vistas que já existem não serão alteradas. O arquivo não será salvo automaticamente.",
                CommonButtons = TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No,
                DefaultButton = TaskDialogResult.No
            };
            if (confirmation.Show() != TaskDialogResult.Yes) return Result.Cancelled;
            if (!document.IsValidObject || !document.Equals(app.ActiveUIDocument?.Document))
                throw new InvalidOperationException("O documento ativo mudou. Execute o comando novamente.");

            var result = service.Apply(document, configuration);
            var warnings = ModelWarningSummary.Format(result.Warnings);
            TaskDialog.Show(Title,
                $"Vistas criadas: {result.Created}\nVistas mantidas: {result.Kept}"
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
            message = $"Não foi possível criar as vistas por pavimento. {error.Message}";
            return Result.Failed;
        }
    }
}

using System.IO;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using EngineeringBim.Application.Features.VisualExports;
using EngineeringBim.Revit.Host.Dialogs;
using EngineeringBim.Revit.VisualExports;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace EngineeringBim.Revit.Host.Commands;

[Transaction(TransactionMode.Manual)]
public sealed class ExportVisualViewsCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            var application = commandData.Application;
            var document = application.ActiveUIDocument?.Document;
            if (document is null)
            {
                TaskDialog.Show("Exportar vistas", "Abra um projeto com as vistas gerenciadas V01 e V02.");
                return Result.Cancelled;
            }

            var folder = Path.GetDirectoryName(typeof(ExportVisualViewsCommand).Assembly.Location)!;
            var configuration = VisualExportConfiguration.Parse(File.ReadAllText(Path.Combine(folder, "visualization-exports.json")));
            var service = new RevitVisualExportService();
            var preview = service.Preview(document, configuration);
            var dialog = new VisualExportDialog();
            if (application.MainWindowHandle != IntPtr.Zero)
                new WindowInteropHelper(dialog).Owner = application.MainWindowHandle;
            if (dialog.ShowDialog() != true || dialog.Request is not { } request) return Result.Cancelled;

            var details = string.Join("\n", preview.Select(view => $"{view.Id} — {view.Name}\n    Fase {view.Phase ?? "não definida"}"
                + (configuration.IncludesIfc ? string.Concat(ElementPhaseExport.DescribeOmissions(view).Select(line => $"\n    {line}")) : "")));
            using var confirmation = new TaskDialog("Exportar vistas")
            {
                TitleAutoPrefix = false,
                MainInstruction = "Confirmar exportação das vistas?",
                MainContent = details + $"\n\nProjeto {request.ProjectCode} · Revisão {request.Revision}"
                    + $"\nFormatos {string.Join(", ", configuration.Formats)}"
                    + $"\nLargura PNG solicitada {configuration.ImageWidthPixels} pixels"
                    + $"\nPasta de saída {request.OutputRoot}"
                    + "\n\nO IFC usa transação temporária com reversão. O comando não salva o modelo.",
                CommonButtons = TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No,
                DefaultButton = TaskDialogResult.No
            };
            if (confirmation.Show() != TaskDialogResult.Yes) return Result.Cancelled;

            var active = application.ActiveUIDocument?.Document;
            if (!document.IsValidObject || active is null || !active.Equals(document))
                throw new InvalidOperationException("O documento ativo mudou. Execute o comando novamente.");

            var result = service.Export(document, configuration, request, preview);
            TaskDialog.Show("Exportar vistas", $"Arquivos exportados em {result.Directory}\n"
                + string.Concat((result.Manifest.WallPhases ?? []).Select(audit => $"\n{audit.Describe()}\n"))
                + string.Concat((result.Manifest.ElementPhases ?? []).Where(audit => audit.OmittedByPhase.Total > 0).Select(audit => $"\n{audit.Describe()}\n"))
                + "\nA conferência visual e geométrica ainda deve ser realizada.");
            return Result.Succeeded;
        }
        catch (Autodesk.Revit.Exceptions.OperationCanceledException)
        {
            return Result.Cancelled;
        }
        catch (Exception error)
        {
            message = $"Não foi possível exportar as vistas. {error.Message}";
            return Result.Failed;
        }
    }
}
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using EngineeringBim.Revit.Host.Bootstrap;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace EngineeringBim.Revit.Host.Commands;

[Transaction(TransactionMode.ReadOnly)]
public sealed class InspectModelCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            var info = CompositionRoot.CreateInspector(commandData.Application).Execute();
            if (info is null)
            {
                TaskDialog.Show("Model Inspector", "Abra um projeto ou uma família para consultar suas informações.");
                return Result.Cancelled;
            }

            using var dialog = new TaskDialog("Model Inspector")
            {
                TitleAutoPrefix = false,
                MainInstruction = info.DocumentTitle,
                MainContent = $"Tipo de documento: {(info.IsFamilyDocument ? "Família" : "Projeto")}\n" +
                    $"Compartilhamento de trabalho: {(info.IsWorkshared ? "Sim" : "Não")}\n\n" +
                    $"Revit: {info.RevitVersion}\nBuild interna: {info.RevitBuild}",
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
            message = $"Não foi possível consultar o modelo ({error.GetType().Name}). Verifique o documento ativo.";
            return Result.Failed;
        }
    }
}

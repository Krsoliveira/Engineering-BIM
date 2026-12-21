using System.Globalization;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace EngineeringBim.Revit.Host.Commands;

[Transaction(TransactionMode.ReadOnly)]
public sealed class InspectLevelsCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            var inventory = Bootstrap.CompositionRoot.CreateLevelInventory(commandData.Application).Execute();
            if (inventory is null)
            {
                TaskDialog.Show("Inventário de níveis", "Abra um projeto para consultar seus níveis.");
                return Result.Cancelled;
            }

            var details = new StringBuilder();
            foreach (var level in inventory.Levels)
            {
                details.AppendLine($"{level.Name} (ID {level.Id})");
                details.AppendLine($"Elevação: {Format(level.ElevationMillimeters)} mm");
                details.AppendLine($"Elevação relativa ao projeto: {Format(level.ProjectElevationMillimeters)} mm");
                details.AppendLine($"Elementos com LevelId: {level.ElementsWithLevelId}");
                details.AppendLine($"Paredes com base no nível: {level.WallsAtBase}");
                details.AppendLine($"Paredes com topo no nível: {level.WallsAtTop}");
                foreach (var plan in level.Plans)
                    details.AppendLine($"  {plan.Name} ({plan.ViewType})");
                if (level.Plans.Count == 0) details.AppendLine("  Sem plantas associadas.");
                details.AppendLine();
            }

            using var dialog = new TaskDialog("Inventário de níveis")
            {
                TitleAutoPrefix = false,
                MainInstruction = inventory.DocumentTitle,
                MainContent = $"Níveis encontrados: {inventory.Levels.Count}",
                ExpandedContent = details.Length == 0 ? "Nenhum nível encontrado." : details.ToString(),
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
            message = $"Não foi possível consultar os níveis ({error.GetType().Name}). Verifique o documento ativo.";
            return Result.Failed;
        }
    }

    private static string Format(double value) => value.ToString("0.###", CultureInfo.GetCultureInfo("pt-BR"));
}
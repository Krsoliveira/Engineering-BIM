using System.Globalization;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using EngineeringBim.Application.Features.WallTakeoffs;
using EngineeringBim.Domain.Quantities;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;
using OpenFolderDialog = Microsoft.Win32.OpenFolderDialog;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace EngineeringBim.Revit.Host.Commands;

/// <summary>Measures the walls of an exported IFC. The open model is neither read nor changed.</summary>
[Transaction(TransactionMode.ReadOnly)]
public sealed class MeasureWallsCommand : IExternalCommand
{
    private const string Title = "Levantar paredes";

    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            if (SelectFile("Selecionar o IFC exportado", "Arquivo IFC (*.ifc)|*.ifc") is not { } ifc) return Result.Cancelled;
            if (SelectFile("Selecionar a classificação das paredes", "Classificação JSON (*.json)|*.json") is not { } rules) return Result.Cancelled;
            var folder = new OpenFolderDialog { Title = "Selecionar a pasta de saída", Multiselect = false };
            if (folder.ShowDialog() != true) return Result.Cancelled;

            var result = WallTakeoffRun.Execute(ifc, rules, folder.FolderName, DateTimeOffset.UtcNow, Guid.NewGuid());
            Show(result);
            return Result.Succeeded;
        }
        catch (Autodesk.Revit.Exceptions.OperationCanceledException) { return Result.Cancelled; }
        catch (Exception error)
        {
            message = $"Não foi possível levantar as paredes. {error.Message}";
            return Result.Failed;
        }
    }

    private static string? SelectFile(string title, string filter)
    {
        var dialog = new OpenFileDialog { Title = title, Filter = filter, CheckFileExists = true };
        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    private static void Show(WallTakeoffRunResult result)
    {
        var takeoff = result.Takeoff;
        var details = new StringBuilder();
        foreach (var s in takeoff.Subtotals)
            details.AppendLine($"{s.Category} · {s.TypeName ?? "sem tipo"} · fase {WallTakeoffReport.DescribePhase(s.PhaseStatus, s.CreatedPhase)}: {Format(s.NetAreaSquareMeters)} m² em {s.MeasuredWalls} parede(s), {s.WallsForReview} a revisar");
        foreach (var line in takeoff.Lines.Where(line => !line.CountsInSubtotal))
            details.AppendLine($"Revisar parede {line.Wall.Tag}: " + (line.Check.Status == WallAreaStatus.Divergent
                ? $"a área difere do volume em {Format(line.Check.DifferenceSquareMeters!.Value)} m²." : line.Wall.PendingReason));
        foreach (var line in takeoff.Lines.Where(line => line.Wall.Phase.PendingReason is not null))
            details.AppendLine($"Fase pendente na parede {line.Wall.Tag}: {line.Wall.Phase.PendingReason}");
        int pendingOpenings = takeoff.Lines.Sum(line => line.Wall.Openings.Count(opening => opening.PendingReason is not null));
        using var dialog = new TaskDialog(Title)
        {
            TitleAutoPrefix = false,
            MainInstruction = $"Alvenaria: {Format(takeoff.MasonryNetAreaSquareMeters)} m² de área líquida",
            MainContent = $"Paredes a revisar: {takeoff.Subtotals.Sum(s => s.WallsForReview)} · Vãos pendentes: {pendingOpenings}"
                + $"\nFase {WallTakeoffReport.DescribePhases(takeoff)}. O total soma todas as fases.\nResultado {WallTakeoffReport.Release}.\nArquivos em {result.Directory}",
            ExpandedContent = details.ToString(),
            FooterText = "Engineering BIM · Consulta somente leitura",
            CommonButtons = TaskDialogCommonButtons.Close
        };
        dialog.Show();
    }

    private static string Format(double value) => value.ToString("N3", CultureInfo.GetCultureInfo("pt-BR"));
}

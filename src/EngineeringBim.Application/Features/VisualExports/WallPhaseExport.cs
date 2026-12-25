using EngineeringBim.Application.Features.WallTakeoffs;

namespace EngineeringBim.Application.Features.VisualExports;

/// <summary>Situation of a wall in the phase of the exported view. The exporter leaves out all but the first one.</summary>
public enum WallSituation { InPhase, Demolished, Temporary, Future }

/// <summary>A wall read from the model. The tag is the element id, as in the IFC.</summary>
public sealed record ModelWall(string Tag, string? CreatedPhase, string? DemolishedPhase, WallSituation Situation);

/// <summary>Walls that the phase of the view leaves out of the IFC.</summary>
public sealed record WallPhaseOmissions(int Demolished, int Temporary, int Future)
{
    public int Total => Demolished + Temporary + Future;

    public static WallPhaseOmissions Count(IEnumerable<ModelWall> walls)
    {
        var counts = walls.CountBy(wall => wall.Situation).ToDictionary();
        return new(counts.GetValueOrDefault(WallSituation.Demolished), counts.GetValueOrDefault(WallSituation.Temporary),
            counts.GetValueOrDefault(WallSituation.Future));
    }

    public string Describe() => $"{Total} ({Demolished} demolida(s), {Temporary} temporária(s), {Future} futura(s))";
}

public sealed record WallPhaseAudit(string ViewId, string? ViewPhase, int WallsInFile, int WallsWithoutPhase,
    WallPhaseOmissions OmittedByPhase, IReadOnlyList<string> OmittedByPhaseIds, IReadOnlyList<string> OtherMissingIds)
{
    public string Describe() => $"{ViewId}, fase {ViewPhase ?? "não definida"}: {WallsInFile} parede(s) no IFC. Fora pela fase: {OmittedByPhase.Describe()}."
        + (OtherMissingIds.Count == 0 ? "" : $" Fora por outro motivo, como visibilidade, recorte ou parede cortina: {OtherMissingIds.Count}.")
        + (WallsWithoutPhase == 0 ? "" : $" Sem fase no modelo: {WallsWithoutPhase}.");
}

/// <summary>Writes the phases to the IFC and checks the file, because the exporter reports success even without them (ADR-029).</summary>
public static class WallPhaseExport
{
    private const int ListedProblems = 5;

    /// <summary>
    /// Property set definition for the Revit exporter. It takes the parameter names shown in the current Revit language:
    /// in Revit 2026.5 the BuiltInParameter form exports nothing and gives no warning.
    /// </summary>
    public static string Definition(string createdParameter, string demolishedParameter)
    {
        if (new[] { createdParameter, demolishedParameter }.Any(name => string.IsNullOrWhiteSpace(name) || name.IndexOfAny(['\t', '\r', '\n']) >= 0)
            || createdParameter == demolishedParameter)
            throw new InvalidOperationException("O Revit não informou nomes válidos para os parâmetros de fase.");
        return $"PropertySet:\t{WallPhase.PropertySetName}\tI\tIfcWall\n"
            + $"\t{WallPhase.CreatedPropertyName}\tLabel\t{createdParameter}\n"
            + $"\t{WallPhase.DemolishedPropertyName}\tLabel\t{demolishedParameter}\n";
    }

    /// <summary>Compares the file with the model. Throws when a wall of the file does not have the phases of the model.</summary>
    public static WallPhaseAudit Check(string viewId, string? viewPhase, IReadOnlyList<IfcWallPhase> file, IReadOnlyList<ModelWall> model)
    {
        var byTag = model.ToDictionary(wall => wall.Tag, StringComparer.Ordinal);
        var problems = file.Where(wall => wall.Tag is null || !byTag.TryGetValue(wall.Tag, out var expected)
            || wall.Phase != new WallPhase(expected.CreatedPhase, expected.DemolishedPhase, null)).ToArray();
        if (problems.Length != 0)
            throw new InvalidDataException($"A fase não confere com o modelo em {problems.Length} de {file.Count} parede(s) do IFC da vista {viewId}: "
                + string.Join(", ", problems.Take(ListedProblems).Select(wall => wall.Tag ?? wall.GlobalId ?? "sem identificação"))
                + (problems.Length > ListedProblems ? "…" : "") + ". Não use esse arquivo.");

        var exported = file.Select(wall => wall.Tag!).ToHashSet(StringComparer.Ordinal);
        var missing = model.Where(wall => !exported.Contains(wall.Tag)).ToArray();
        var byPhase = missing.Where(wall => wall.Situation != WallSituation.InPhase).ToArray();
        return new(viewId, viewPhase, file.Count, file.Count(wall => wall.Phase.Status != WallPhaseStatus.Informed), WallPhaseOmissions.Count(byPhase),
            byPhase.Select(wall => wall.Tag).ToArray(),
            missing.Where(wall => wall.Situation == WallSituation.InPhase).Select(wall => wall.Tag).ToArray());
    }
}

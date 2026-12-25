using EngineeringBim.Application.Ifc;

namespace EngineeringBim.Application.Features.VisualExports;

/// <summary>An element read from the model. The tag is the element id, as in the IFC.</summary>
public sealed record ModelElement(string Tag, PhaseSituation Situation);

public sealed record ElementPhaseAudit(string ViewId, string Category, int InModel, int InFile,
    PhaseOmissions OmittedByPhase, IReadOnlyList<string> OmittedByPhaseIds, IReadOnlyList<string> OtherMissingIds)
{
    public string Describe() => $"{ViewId}, {Category}: {InFile} de {InModel} no IFC. Fora pela fase: {OmittedByPhase.Describe(masculine: Category == ElementPhaseExport.Floors)}."
        + (OtherMissingIds.Count == 0 ? "" : $" Fora por outro motivo, como categoria oculta na vista ou recorte: {OtherMissingIds.Count}.");
}

/// <summary>Tells which roofs and floors the phase of the view leaves out of the IFC. It warns only: their phase is not written to the file (ADR-029).</summary>
public static class ElementPhaseExport
{
    public const string Roofs = "coberturas";
    public const string Floors = "pisos";
    public const string Scope = "O aviso de fase conta paredes, coberturas e pisos. Outras categorias, como mobiliário, portas e janelas, também podem ficar fora do IFC pela fase e não são contadas.";

    private const int TagField = 7;
    // In these entities the same field holds the long name.
    private static readonly HashSet<string> TypesWithoutTag = ["IFCSITE", "IFCBUILDING", "IFCBUILDINGSTOREY", "IFCSPACE"];

    /// <summary>
    /// Element ids found in the file. One roof is exported as several entities with the same id, and the class can follow a mapping,
    /// so elements are found by id and not counted by class.
    /// </summary>
    public static IReadOnlySet<string> ReadTags(IfcStepDocument document) => document.Entities.Values
        .Where(e => e.Fields.Length > TagField && e.Fields[0].StartsWith('\'') && e.Fields[TagField].StartsWith('\'')
            && !TypesWithoutTag.Contains(e.Type) && !e.Type.EndsWith("TYPE", StringComparison.Ordinal))
        .Select(e => IfcStepValue.Text(e.Fields[TagField])!).ToHashSet(StringComparer.Ordinal);

    public static ElementPhaseAudit Check(string viewId, string category, IReadOnlySet<string> fileTags, IReadOnlyList<ModelElement> model)
    {
        var missing = model.Where(element => !fileTags.Contains(element.Tag)).ToArray();
        var byPhase = missing.Where(element => element.Situation != PhaseSituation.InPhase).ToArray();
        return new(viewId, category, model.Count, model.Count - missing.Length, PhaseOmissions.Count(byPhase.Select(element => element.Situation)),
            byPhase.Select(element => element.Tag).ToArray(),
            missing.Where(element => element.Situation == PhaseSituation.InPhase).Select(element => element.Tag).ToArray());
    }

    /// <summary>One line for each category with elements out of the phase, to show before the export.</summary>
    public static IReadOnlyList<string> DescribeOmissions(VisualExportView view) =>
        new (string Category, PhaseOmissions? Omissions, bool Masculine)[]
            { ("Paredes", view.WallsOutOfPhase, false), ("Coberturas", view.RoofsOutOfPhase, false), ("Pisos", view.FloorsOutOfPhase, true) }
            .Where(item => item.Omissions is { Total: > 0 })
            .Select(item => $"{item.Category} fora do IFC pela fase: {item.Omissions!.Describe(item.Masculine)}").ToArray();
}

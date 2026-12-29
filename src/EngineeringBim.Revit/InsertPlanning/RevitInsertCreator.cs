using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using EngineeringBim.Application.Features.InsertPlanning;
using EngineeringBim.Application.Features.WallPlanning;
using EngineeringBim.Revit.ModelWriting;
using EngineeringBim.Revit.WallPlanning;

namespace EngineeringBim.Revit.InsertPlanning;

/// <summary>ADR-035: inserts the missing doors and windows inside the transaction of the walls. Existing ones are only read.</summary>
internal static class RevitInsertCreator
{
    internal static InsertPreviewItem[] FindItemsToCreate(InsertPlanPreviewResult? plan) =>
        [.. (plan?.Items ?? []).Where(item => item.Action == WallPlanAction.Create)];

    /// <summary>Returns the walls that lost an area different from the one of the openings.</summary>
    internal static IReadOnlyList<string> Create(Document document, InsertPreviewItem[] items, Func<LayoutWall, Wall> findWall, Level level, Phase phase, string projectCode)
    {
        var types = ActivateTypes(document, items);
        document.Regenerate();
        var hosts = items.GroupBy(item => item.Insert.Wall).Select(group => (Definition: group.Key, Wall: findWall(group.Key), Items: group.ToArray())).ToArray();
        var areas = hosts.Select(host => ReadArea(host.Wall)).ToArray();

        var schema = ManagedElementStorage.Inserts.GetOrCreateSchema();
        foreach (var host in hosts)
            foreach (var item in host.Items) CreateInsert(document, item, types[item], host.Wall, level, phase, projectCode, schema);
        document.Regenerate();

        return [.. hosts.Zip(areas, (host, before) => WallCutCheck.Describe(host.Definition.Mark, before, ReadArea(host.Wall), host.Items.Select(item => item.Insert.Opening))).OfType<string>()];
    }

    // O Revit recusa a inserção de um tipo que ainda não foi usado no projeto e está inativo.
    private static Dictionary<InsertPreviewItem, FamilySymbol> ActivateTypes(Document document, InsertPreviewItem[] items)
    {
        var loaded = RevitInsertPlanReader.Types(document).ToArray();
        var types = items.ToDictionary(item => item, item => loaded.First(type => IsSameName(type.FamilyName, item.Insert.Family) && IsSameName(type.Name, item.Insert.Type)));
        foreach (var type in types.Values)
            if (!type.IsActive) type.Activate();
        return types;
    }

    private static void CreateInsert(Document document, InsertPreviewItem item, FamilySymbol type, Wall wall, Level level, Phase phase, string projectCode,
        Autodesk.Revit.DB.ExtensibleStorage.Schema schema)
    {
        var (definition, opening) = (item.Insert.Wall, item.Insert.Opening);
        var point = RevitWallPlanService.PointAlong(definition, opening.StartMillimeters + opening.WidthMillimeters / 2, opening.SillMillimeters, level.ProjectElevation);
        var insert = document.Create.NewFamilyInstance(point, type, wall, level, StructuralType.NonStructural)
            ?? throw new InvalidOperationException($"O Revit não inseriu a esquadria do vão {opening.Mark}.");
        if (insert.get_Parameter(BuiltInParameter.INSTANCE_SILL_HEIGHT_PARAM) is { IsReadOnly: false } sill) sill.Set(RevitWallPlanReader.ToInternal(opening.SillMillimeters));
        insert.get_Parameter(BuiltInParameter.ALL_MODEL_MARK)?.Set(WallPlanPreview.VisibleMarkOf(projectCode, opening.Mark));
        if (!insert.IsPhaseCreatedValid(phase.Id))
            throw new InvalidOperationException($"A esquadria do vão {opening.Mark} não aceita a fase {phase.Name}.");
        insert.CreatedPhaseId = phase.Id;
        ManagedElementStorage.Inserts.Mark(insert, item.Key, schema);
    }

    private static double ReadArea(Wall wall) => UnitUtils.ConvertFromInternalUnits(wall.get_Parameter(BuiltInParameter.HOST_AREA_COMPUTED)?.AsDouble()
        ?? throw new InvalidOperationException($"A parede {wall.Id.Value} não informa a área."), UnitTypeId.SquareMeters);

    private static bool IsSameName(string left, string right) => string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
}

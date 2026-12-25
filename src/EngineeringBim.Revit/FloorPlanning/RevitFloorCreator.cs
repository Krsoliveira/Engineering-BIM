using Autodesk.Revit.DB;
using EngineeringBim.Application.Features.FloorPlanning;
using EngineeringBim.Application.Features.WallPlanning;
using EngineeringBim.Revit.ModelWriting;
using EngineeringBim.Revit.WallPlanning;
using RevitFloorType = Autodesk.Revit.DB.FloorType;

namespace EngineeringBim.Revit.FloorPlanning;

/// <summary>ADR-032: creates the missing floors inside the transaction of the walls. Existing floors are only read.</summary>
internal static class RevitFloorCreator
{
    internal static FloorPreviewItem[] FindItemsToCreate(FloorPlanPreviewResult? plan) =>
        [.. (plan?.Items ?? []).Where(item => item.Action == WallPlanAction.Create)];

    internal static void CreateTypes(Document document, IReadOnlyList<Application.Features.FloorPlanning.FloorType> definitions)
    {
        if (definitions.Count == 0) return;
        var source = CommonTypes(document).OrderBy(type => type.Id.Value).FirstOrDefault()
            ?? throw new InvalidOperationException("O projeto não possui um tipo de piso para servir de base.");
        foreach (var definition in definitions)
        {
            var structure = CompoundStructure.CreateSingleLayerCompoundStructure(MaterialFunctionAssignment.Structure,
                RevitWallPlanReader.ToInternal(definition.ThicknessMillimeters), ElementId.InvalidElementId);
            structure.EndCap = EndCapCondition.NoEndCap; // a condição de borda criada para paredes é recusada em pisos
            ((RevitFloorType)source.Duplicate(definition.Name)).SetCompoundStructure(structure);
        }
    }

    internal static void CreateFloors(Document document, FloorPreviewItem[] items, FloorOutline outline, Level level, Phase phase, string projectCode)
    {
        var types = CommonTypes(document).ToLookup(type => type.Name, StringComparer.OrdinalIgnoreCase);
        var schema = ManagedElementStorage.Floors.GetOrCreateSchema();
        foreach (var item in items)
        {
            var definition = item.Floor;
            using var boundary = CreateBoundary(outline, level.ProjectElevation);
            if (!BoundaryValidation.IsValidHorizontalBoundary([boundary]))
                throw new InvalidOperationException($"O Revit não aceita o contorno do piso {definition.Mark}.");
            var floor = Floor.Create(document, [boundary], types[definition.Type.Name].First().Id, level.Id);
            SetRequired(floor, BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM, RevitWallPlanReader.ToInternal(definition.TopOffsetMillimeters));
            floor.get_Parameter(BuiltInParameter.ALL_MODEL_MARK)?.Set(WallPlanPreview.VisibleMarkOf(projectCode, definition.Mark));
            if (!floor.IsPhaseCreatedValid(phase.Id))
                throw new InvalidOperationException($"O piso {definition.Mark} não aceita a fase {phase.Name}.");
            floor.CreatedPhaseId = phase.Id;
            ManagedElementStorage.Floors.Mark(floor, item.Key, schema);
        }
        document.Regenerate();
    }

    // O tipo de laje de fundação cria outra categoria de elemento.
    private static IEnumerable<RevitFloorType> CommonTypes(Document document) =>
        new FilteredElementCollector(document).OfClass(typeof(RevitFloorType)).Cast<RevitFloorType>().Where(type => !type.IsFoundationSlab);

    private static CurveLoop CreateBoundary(FloorOutline outline, double elevation)
    {
        XYZ[] corners = [.. outline.Corners.Select(corner => new XYZ(RevitWallPlanReader.ToInternal(corner.X), RevitWallPlanReader.ToInternal(corner.Y), elevation))];
        var boundary = new CurveLoop();
        for (int i = 0; i < corners.Length; i++) boundary.Append(Line.CreateBound(corners[i], corners[(i + 1) % corners.Length]));
        return boundary;
    }

    private static void SetRequired(Floor floor, BuiltInParameter parameter, double value)
    {
        if (floor.get_Parameter(parameter)?.Set(value) != true)
            throw new InvalidOperationException($"O Revit não aceitou {LabelUtils.GetLabelFor(parameter)} do piso.");
    }
}

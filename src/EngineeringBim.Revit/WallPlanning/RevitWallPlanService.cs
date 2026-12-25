using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using EngineeringBim.Application.Features.WallPlanning;
using EngineeringBim.Revit.FloorPlanning;
using EngineeringBim.Revit.ModelWriting;
using EngineeringBim.Revit.VisualViews;

namespace EngineeringBim.Revit.WallPlanning;

public sealed record WallPlanResult(int CreatedWalls, int CreatedOpenings, int CreatedTypes, int ReusedWalls,
    int CreatedFloors, int CreatedFloorTypes, int ReusedFloors, IReadOnlyList<string> Warnings);

/// <summary>ADR-030 and ADR-032: creates the missing walls and floors in one transaction. Existing ones are only read.</summary>
public sealed class RevitWallPlanService(UIApplication application)
{
    private sealed record Target(Level Level, Phase Phase, WallType? TypeToDuplicate, string ProjectCode);

    public WallPlanPreviewResult Preview(Document document, WallPlanConfiguration configuration)
    {
        ValidateDocument(document);
        return WallPlanPreview.Create(configuration, RevitWallPlanReader.Read(document, configuration.Phase));
    }

    public WallPlanResult Apply(Document document, WallPlanConfiguration configuration)
    {
        var plan = Preview(document, configuration);
        if (!plan.CanApply) throw new InvalidOperationException("Resolva todos os conflitos antes de criar.");
        var items = plan.Items.Where(item => item.Action == WallPlanAction.Create).ToArray();
        var floors = RevitFloorCreator.FindItemsToCreate(plan.Floors);
        int reused = plan.Items.Count - items.Length, reusedFloors = (plan.Floors?.Items.Count ?? 0) - floors.Length;
        if (items.Length == 0 && floors.Length == 0) return new WallPlanResult(0, 0, 0, reused, 0, 0, reusedFloors, []);
        var target = FindTarget(document, configuration, plan);
        EnsureWithinRevitLimits(items);

        using var transaction = new Transaction(document, "Criar paredes e pisos por medidas");
        if (transaction.Start() != TransactionStatus.Started)
            throw new InvalidOperationException("Não foi possível iniciar a transação.");

        var failures = new RollBackOnViewErrors();
        try
        {
            var options = transaction.GetFailureHandlingOptions();
            options.SetFailuresPreprocessor(failures);
            options.SetClearAfterRollback(true);
            options.SetForcedModalHandling(true);
            transaction.SetFailureHandlingOptions(options);

            foreach (var type in plan.TypesToCreate) CreateType(target.TypeToDuplicate!, type);
            if (items.Length > 0) CreateWalls(document, items, target);
            if (floors.Length > 0)
            {
                RevitFloorCreator.CreateTypes(document, plan.Floors!.TypesToCreate);
                RevitFloorCreator.CreateFloors(document, floors, plan.Floors.Outline!, target.Level, target.Phase, target.ProjectCode);
            }
            EnsureModelMatchesTheFile(document, configuration);

            var status = transaction.Commit();
            if (status != TransactionStatus.Committed)
                throw new InvalidOperationException("A transação não foi confirmada. " +
                    (failures.Messages.Count == 0 ? status.ToString() : string.Join(" | ", failures.Messages)));
            return new WallPlanResult(items.Length, items.Sum(item => item.Wall.Openings.Count), plan.TypesToCreate.Count, reused,
                floors.Length, plan.Floors?.TypesToCreate.Count ?? 0, reusedFloors, failures.Warnings);
        }
        catch (Exception error)
        {
            RevitModelWriting.RollBackOrWarn(transaction, error);
            throw;
        }
    }

    private static Target FindTarget(Document document, WallPlanConfiguration configuration, WallPlanPreviewResult plan)
    {
        var level = new FilteredElementCollector(document).OfClass(typeof(Level)).Cast<Level>().First(item => item.Name == configuration.BaseLevel);
        var phase = document.Phases.Cast<Phase>().First(item => item.Name == configuration.Phase);
        var basicType = BasicTypes(document).OrderBy(type => type.Id.Value).FirstOrDefault();
        if (plan.TypesToCreate.Count > 0 && basicType is null)
            throw new InvalidOperationException("O projeto não possui um tipo de parede básica para servir de base.");
        return new(level, phase, basicType, configuration.ProjectCode!);
    }

    private static IEnumerable<WallType> BasicTypes(Document document) =>
        new FilteredElementCollector(document).OfClass(typeof(WallType)).Cast<WallType>().Where(type => type.Kind == WallKind.Basic);

    private static void EnsureWithinRevitLimits(IEnumerable<WallPlanItem> items)
    {
        foreach (var (wall, _, _, _, _) in items)
            if (!XYZ.IsWithinLengthLimits(ToPoint(wall.StartX, wall.StartY, wall.HeightMillimeters)) || !XYZ.IsWithinLengthLimits(ToPoint(wall.EndX, wall.EndY, 0)))
                throw new InvalidOperationException($"A parede {wall.Mark} está fora dos limites de projeto do Revit.");
    }

    private static void CreateType(WallType source, WallPlanType definition)
    {
        var type = (WallType)source.Duplicate(definition.Name!);
        type.SetCompoundStructure(CompoundStructure.CreateSingleLayerCompoundStructure(MaterialFunctionAssignment.Structure,
            RevitWallPlanReader.ToInternal(definition.ThicknessMillimeters!.Value), ElementId.InvalidElementId));
    }

    private static void CreateWalls(Document document, WallPlanItem[] items, Target target)
    {
        var types = BasicTypes(document).ToLookup(type => type.Name, StringComparer.OrdinalIgnoreCase);
        var schema = ManagedElementStorage.Walls.GetOrCreateSchema();
        var created = items.Select(item => (Definition: item.Wall, Wall: CreateWall(document, item, types[item.Wall.WallType].First(), target, schema))).ToArray();
        document.Regenerate();
        foreach (var (definition, wall) in created)
            foreach (var opening in definition.Openings) CreateOpening(document, wall, definition, opening, target.Level.ProjectElevation);
        document.Regenerate();
    }

    private static Wall CreateWall(Document document, WallPlanItem item, WallType type, Target target, Autodesk.Revit.DB.ExtensibleStorage.Schema schema)
    {
        var definition = item.Wall;
        var elevation = new XYZ(0, 0, target.Level.ProjectElevation);
        using var axis = Line.CreateBound(ToPoint(definition.StartX, definition.StartY, 0) + elevation, ToPoint(definition.EndX, definition.EndY, 0) + elevation);
        var wall = Wall.Create(document, axis, type.Id, target.Level.Id, RevitWallPlanReader.ToInternal(definition.HeightMillimeters), 0, false, false);
        wall.get_Parameter(BuiltInParameter.WALL_KEY_REF_PARAM)?.Set((int)WallLocationLine.WallCenterline);
        wall.get_Parameter(BuiltInParameter.ALL_MODEL_MARK)?.Set(WallPlanPreview.VisibleMarkOf(target.ProjectCode, definition.Mark));
        if (!wall.IsPhaseCreatedValid(target.Phase.Id))
            throw new InvalidOperationException($"A parede {definition.Mark} não aceita a fase {target.Phase.Name}.");
        wall.CreatedPhaseId = target.Phase.Id;
        ManagedElementStorage.Walls.Mark(wall, item.Key, schema);
        return wall;
    }

    private static void CreateOpening(Document document, Wall wall, LayoutWall definition, LayoutOpening opening, double baseElevation)
    {
        XYZ Corner(double along, double height)
        {
            double ratio = along / definition.LengthMillimeters;
            return ToPoint(definition.StartX + (definition.EndX - definition.StartX) * ratio,
                definition.StartY + (definition.EndY - definition.StartY) * ratio, height) + new XYZ(0, 0, baseElevation);
        }
        document.Create.NewOpening(wall, Corner(opening.StartMillimeters, opening.SillMillimeters), Corner(opening.EndMillimeters, opening.TopMillimeters));
    }

    // Relê o modelo e repete a comparação: depois de criar, toda parede e todo piso do arquivo precisam ser reutilizáveis.
    private static void EnsureModelMatchesTheFile(Document document, WallPlanConfiguration configuration)
    {
        var check = WallPlanPreview.Create(configuration, RevitWallPlanReader.Read(document, configuration.Phase));
        if (!check.IsAlreadyInTheModel)
            throw new InvalidOperationException($"O resultado diverge do arquivo de medidas. {WallPlanSummary.DescribeDivergence(check)}");
    }

    private static XYZ ToPoint(double x, double y, double z) =>
        new(RevitWallPlanReader.ToInternal(x), RevitWallPlanReader.ToInternal(y), RevitWallPlanReader.ToInternal(z));

    private void ValidateDocument(Document document)
    {
        RevitModelWriting.EnsureWritable(document);
        if (!document.Equals(application.ActiveUIDocument?.Document))
            throw new InvalidOperationException("O documento ativo mudou. Execute o comando novamente.");
    }
}

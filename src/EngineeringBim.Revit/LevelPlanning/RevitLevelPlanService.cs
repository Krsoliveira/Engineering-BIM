using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using EngineeringBim.Application.Features.LevelPlanning;
using EngineeringBim.Revit.ModelWriting;
using EngineeringBim.Revit.Readers;
using EngineeringBim.Revit.VisualViews;

namespace EngineeringBim.Revit.LevelPlanning;

public sealed record LevelPlanResult(
    int CreatedLevels, int CreatedPlans, int ReusedLevels, IReadOnlyList<string> Warnings);

public sealed class RevitLevelPlanService(UIApplication application)
{
    public IReadOnlyList<LevelPlanItem> Preview(Document document, LevelPlanConfiguration configuration)
    {
        ValidateDocument(document);
        var inventory = new RevitLevelInventoryReader(application).Read()
            ?? throw new InvalidOperationException("Não foi possível ler os níveis do projeto.");
        return LevelPlanPreview.Create(configuration, inventory);
    }

    public LevelPlanResult Apply(Document document, LevelPlanConfiguration configuration)
    {
        var plan = Preview(document, configuration);
        if (plan.Any(item => item.Action == LevelPlanAction.Conflict))
            throw new InvalidOperationException("Resolva todos os conflitos antes de criar níveis.");

        var needsPlans = plan.Any(item => item.NeedsFloorPlan);
        var floorPlanType = needsPlans
            ? new FilteredElementCollector(document).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>()
                .Where(type => type.ViewFamily == ViewFamily.FloorPlan)
                .OrderBy(type => type.Id.Value).FirstOrDefault()
                ?? throw new InvalidOperationException("O projeto não possui tipo de planta de piso.")
            : null;
        if (plan.All(item => item.Action == LevelPlanAction.Reuse && !item.NeedsFloorPlan))
            return new LevelPlanResult(0, 0, plan.Count, []);

        using var transaction = new Transaction(document, "Criar níveis e plantas");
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

            var levelsCreated = 0;
            var plansCreated = 0;
            var reused = 0;
            foreach (var item in plan)
            {
                Level level;
                if (item.Action == LevelPlanAction.Create)
                {
                    var elevation = UnitUtils.ConvertToInternalUnits(
                        item.Definition.ProjectElevationMillimeters!.Value, UnitTypeId.Millimeters);
                    if (!XYZ.IsWithinLengthLimits(new XYZ(0, 0, elevation)))
                        throw new InvalidOperationException($"A cota de {item.Definition.Name} está fora dos limites de projeto do Revit.");
                    level = Level.Create(document, elevation);
                    level.Name = item.Definition.Name;
                    // Confira a cota resultante antes de confirmar a transação.
                    if (Math.Abs(level.ProjectElevation - elevation) >
                        UnitUtils.ConvertToInternalUnits(LevelPlanPreview.ToleranceMillimeters, UnitTypeId.Millimeters))
                        throw new InvalidOperationException($"A cota criada para {level.Name} diverge da proposta.");
                    levelsCreated++;
                }
                else
                {
                    level = document.GetElement(new ElementId(item.ExistingId!.Value)) as Level
                        ?? throw new InvalidOperationException("Um nível existente deixou de estar disponível.");
                    reused++;
                }

                if (item.NeedsFloorPlan)
                {
                    ViewPlan.Create(document, floorPlanType!.Id, level.Id);
                    plansCreated++;
                }
            }

            var status = transaction.Commit();
            if (status != TransactionStatus.Committed)
                throw new InvalidOperationException("A transação não foi confirmada. " +
                    (failures.Messages.Count == 0 ? status.ToString() : string.Join(" | ", failures.Messages)));
            return new LevelPlanResult(levelsCreated, plansCreated, reused, failures.Warnings);
        }
        catch (Exception error)
        {
            RevitModelWriting.RollBackOrWarn(transaction, error);
            throw;
        }
    }

    private void ValidateDocument(Document document)
    {
        RevitModelWriting.EnsureWritable(document);
        if (!document.Equals(application.ActiveUIDocument?.Document))
            throw new InvalidOperationException("O documento ativo mudou. Execute o comando novamente.");
    }
}
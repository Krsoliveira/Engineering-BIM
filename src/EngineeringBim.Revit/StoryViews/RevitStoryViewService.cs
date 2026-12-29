using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using EngineeringBim.Application.Features.StoryViews;
using EngineeringBim.Revit.ModelWriting;
using EngineeringBim.Revit.VisualViews;

namespace EngineeringBim.Revit.StoryViews;

public sealed record StoryViewResult(int Created, int Kept, IReadOnlyList<string> Warnings);

/// <summary>ADR-036: creates the missing views in one transaction. Existing views are only read.</summary>
public sealed class RevitStoryViewService(UIApplication application)
{
    public StoryViewPlan Preview(Document document, StoryViewConfiguration configuration)
    {
        ValidateDocument(document);
        return StoryViewPlanner.Create(configuration, RevitStoryViewReader.Read(document));
    }

    public StoryViewResult Apply(Document document, StoryViewConfiguration configuration)
    {
        var plan = Preview(document, configuration);
        if (!plan.CanApply) throw new InvalidOperationException("Resolva todos os conflitos antes de criar as vistas.");
        if (!plan.HasViewsToCreate) return new StoryViewResult(0, plan.Items.Count, []);
        EnsureWithinRevitLimits(plan);

        using var transaction = new Transaction(document, "Criar vistas por pavimento");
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

            int created = CreateViews(document, plan);
            EnsureCreatedViewsMatchTheFile(document, configuration, plan);

            var status = transaction.Commit();
            if (status != TransactionStatus.Committed)
                throw new InvalidOperationException("A transação não foi confirmada. " +
                    (failures.Messages.Count == 0 ? status.ToString() : string.Join(" | ", failures.Messages)));
            return new StoryViewResult(created, plan.Items.Count - created, failures.Warnings);
        }
        catch (Exception error)
        {
            RevitModelWriting.RollBackOrWarn(transaction, error);
            throw;
        }
    }

    // As plantas vêm antes das elevações no plano, porque o símbolo de cada elevação precisa de uma delas.
    private static int CreateViews(Document document, StoryViewPlan plan)
    {
        var schema = ManagedElementStorage.StoryViews.GetOrCreateSchema();
        ElementId? floorPlanId = null;
        int created = 0;
        foreach (var item in plan.Items)
        {
            var view = item.Action == StoryViewAction.Keep
                ? document.GetElement(item.ExistingUniqueId!) ?? throw new InvalidOperationException($"A vista {item.View.Name} deixou de estar disponível.")
                : RevitStoryViewCreator.Create(document, item.View, RevitStoryViewReader.FindType(document, item.View.Kind)!.Id, floorPlanId);
            if (item.View.Kind == StoryViewKind.FloorPlan) floorPlanId ??= view.Id;
            if (item.Action == StoryViewAction.Keep) continue;
            ManagedElementStorage.StoryViews.Mark(view, item.Key, schema);
            created++;
        }
        document.Regenerate();
        return created;
    }

    private static void EnsureWithinRevitLimits(StoryViewPlan plan)
    {
        foreach (var item in plan.Items)
            if (!XYZ.IsWithinLengthLimits(RevitStoryViewCreator.LowCorner(item.View.Box)) || !XYZ.IsWithinLengthLimits(RevitStoryViewCreator.HighCorner(item.View.Box)))
                throw new InvalidOperationException($"A vista {item.View.Name} está fora dos limites de projeto do Revit.");
    }

    // Relê o modelo antes de confirmar. As vistas que já existiam podem diferir do arquivo; as criadas agora, não.
    private static void EnsureCreatedViewsMatchTheFile(Document document, StoryViewConfiguration configuration, StoryViewPlan plan)
    {
        var createdKeys = plan.Items.Where(item => item.Action == StoryViewAction.Create).Select(item => item.Key).ToHashSet();
        var check = StoryViewPlanner.Create(configuration, RevitStoryViewReader.Read(document));
        var created = check with { Items = [.. check.Items.Where(item => createdKeys.Contains(item.Key))] };
        if (created.Items.Count != createdKeys.Count || !created.IsAlreadyInTheModel)
            throw new InvalidOperationException($"O resultado diverge do arquivo de vistas. {StoryViewSummary.DescribeDivergence(created)}");
    }

    private void ValidateDocument(Document document)
    {
        RevitModelWriting.EnsureWritable(document);
        if (!document.Equals(application.ActiveUIDocument?.Document))
            throw new InvalidOperationException("O documento ativo mudou. Execute o comando novamente.");
    }
}

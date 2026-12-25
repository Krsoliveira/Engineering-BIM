using Autodesk.Revit.DB;
using View = Autodesk.Revit.DB.View;
using EngineeringBim.Application.Features.VisualViews;
using EngineeringBim.Revit.ModelWriting;

namespace EngineeringBim.Revit.VisualViews;

public sealed record VisualViewResult(
    int Created, int Updated, int Unchanged, IReadOnlyList<string> Warnings);

public sealed class RevitVisualViewService
{
    // Os níveis se estendem além da casa e definem o enquadramento da imagem exportada.
    private static readonly ElementId LevelsId = new(BuiltInCategory.OST_Levels);

    public IReadOnlyList<VisualViewPlanItem> Preview(Document document, VisualViewConfiguration configuration)
    {
        ValidateDocument(document);
        var schema = ManagedViewStorage.FindSchema();
        var views = new FilteredElementCollector(document).OfClass(typeof(View)).Cast<View>()
            .Where(view => view.IsValidObject)
            .Select(view =>
            {
                var key = ManagedViewStorage.ReadKey(view, schema);
                return new ExistingVisualView(view.UniqueId, view.Name, key,
                    key is null ? null : GetBlockReason(view));
            }).ToArray();
        return VisualViewPlanner.Plan(configuration, views);
    }

    public VisualViewResult Apply(Document document, VisualViewConfiguration configuration)
    {
        // Reavalia o documento e os conflitos depois da confirmação do usuário.
        var plan = Preview(document, configuration);
        var roofId = new ElementId(BuiltInCategory.OST_Roofs);
        var work = plan.Select(item =>
        {
            var view = item.ExistingUniqueId is null ? null
                : document.GetElement(item.ExistingUniqueId) as View3D
                    ?? throw new InvalidOperationException($"A vista {item.Definition.Id} deixou de estar disponível.");
            return (Item: item, View: view, NeedsChange: view is null || NeedsChange(view, item.Definition, roofId));
        }).ToArray();

        if (work.All(item => !item.NeedsChange)) return new VisualViewResult(0, 0, work.Length, []);

        var type = new FilteredElementCollector(document).OfClass(typeof(ViewFamilyType))
            .Cast<ViewFamilyType>().Where(t => t.ViewFamily == ViewFamily.ThreeDimensional)
            .OrderBy(t => t.Id.Value).FirstOrDefault()
            ?? throw new InvalidOperationException("O projeto não possui um tipo de vista 3D.");

        using var transaction = new Transaction(document, "Criar e atualizar V01 e V02");
        if (transaction.Start() != TransactionStatus.Started)
            throw new InvalidOperationException("Não foi possível iniciar a transação das vistas.");

        var failures = new RollBackOnViewErrors();
        try
        {
            var options = transaction.GetFailureHandlingOptions();
            options.SetFailuresPreprocessor(failures);
            options.SetClearAfterRollback(true);
            options.SetForcedModalHandling(true);
            transaction.SetFailureHandlingOptions(options);

            var schema = ManagedViewStorage.GetOrCreateSchema();
            int created = 0, updated = 0, unchanged = 0;
            foreach (var entry in work)
            {
                if (!entry.NeedsChange) { unchanged++; continue; }
                var view = entry.View;
                if (view is null)
                {
                    view = View3D.CreateIsometric(document, type.Id);
                    // A nova vista é gerenciada. O template existente permanece intacto.
                    if (view.ViewTemplateId != ElementId.InvalidElementId)
                        view.ViewTemplateId = ElementId.InvalidElementId;
                    if (view.IsSectionBoxActive) view.IsSectionBoxActive = false;
                    created++;
                }
                else
                {
                    updated++;
                }

                Configure(view, entry.Item.Definition, roofId, entry.View is null);
                if (entry.View is null) ManagedViewStorage.Mark(view, entry.Item.Definition, schema);
            }

            var status = transaction.Commit();
            if (status != TransactionStatus.Committed)
                throw new InvalidOperationException("A transação das vistas não foi confirmada. "
                    + (failures.Messages.Count == 0 ? status.ToString() : string.Join(" | ", failures.Messages)));
            return new VisualViewResult(created, updated, unchanged, failures.Warnings);
        }
        catch (Exception error)
        {
            RevitModelWriting.RollBackOrWarn(transaction, error);
            throw;
        }
    }

    private static void ValidateDocument(Document document)
    {
        RevitModelWriting.EnsureWritable(document);
        if (new FilteredElementCollector(document).OfClass(typeof(RevitLinkInstance)).Any())
            throw new InvalidOperationException("O projeto contém vínculos RVT. A visibilidade de coberturas vinculadas exige validação específica.");
    }

    private static string? GetBlockReason(View view)
    {
        if (view is not View3D view3D || view3D.IsPerspective)
            return "O elemento não é uma vista 3D ortográfica.";
        if (view3D.IsLocked) return "A orientação está bloqueada.";
        if (view3D.ViewTemplateId != ElementId.InvalidElementId) return "A vista possui template atribuído.";
        if (view3D.IsSectionBoxActive) return "A caixa de corte está ativa.";
        if (!view3D.CanSaveOrientation()) return "A orientação não pode ser salva.";
        return null;
    }

    private static (XYZ Up, XYZ Forward) Directions(string id) => id switch
    {
        "V01" => (new XYZ(-1, 1, 2).Normalize(), new XYZ(-1, 1, -1).Normalize()),
        "V02" => (XYZ.BasisY, -XYZ.BasisZ),
        _ => throw new InvalidOperationException($"Vista desconhecida {id}.")
    };

    private static bool Matches(ViewOrientation3D orientation, string id)
    {
        var (up, forward) = Directions(id);
        return orientation.UpDirection.Normalize().DotProduct(up) > 1 - 1e-8
            && orientation.ForwardDirection.Normalize().DotProduct(forward) > 1 - 1e-8;
    }

    private static bool NeedsChange(View3D view, VisualViewDefinition definition, ElementId roofId)
    {
        if (!view.CanCategoryBeHidden(roofId))
            throw new InvalidOperationException($"Não é possível controlar a cobertura em {definition.Id}.");
        if (!view.CanCategoryBeHidden(LevelsId))
            throw new InvalidOperationException($"Não é possível controlar os níveis em {definition.Id}.");
        using var saved = view.GetSavedOrientation();
        using var current = view.GetOrientation();
        return view.Name != definition.Name || view.DisplayStyle != DisplayStyle.ShadingWithEdges
            || view.GetCategoryHidden(roofId) != (definition.Id == "V02") || !view.GetCategoryHidden(LevelsId)
            || !Matches(saved, definition.Id) || !Matches(current, definition.Id);
    }

    private static void Configure(View3D view, VisualViewDefinition definition, ElementId roofId, bool isNew)
    {
        if (view.IsLocked || !view.CanSaveOrientation() || !view.CanCategoryBeHidden(roofId)
            || !view.CanCategoryBeHidden(LevelsId))
            throw new InvalidOperationException($"Não foi possível configurar {definition.Id}.");

        if (view.Name != definition.Name) view.Name = definition.Name;
        if (view.DisplayStyle != DisplayStyle.ShadingWithEdges) view.DisplayStyle = DisplayStyle.ShadingWithEdges;
        var hideRoofs = definition.Id == "V02";
        if (view.GetCategoryHidden(roofId) != hideRoofs) view.SetCategoryHidden(roofId, hideRoofs);
        if (!view.GetCategoryHidden(LevelsId)) view.SetCategoryHidden(LevelsId, true);

        using var current = view.GetOrientation();
        var needsOrientation = isNew;
        if (!isNew)
        {
            using var saved = view.GetSavedOrientation();
            needsOrientation = !Matches(current, definition.Id) || !Matches(saved, definition.Id);
        }
        if (needsOrientation)
        {
            var (up, forward) = Directions(definition.Id);
            using var orientation = new ViewOrientation3D(current.EyePosition, up, forward);
            view.SetOrientation(orientation);
            view.SaveOrientation();
        }
    }
}

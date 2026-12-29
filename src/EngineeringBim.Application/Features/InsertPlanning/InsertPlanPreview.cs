using EngineeringBim.Application.Features.WallPlanning;

namespace EngineeringBim.Application.Features.InsertPlanning;

/// <summary>ADR-035: compares the doors and windows with the model. Existing ones are never changed, only reused or reported.</summary>
public static class InsertPlanPreview
{
    /// <param name="walls">Walls already compared with the model. Empty when the base level does not exist: then nothing is compared.</param>
    public static InsertPlanPreviewResult Create(WallPlanConfiguration configuration, WallLayout layout, IReadOnlyList<WallPlanItem> walls,
        IReadOnlyList<ExistingWall> existingWalls, InsertPlanInventory inventory)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(walls);
        ArgumentNullException.ThrowIfNull(existingWalls);
        ArgumentNullException.ThrowIfNull(inventory);
        var inserts = configuration.Inserts ?? [];
        var warnings = FindInsertsOutOfTheFile(configuration, inserts, inventory.Inserts);
        var problems = InsertPlanValidator.FindProblems(inserts, (configuration.Openings ?? []).Select(opening => opening.Mark));
        if (problems.Count > 0 || walls.Count == 0) return new([], problems, warnings);

        var places = layout.Walls.SelectMany(wall => wall.Openings.Select(opening => (Wall: wall, Opening: opening)))
            .ToDictionary(place => place.Opening.Mark, StringComparer.OrdinalIgnoreCase);
        var items = inserts.Select(insert =>
        {
            var (wall, opening) = places[insert.Opening!];
            var wallItem = walls.Single(item => item.Wall == wall);
            return Evaluate(new(wall, opening, insert.Family!, insert.Type!), configuration, wallItem, existingWalls.FirstOrDefault(item => item.Id == wallItem.ExistingId), inventory);
        }).ToArray();
        // The meaning of each side depends on how the family was drawn, so the file does not promise it.
        int created = items.Count(item => item.Action == WallPlanAction.Create);
        return new(items, [], created == 0 ? warnings : [.. warnings,
            $"Sentido de abertura: o arquivo não informa. Depois de criar, confira na planta as portas e janelas novas ({created}) e inverta as que precisarem."]);
    }

    private static InsertPreviewItem Evaluate(PlannedInsert insert, WallPlanConfiguration configuration, WallPlanItem wall, ExistingWall? existingWall, InsertPlanInventory inventory)
    {
        var key = WallPlanPreview.KeyOf(configuration, insert.Opening.Mark);
        var type = inventory.Types.FirstOrDefault(item => SameName(item.Family, insert.Family) && SameName(item.Type, insert.Type));
        InsertPreviewItem Item(WallPlanAction action, long? id, string explanation) => new(insert, key, type?.IsDoor, action, id, explanation);

        if (FindTypeProblem(insert, type, inventory.Types) is { } problem) return Item(WallPlanAction.Conflict, null, problem);
        var managed = inventory.Inserts.Where(item => SameName(item.Key, key)).ToArray();
        if (managed.Length > 1) return Item(WallPlanAction.Conflict, null, "Há mais de uma porta ou janela com esta marca no modelo.");
        if (managed.Length == 1 && FindDifference(insert, configuration.Phase!, wall, managed[0]) is { } difference)
            return Item(WallPlanAction.Conflict, managed[0].Id, $"A porta ou janela do modelo não confere com o arquivo: {difference}.");

        // Only a wall reused by its key may hold something. In the place of a new wall there is no other wall.
        if (existingWall is not null && wall.Action == WallPlanAction.Reuse)
        {
            var occupied = inventory.Inserts.FirstOrDefault(item => !managed.Contains(item) && !item.IsDemolished && item.WallId == existingWall.Id
                && item.Place is { } place && SharesPlace(insert.Opening, place));
            if (occupied is not null) return Item(WallPlanAction.Conflict, occupied.Id, "Já existe outra porta ou janela no mesmo lugar.");
            if (existingWall.Openings.Any(opening => WallPlanPreview.IsSamePlace(insert.Opening, opening)))
                return Item(WallPlanAction.Conflict, existingWall.Id, "O vão já existe, vazio. Apague só esse vão no Revit, mantendo a parede, e execute de novo.");
        }
        return managed.Length == 1
            ? Item(WallPlanAction.Reuse, managed[0].Id, "Porta ou janela existente compatível.")
            : Item(WallPlanAction.Create, null, "Nova porta ou janela proposta.");
    }

    private static string? FindTypeProblem(PlannedInsert insert, ExistingInsertType? type, IReadOnlyList<ExistingInsertType> types)
    {
        if (type is null)
            return types.Any(item => SameName(item.Family, insert.Family))
                ? $"A família {insert.Family} não tem o tipo {insert.Type}."
                : $"A família {insert.Family} não está carregada no projeto como porta ou janela.";
        if (!type.IsWallHosted) return $"A família {insert.Family} não é inserida em parede.";
        if (type.WidthMillimeters is not double width || type.HeightMillimeters is not double height)
            return $"O tipo {insert.Type} não informa largura e altura, então não há como conferir com o vão.";
        return WallPlanPreview.IsClose(width, insert.Opening.WidthMillimeters) && WallPlanPreview.IsClose(height, insert.Opening.HeightMillimeters) ? null
            : $"O tipo {insert.Type} tem {Size(width, height)} e o vão tem {Size(insert.Opening.WidthMillimeters, insert.Opening.HeightMillimeters)}.";
    }

    // The side it opens to is not compared: the user is asked to review it, and reviewing must not become a conflict.
    private static string? FindDifference(PlannedInsert insert, string phase, WallPlanItem wall, ExistingInsert existing)
    {
        if (wall.ExistingId != existing.WallId) return "parede";
        if (!SameName(insert.Family, existing.Family) || !SameName(insert.Type, existing.Type)) return "família ou tipo";
        if (existing.Place is not { } place || !WallPlanPreview.IsSamePlace(insert.Opening, place)) return "posição, medidas ou peitoril";
        if (phase != existing.PhaseCreated) return "fase";
        return existing.IsDemolished ? "demolição" : null;
    }

    private static bool SharesPlace(LayoutOpening planned, LayoutOpening existing) =>
        WallPlanPreview.Common(planned.StartMillimeters, planned.EndMillimeters, existing.StartMillimeters, existing.EndMillimeters) > WallPlanPreview.ToleranceMillimeters
        && WallPlanPreview.Common(planned.SillMillimeters, planned.TopMillimeters, existing.SillMillimeters, existing.TopMillimeters) > WallPlanPreview.ToleranceMillimeters;

    private static string[] FindInsertsOutOfTheFile(WallPlanConfiguration configuration, InsertPlanItem[] inserts, IReadOnlyList<ExistingInsert> existing)
    {
        var prefix = WallPlanPreview.KeyPrefix(configuration);
        return [.. existing.Where(item => item.Key?.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) == true
                && !inserts.Any(insert => SameName(prefix + insert.Opening, item.Key)))
            .Select(item => $"Porta ou janela {item.Key![prefix.Length..]}: está no modelo, mas não está mais no arquivo. Ela não será alterada.")];
    }

    private static string Size(double width, double height) => $"{WallPlanSummary.Number(width)} x {WallPlanSummary.Number(height)} mm";
    private static bool SameName(string? left, string? right) => string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
}

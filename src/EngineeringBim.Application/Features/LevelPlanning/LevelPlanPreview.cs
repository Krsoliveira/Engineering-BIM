using EngineeringBim.Application.Features.LevelInventory;

namespace EngineeringBim.Application.Features.LevelPlanning;

public enum LevelPlanAction
{
    Reuse,
    Create,
    Conflict
}

public sealed record LevelPlanItem(
    PlannedLevel Definition,
    LevelPlanAction Action,
    long? ExistingId,
    bool NeedsFloorPlan,
    string Explanation);

public static class LevelPlanPreview
{
    // Comparação em milímetros relativos à origem do projeto.
    public const double ToleranceMillimeters = 1;

    public static IReadOnlyList<LevelPlanItem> Create(LevelPlanConfiguration configuration, EngineeringBim.Application.Features.LevelInventory.LevelInventory inventory)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(inventory);
        if (configuration.SchemaVersion != 1 || configuration.Levels is null
            || configuration.Levels.Length == 0 || configuration.Levels.Any(level => level is null))
            throw new InvalidOperationException("Configuração de níveis inválida.");

        var definitions = configuration.Levels;
        return definitions.Select(definition => Evaluate(definition, definitions, inventory.Levels)).ToArray();
    }

    private static LevelPlanItem Evaluate(PlannedLevel definition, PlannedLevel[] definitions,
        IReadOnlyList<LevelInfo> existing)
    {
        LevelPlanItem Conflict(string reason) => new(definition, LevelPlanAction.Conflict, null, false, reason);

        if (string.IsNullOrWhiteSpace(definition.Name) || definition.Name != definition.Name.Trim()
            || definition.Name.Any(char.IsControl) || definition.Name.IndexOfAny(@"\:{}[]|;<>?".ToCharArray()) >= 0)
            return Conflict("Nome inválido.");
        if (definition.ProjectElevationMillimeters is not double elevation || !double.IsFinite(elevation))
            return Conflict("Informe uma cota finita em milímetros relativos ao projeto.");

        var sameNames = definitions.Count(item =>
            string.Equals(item.Name?.Trim(), definition.Name, StringComparison.OrdinalIgnoreCase));
        var sameElevations = definitions.Count(item => item.ProjectElevationMillimeters is double value
            && double.IsFinite(value) && Math.Abs(value - elevation) <= ToleranceMillimeters);
        if (sameNames > 1 || sameElevations > 1)
            return Conflict("Nome ou cota repetidos na proposta.");

        var matchesByName = existing.Where(level =>
            string.Equals(level.Name, definition.Name, StringComparison.OrdinalIgnoreCase)).ToArray();
        var matchesByElevation = existing.Where(level =>
            Math.Abs(level.ProjectElevationMillimeters - elevation) <= ToleranceMillimeters).ToArray();
        if (matchesByName.Length > 1 || matchesByElevation.Length > 1)
            return Conflict("Há múltiplos níveis existentes com esse nome ou cota.");

        if (matchesByName.Length == 1 && matchesByElevation.Length == 1
            && matchesByName[0].Id == matchesByElevation[0].Id)
        {
            var level = matchesByName[0];
            var needsPlan = definition.CreateFloorPlan && !level.Plans.Any(plan => plan.ViewType == "FloorPlan");
            return new LevelPlanItem(definition, LevelPlanAction.Reuse, level.Id, needsPlan,
                needsPlan ? "Nível existente. Planta de piso solicitada e ausente." : "Nível existente compatível.");
        }

        if (matchesByName.Length > 0)
            return Conflict("O nome existe em outra cota.");
        if (matchesByElevation.Length > 0)
            return Conflict("A cota está ocupada por um nível com outro nome.");

        return new LevelPlanItem(definition, LevelPlanAction.Create, null, definition.CreateFloorPlan,
            "Novo nível proposto.");
    }
}
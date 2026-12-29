using EngineeringBim.Application.Features.VisualViews;

namespace EngineeringBim.Application.Features.StoryViews;

/// <summary>Keep: the view exists and is left as it is. Differences lists what no longer matches the file.</summary>
public enum StoryViewAction { Create, Keep }

public sealed record StoryViewPlanItem(PlannedStoryView View, string Key, StoryViewAction Action,
    string? ExistingUniqueId, IReadOnlyList<string> Differences);

public sealed record StoryViewPlan(IReadOnlyList<StoryViewPlanItem> Items, IReadOnlyList<string> Conflicts, IReadOnlyList<string> Warnings)
{
    public bool CanApply => Conflicts.Count == 0;
    public bool HasViewsToCreate => Items.Any(item => item.Action == StoryViewAction.Create);

    /// <summary>True when every view of the file exists exactly as requested.</summary>
    public bool IsAlreadyInTheModel => CanApply && Items.All(item => item.Action == StoryViewAction.Keep && item.Differences.Count == 0);
}

/// <summary>ADR-036: compares the requested views with the model. Existing views are never changed.</summary>
public static class StoryViewPlanner
{
    public const double ToleranceMillimeters = 1;
    private const char KeySeparator = '|'; // refused in project codes and in view codes

    public static StoryViewPlan Create(StoryViewConfiguration configuration, StoryViewInventory inventory)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(inventory);
        var (views, problems, warnings) = StoryViewResolver.Resolve(configuration);
        if (problems.Count > 0) return new([], problems, []);

        var conflicts = FindLevelConflicts(configuration.Stories!, inventory.Levels).ToList();
        var usedNames = inventory.Views.Select(view => view.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var requestedNames = views.Select(view => view.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var items = new List<StoryViewPlanItem>();
        foreach (var view in views)
        {
            string key = KeyOf(configuration, view);
            var managed = inventory.Views.Where(item => string.Equals(item.Key, key, StringComparison.OrdinalIgnoreCase)).ToArray();
            if (managed.Length > 1) conflicts.Add($"Há mais de uma vista no modelo com a marca de {view.Name}.");
            else if (managed.Length == 1)
                items.Add(new(view with { Name = managed[0].Name }, key, StoryViewAction.Keep, managed[0].UniqueId, StoryViewComparison.FindDifferences(view, managed[0].State!)));
            else items.Add(new(view with { Name = ChooseName(view.Name, usedNames, requestedNames) }, key, StoryViewAction.Create, null, []));
        }
        foreach (var kind in items.Where(item => item.Action == StoryViewAction.Create).Select(item => item.View.Kind).Distinct())
            if (!inventory.ViewTypes.ContainsKey(kind)) conflicts.Add($"O projeto não possui um tipo de vista para {StoryViewSummary.Describe(kind)}.");

        return new(items, conflicts, [.. warnings, .. FindCutWalls(views, inventory.Walls), .. FindViewsOutOfTheFile(configuration, views, inventory.Views)]);
    }

    public static string KeyOf(StoryViewConfiguration configuration, PlannedStoryView view) => $"{KeyPrefix(configuration)}{view.Kind}{KeySeparator}{view.Code}";

    private static string KeyPrefix(StoryViewConfiguration configuration) => $"{configuration.ProjectCode}{KeySeparator}";

    private static IEnumerable<string> FindLevelConflicts(StoryViewStory[] stories, IReadOnlyList<StoryViewLevel> levels)
    {
        foreach (var story in stories)
        {
            var level = levels.FirstOrDefault(item => item.Name == story.Level);
            if (level is null) yield return $"O nível {story.Level} não existe no projeto. Use Criar níveis e plantas antes.";
            else if (Math.Abs(level.ProjectElevationMillimeters - story.ProjectElevationMillimeters!.Value) > ToleranceMillimeters)
                yield return $"O nível {story.Level} está na cota {StoryViewSummary.Number(level.ProjectElevationMillimeters)} mm no projeto e {StoryViewSummary.Number(story.ProjectElevationMillimeters.Value)} mm no arquivo.";
        }
    }

    private static string ChooseName(string preferred, HashSet<string> usedNames, HashSet<string> requestedNames)
    {
        string name = preferred;
        for (int number = 1; usedNames.Contains(name) || number > 1 && requestedNames.Contains(name); number++)
            name = VisualViewPlanner.AlternativeName(preferred, number);
        usedNames.Add(name);
        return name;
    }

    private static IEnumerable<string> FindCutWalls(IReadOnlyList<PlannedStoryView> views, ModelBox? walls)
    {
        if (walls is null) yield break;
        var crop = views[0].Box; // the horizontal limits are the same in every plan and 3D view, and one of them always comes first
        if (walls.MinX < crop.MinX - ToleranceMillimeters || walls.MinY < crop.MinY - ToleranceMillimeters
            || walls.MaxX > crop.MaxX + ToleranceMillimeters || walls.MaxY > crop.MaxY + ToleranceMillimeters)
            yield return $"Há paredes fora da área com a margem. As paredes do modelo vão de X {StoryViewSummary.Number(walls.MinX)} a {StoryViewSummary.Number(walls.MaxX)} mm e de Y {StoryViewSummary.Number(walls.MinY)} a {StoryViewSummary.Number(walls.MaxY)} mm.";
        var vertical = views.FirstOrDefault(view => view.Look is not null)?.Box;
        if (vertical is not null && (walls.MinZ < vertical.MinZ - ToleranceMillimeters || walls.MaxZ > vertical.MaxZ + ToleranceMillimeters))
            yield return $"Há paredes fora das cotas de cortes e elevações. As paredes do modelo vão da cota {StoryViewSummary.Number(walls.MinZ)} a {StoryViewSummary.Number(walls.MaxZ)} mm.";
    }

    private static IEnumerable<string> FindViewsOutOfTheFile(StoryViewConfiguration configuration, IReadOnlyList<PlannedStoryView> views, IReadOnlyList<ExistingStoryView> existing)
    {
        var requested = views.Select(view => KeyOf(configuration, view)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return existing.Where(view => view.Key?.StartsWith(KeyPrefix(configuration), StringComparison.OrdinalIgnoreCase) == true && !requested.Contains(view.Key))
            .Select(view => $"A vista {view.Name} está no modelo, mas não está mais no arquivo. Ela não será alterada.");
    }
}

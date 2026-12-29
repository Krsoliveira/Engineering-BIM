using EngineeringBim.Application.Features.StoryViews;

namespace EngineeringBim.Application.Tests;

/// <summary>Fictitious house of 10 x 8 m, 1 m of margin, with one or two storeys.</summary>
internal static class StoryViewSamples
{
    internal static readonly StoryViewStory Ground = new("TER", "Térreo", 0, "Planta - Térreo", 1200, "3D - Térreo", 200, 2600);
    internal static readonly StoryViewStory Upper = new("SUP", "Superior", 3000, "Planta - Superior", 1200, "3D - Superior", 200, 2600);

    internal static StoryViewConfiguration TwoStoreys() => new(1, "CASA-1", "R00", 50, new(500, 200, 10000, 8000, 1000), [Ground, Upper],
        new(-500, 7000), [new("AA", "Corte AA", "+Y", 3000), new("BB", "Corte BB", "-X", 4000)],
        [new("FRENTE", "Elevação - Frente", "+Y"), new("DIREITA", "Elevação - Direita", "-X")]);

    internal static StoryViewConfiguration OneStorey() => TwoStoreys() with { Stories = [Ground] };

    internal static StoryViewInventory EmptyModel() => new([new("Térreo", 0), new("Superior", 3000)], [],
        Enum.GetValues<StoryViewKind>().ToDictionary(kind => kind, kind => $"Tipo {kind}"));

    /// <summary>The model after the command: one managed view for each view of the file.</summary>
    internal static StoryViewInventory ModelWith(StoryViewConfiguration configuration, params ExistingStoryView[] others)
    {
        var plan = StoryViewPlanner.Create(configuration, EmptyModel() with { Views = others });
        return EmptyModel() with { Views = [.. others, .. plan.Items.Select((item, index) => new ExistingStoryView($"id{index}", item.View.Name, item.Key, StateOf(item.View)))] };
    }

    internal static StoryViewState StateOf(PlannedStoryView view) => view.Kind == StoryViewKind.FloorPlan
        ? new(view.Kind, view.Scale, true, view.Box, view.Level, view.CutHeightMillimeters, view.TopHeightMillimeters)
        : new(view.Kind, view.Scale, true, view.Box, Look: view.Look);
}

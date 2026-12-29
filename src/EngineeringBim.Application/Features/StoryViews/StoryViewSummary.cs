using System.Globalization;

namespace EngineeringBim.Application.Features.StoryViews;

/// <summary>Text of the preview and of the confirmation.</summary>
public static class StoryViewSummary
{
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("pt-BR");

    public static string Format(StoryViewConfiguration configuration, StoryViewPlan plan)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(plan);
        var lines = new List<string> { $"Projeto {configuration.ProjectCode} · Revisão {configuration.Revision}" };
        if (!plan.CanApply)
        {
            lines.Add("Nada será criado enquanto houver conflitos:");
            lines.AddRange(plan.Conflicts.Select(conflict => $"• {conflict}"));
            return string.Join("\n", lines);
        }
        lines.AddRange(plan.Items.Select(item => $"{item.View.Name} — {Describe(item)}"));
        if (plan.Warnings.Count > 0) lines.Add("\nAvisos:");
        lines.AddRange(plan.Warnings.Select(warning => $"• {warning}"));
        return string.Join("\n", lines);
    }

    public static string DescribeDivergence(StoryViewPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return string.Join(" ", [.. plan.Conflicts, .. plan.Items.Where(item => item.Action == StoryViewAction.Create || item.Differences.Count > 0)
            .Select(item => $"{item.View.Name}: {(item.Action == StoryViewAction.Create ? "não encontrada" : string.Join("; ", item.Differences))}.")]);
    }

    private static string Describe(StoryViewPlanItem item)
    {
        if (item.Action == StoryViewAction.Create) return $"criar {Describe(item.View.Kind)}";
        return item.Differences.Count == 0 ? "já existe" : $"já existe e será mantida. Difere do arquivo: {string.Join("; ", item.Differences)}";
    }

    internal static string Describe(StoryViewKind kind) => kind switch
    {
        StoryViewKind.FloorPlan => "planta",
        StoryViewKind.View3D => "vista 3D",
        StoryViewKind.Section => "corte",
        _ => "elevação"
    };

    internal static string Number(double value) => value.ToString("#,##0.#", Culture);
}

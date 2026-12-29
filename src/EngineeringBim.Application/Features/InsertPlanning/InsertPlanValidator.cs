using EngineeringBim.Application.Features.WallPlanning;

namespace EngineeringBim.Application.Features.InsertPlanning;

/// <summary>Collects every problem of the doors and windows, so the user can fix the file at once.</summary>
internal static class InsertPlanValidator
{
    internal static IReadOnlyList<string> FindProblems(IReadOnlyList<InsertPlanItem> inserts, IEnumerable<string?> openings)
    {
        var problems = new List<string>();
        WallLayoutResolver.CheckUnique(inserts.Select(insert => insert.Opening), "Esquadria do vão", problems);
        var known = openings.OfType<string>().ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var insert in inserts.Where(insert => !WallLayoutResolver.IsInvalidName(insert.Opening)))
        {
            if (!known.Contains(insert.Opening!)) problems.Add($"Esquadria do vão {insert.Opening}: o vão não existe no arquivo.");
            if (WallLayoutResolver.IsInvalidName(insert.Family)) problems.Add($"Esquadria do vão {insert.Opening}: informe a família.");
            if (WallLayoutResolver.IsInvalidName(insert.Type)) problems.Add($"Esquadria do vão {insert.Opening}: informe o tipo.");
        }
        return problems;
    }
}

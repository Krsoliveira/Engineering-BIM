namespace EngineeringBim.Application.Features.ModelWriting;

// Texto dos avisos do Revit no resultado dos comandos de escrita. Regra 8 do ADR-027.
public static class ModelWarningSummary
{
    public const int MaximumListed = 10;

    public static string Format(IReadOnlyCollection<string> warnings)
    {
        ArgumentNullException.ThrowIfNull(warnings);
        var distinct = warnings.Where(warning => !string.IsNullOrWhiteSpace(warning))
            .Select(warning => warning.Trim()).Distinct(StringComparer.Ordinal).ToArray();
        if (distinct.Length == 0) return "";

        var lines = new List<string> { $"Avisos do Revit ({distinct.Length}):" };
        lines.AddRange(distinct.Take(MaximumListed).Select(warning => $"• {warning}"));
        if (distinct.Length > MaximumListed) lines.Add($"Mais {distinct.Length - MaximumListed} não listados.");
        return string.Join("\n", lines);
    }
}

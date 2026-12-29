namespace EngineeringBim.Application.Features.ProjectProfiles;

/// <summary>Text shown by the profile command.</summary>
public static class ProfileSummary
{
    public static string FormatHeadline(ProfileValidation validation, IReadOnlyList<ProfileComparisonItem>? comparison)
    {
        ArgumentNullException.ThrowIfNull(validation);
        var profile = $"{validation.Errors.Count} erro(s) · {validation.Warnings.Count} aviso(s)";
        if (comparison is null) return $"{profile}\nModelo não comparado. Corrija os erros do perfil.";
        int Count(ProfileComparisonStatus status) => comparison.Count(item => item.Status == status);
        return $"{profile}\nModelo: {Count(ProfileComparisonStatus.Match)} confere(m) · {Count(ProfileComparisonStatus.Divergent)} divergência(s) · "
            + $"{Count(ProfileComparisonStatus.MissingInModel)} ausente(s) no modelo · {Count(ProfileComparisonStatus.NotInformed)} sem cota no perfil · "
            + $"{Count(ProfileComparisonStatus.NotCompared)} não comparado(s)";
    }

    public static string FormatDetails(ProjectProfile profile, ProfileValidation validation, IReadOnlyList<ProfileComparisonItem>? comparison)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(validation);
        var lines = new List<string>
        {
            $"Identificação: {profile.ProjectCode ?? "Não informada"}",
            $"Revisão: {profile.Revision ?? "Não informada"}",
            $"Intervenção: {profile.Intervention ?? "Não informada"}",
            $"Referência: {profile.VerticalReference?.Description ?? "Não informada"}"
        };
        foreach (var story in (profile.Stories ?? []).OfType<ProfileStory>()) AddStory(lines, story);
        lines.AddRange(validation.Errors.Select(error => $"Erro: {error}"));
        lines.AddRange(validation.Warnings.Select(warning => $"Atenção: {warning}"));
        if (comparison is not null)
        {
            lines.Add("\nComparação com o modelo:");
            lines.AddRange(comparison.Select(item => $"{Describe(item.Status)} · {item.Story}, {item.Subject}{Expected(item)}: {item.Explanation}"));
        }
        return string.Join("\n", lines);
    }

    private static void AddStory(List<string> lines, ProfileStory story)
    {
        lines.Add($"{story.Name}: {Millimeters(story.ProjectElevation)} ({story.Status})");
        if (story.Heights is null) lines.Add("  Alturas: não informadas");
        foreach (var height in (story.Heights ?? []).OfType<ProfileHeight>())
            lines.Add(height.Status == ProfileHeights.NotApplicable
                ? $"  {ProfileHeights.Describe(height.Element)}: não se aplica"
                : $"  {ProfileHeights.Describe(height.Element)}: {Millimeters(height.ValueMillimeters)} {DescribeMeasure(height.Measure)}"
                    + $" → cota {Millimeters(ProfileHeights.ResolveElevation(story, height))} ({height.Status})"
                    + $" · Ponto: {height.Point ?? "não informado"} · Origem: {height.Source ?? "não informada"} · Revisão: {height.Revision ?? "não informada"}");
    }

    private static string DescribeMeasure(string? measure) => measure switch
    {
        ProfileHeights.AboveLevel => "acima do nível",
        ProfileHeights.AboveFinishedFloor => "acima do piso acabado",
        ProfileHeights.ProjectElevation => "como cota do projeto",
        _ => "sem referência válida"
    };

    private static string Describe(ProfileComparisonStatus status) => status switch
    {
        ProfileComparisonStatus.Match => "Confere",
        ProfileComparisonStatus.Divergent => "Diverge",
        ProfileComparisonStatus.MissingInModel => "Ausente no modelo",
        ProfileComparisonStatus.NotInformed => "Sem cota no perfil",
        _ => "Não comparado"
    };

    private static string Expected(ProfileComparisonItem item) =>
        item.ExpectedElevationMillimeters is double value ? $" ({ProfileModelComparison.Number(value)} mm)" : "";

    private static string Millimeters(double? value) => value is double number ? $"{ProfileModelComparison.Number(number)} mm" : "não informada";
}

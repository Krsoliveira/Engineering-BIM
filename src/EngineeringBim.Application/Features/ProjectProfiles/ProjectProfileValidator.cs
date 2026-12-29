namespace EngineeringBim.Application.Features.ProjectProfiles;

public sealed record ProfileValidation(IReadOnlyList<string> Errors, IReadOnlyList<string> Warnings);

public static class ProjectProfileValidator
{
    public static ProfileValidation Validate(ProjectProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        var errors = new List<string>();
        var warnings = new List<string>();
        if (profile.SchemaVersion != 1) errors.Add("A versão do perfil deve ser 1.");
        if (profile.Status is not ("DRAFT" or "CONFIRMED")) errors.Add("Estado do perfil inválido.");
        if (profile.Intervention is not ("NEW_CONSTRUCTION" or "EXTENSION")) errors.Add("Tipo de intervenção inválido.");
        if (profile.Unit != "mm") errors.Add("A unidade deve ser mm.");
        if (string.IsNullOrWhiteSpace(profile.ProjectCode)) warnings.Add("Identificação do projeto não informada.");
        if (string.IsNullOrWhiteSpace(profile.Revision)) warnings.Add("Revisão não informada.");
        if (profile.VerticalReference is null || string.IsNullOrWhiteSpace(profile.VerticalReference.Description)
            || profile.VerticalReference.ProjectElevation is not double reference || !double.IsFinite(reference))
            errors.Add("Informe a descrição e a cota finita da referência vertical.");
        else if (profile.VerticalReference.Status is not ("USER_DEFINED" or "PROVISIONAL" or "CONFIRMED"))
            errors.Add("Estado da referência vertical inválido.");
        else if (profile.VerticalReference.Status == "PROVISIONAL")
            warnings.Add("A referência vertical é provisória.");

        if (profile.Stories is null || profile.Stories.Length == 0)
            errors.Add("Informe pelo menos um pavimento.");
        else
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var story in profile.Stories)
            {
                if (story is null) { errors.Add("Pavimento vazio."); continue; }
                if (string.IsNullOrWhiteSpace(story.Name) || story.Name != story.Name.Trim() || !names.Add(story.Name))
                    errors.Add("Nome de pavimento vazio, inválido ou repetido.");
                if (story.ProjectElevation is not double elevation || !double.IsFinite(elevation))
                    errors.Add($"Cota inválida para {story.Name ?? "pavimento"}.");
                if (story.Status is not ("USER_DEFINED" or "PROVISIONAL" or "CONFIRMED"))
                    errors.Add($"Estado inválido para {story.Name ?? "pavimento"}.");
                else if (story.Status == "PROVISIONAL")
                    warnings.Add($"A cota de {story.Name} é provisória.");
            }
            var elevations = profile.Stories.Where(story => story?.ProjectElevation is double value && double.IsFinite(value))
                .Select(story => story.ProjectElevation!.Value).Order().ToArray();
            if (elevations.Zip(elevations.Skip(1), (a, b) => b - a).Any(distance => distance <= 1))
                errors.Add("Há cotas de pavimento repetidas ou separadas por até 1 mm.");
            ProfileHeightValidator.Validate(profile.Stories, errors, warnings);
        }

        if (profile.Status == "CONFIRMED" && (warnings.Count > 0
            || profile.VerticalReference?.Status != "CONFIRMED"
            || profile.Stories?.Any(story => story?.Status != "CONFIRMED"
                || story.Heights?.Any(height => height?.Status is not ("CONFIRMED" or "NOT_APPLICABLE")) == true) != false))
            errors.Add("Um perfil confirmado exige identificação, revisão, referências e alturas confirmadas.");
        return new ProfileValidation(errors, warnings);
    }
}
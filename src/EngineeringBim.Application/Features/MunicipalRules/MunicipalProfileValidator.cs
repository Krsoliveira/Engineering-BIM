using System.Globalization;

namespace EngineeringBim.Application.Features.MunicipalRules;

public sealed record MunicipalValidation(IReadOnlyList<string> Errors, IReadOnlyList<string> Warnings);

public static class MunicipalProfileValidator
{
    public static MunicipalValidation Validate(MunicipalProfile profile, DateOnly asOf)
    {
        ArgumentNullException.ThrowIfNull(profile);
        var errors = new List<string>();
        var warnings = new List<string>();
        if (profile.SchemaVersion != 1) errors.Add("A versão do perfil deve ser 1.");
        if (string.IsNullOrWhiteSpace(profile.Municipality)) warnings.Add("Município não informado.");
        if (profile.State is null || profile.State.Length != 2 || profile.State.Any(c => c is < 'A' or > 'Z'))
            warnings.Add("UF não informada ou inválida.");
        if (string.IsNullOrWhiteSpace(profile.Zone)) warnings.Add("Zona urbanística não informada.");
        if (string.IsNullOrWhiteSpace(profile.Revision)) warnings.Add("Revisão do perfil não informada.");
        if (profile.Rules is null || profile.Rules.Length == 0)
        {
            warnings.Add("Nenhuma regra foi informada.");
            return new MunicipalValidation(errors, warnings);
        }

        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var rule in profile.Rules)
        {
            if (rule is null) { errors.Add("Regra vazia."); continue; }
            if (string.IsNullOrWhiteSpace(rule.Key) || rule.Key != rule.Key.Trim() || !keys.Add(rule.Key))
                errors.Add("Identificador de regra vazio, inválido ou repetido.");
            if (rule.Value is not double value || !double.IsFinite(value) || value < 0)
                warnings.Add($"Valor ausente ou inválido para {rule.Key ?? "regra"}.");
            if (string.IsNullOrWhiteSpace(rule.Unit)) warnings.Add($"Unidade ausente para {rule.Key ?? "regra"}.");
            if (string.IsNullOrWhiteSpace(rule.SourceTitle) || string.IsNullOrWhiteSpace(rule.Provision))
                warnings.Add($"Fonte ou dispositivo ausente para {rule.Key ?? "regra"}.");
            if (!Uri.TryCreate(rule.SourceUrl, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
                warnings.Add($"Endereço HTTPS da fonte ausente ou inválido para {rule.Key ?? "regra"}.");

            var start = ParseDate(rule.EffectiveFrom, "início de vigência", rule.Key, warnings);
            var end = ParseDate(rule.EffectiveUntil, "fim de vigência", rule.Key, warnings, required: false);
            var review = ParseDate(rule.ReviewDate, "revisão", rule.Key, warnings);
            if (start.HasValue && end.HasValue && end < start)
                errors.Add($"O fim da vigência precede o início para {rule.Key}.");
            if (start.HasValue && start > asOf) warnings.Add($"A vigência de {rule.Key} ainda não começou na data consultada.");
            if (end.HasValue && end < asOf) warnings.Add($"A vigência informada para {rule.Key} terminou.");
            if (review.HasValue && review > asOf) warnings.Add($"A data de revisão de {rule.Key} está no futuro.");
        }
        warnings.Add("Confirme a fonte oficial, a vigência e a aplicabilidade de cada regra para o projeto.");
        return new MunicipalValidation(errors, warnings);
    }

    private static DateOnly? ParseDate(string? value, string field, string? key, List<string> warnings, bool required = true)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            if (required) warnings.Add($"Data de {field} ausente para {key ?? "regra"}.");
            return null;
        }
        if (DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
            return result;
        warnings.Add($"Data de {field} inválida para {key ?? "regra"}.");
        return null;
    }
}
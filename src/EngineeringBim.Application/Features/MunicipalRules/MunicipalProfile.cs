using System.Text.Json;
using System.Text.Json.Serialization;

namespace EngineeringBim.Application.Features.MunicipalRules;

public sealed record MunicipalRule(string? Key, double? Value, string? Unit, string? SourceTitle,
    string? SourceUrl, string? Provision, string? EffectiveFrom, string? EffectiveUntil, string? ReviewDate);

public sealed record MunicipalProfile(int SchemaVersion, string? Municipality, string? State,
    string? Zone, string? Revision, MunicipalRule[]? Rules)
{
    public static MunicipalProfile Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        using var document = JsonDocument.Parse(json);
        RejectDuplicates(document.RootElement);
        return document.RootElement.Deserialize<MunicipalProfile>(new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
        }) ?? throw new InvalidOperationException("Perfil municipal vazio.");
    }

    private static void RejectDuplicates(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject())
            {
                if (!keys.Add(property.Name)) throw new InvalidOperationException($"Propriedade duplicada: {property.Name}.");
                RejectDuplicates(property.Value);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
            foreach (var item in element.EnumerateArray()) RejectDuplicates(item);
    }
}
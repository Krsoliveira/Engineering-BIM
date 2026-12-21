using System.Text.Json;
using System.Text.Json.Serialization;

namespace EngineeringBim.Application.Features.VisualViews;

public sealed record VisualViewDefinition(string Id, string Name);

public sealed record VisualViewConfiguration(int SchemaVersion, VisualViewDefinition[] Views)
{
    public static VisualViewConfiguration Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        using var document = JsonDocument.Parse(json);
        RejectDuplicateProperties(document.RootElement);

        var configuration = document.RootElement.Deserialize<VisualViewConfiguration>(new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
        }) ?? throw new InvalidOperationException("A configuração de vistas está vazia.");

        configuration.Validate();
        return configuration;
    }

    public void Validate()
    {
        if (SchemaVersion != 1)
            throw new InvalidOperationException("A versão da configuração de vistas deve ser 1.");
        if (Views is null || Views.Length != 2 || Views.Any(view => view is null))
            throw new InvalidOperationException("A configuração deve conter exatamente V01 e V02.");

        var ids = new HashSet<string>(StringComparer.Ordinal);
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var view in Views)
        {
            if (view.Id is not ("V01" or "V02") || !ids.Add(view.Id))
                throw new InvalidOperationException("Os identificadores devem ser V01 e V02, sem repetição.");
            if (string.IsNullOrWhiteSpace(view.Name) || view.Name != view.Name.Trim()
                || view.Name.Any(char.IsControl) || view.Name.IndexOfAny(@"\:{}[]|;<>?".ToCharArray()) >= 0
                || !names.Add(view.Name))
                throw new InvalidOperationException($"O nome da vista {view.Id} é inválido ou duplicado.");
        }
    }

    private static void RejectDuplicateProperties(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject())
            {
                if (!names.Add(property.Name))
                    throw new InvalidOperationException($"Propriedade duplicada na configuração de vistas: {property.Name}.");
                RejectDuplicateProperties(property.Value);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray()) RejectDuplicateProperties(item);
        }
    }
}

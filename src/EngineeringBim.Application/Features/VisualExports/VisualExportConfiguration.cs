using System.Text.Json;
using System.Text.Json.Serialization;

namespace EngineeringBim.Application.Features.VisualExports;

public sealed record VisualExportConfiguration(int SchemaVersion, int ImageWidthPixels, string[] Formats)
{
    public bool IncludesPng => Formats.Contains("PNG", StringComparer.Ordinal);
    public bool IncludesIfc => Formats.Contains("IFC4RV", StringComparer.Ordinal);

    public static VisualExportConfiguration Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        using var document = JsonDocument.Parse(json);
        RejectDuplicateProperties(document.RootElement);
        var configuration = document.RootElement.Deserialize<VisualExportConfiguration>(new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
        }) ?? throw new InvalidOperationException("A configuração de exportação está vazia.");
        configuration.Validate();
        return configuration;
    }

    public void Validate()
    {
        if (SchemaVersion != 1)
            throw new InvalidOperationException("A versão da configuração de exportação deve ser 1.");
        if (ImageWidthPixels is < 256 or > 8192)
            throw new InvalidOperationException("A largura da imagem deve ficar entre 256 e 8192 pixels.");
        if (Formats is null || Formats.Length is < 1 or > 2
            || Formats.Any(format => format is not ("PNG" or "IFC4RV"))
            || Formats.Distinct(StringComparer.Ordinal).Count() != Formats.Length)
            throw new InvalidOperationException("Selecione PNG e/ou IFC4RV, sem repetições.");
    }

    private static void RejectDuplicateProperties(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject())
            {
                if (!names.Add(property.Name))
                    throw new InvalidOperationException($"Propriedade duplicada na configuração de exportação: {property.Name}.");
                RejectDuplicateProperties(property.Value);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray()) RejectDuplicateProperties(item);
        }
    }
}
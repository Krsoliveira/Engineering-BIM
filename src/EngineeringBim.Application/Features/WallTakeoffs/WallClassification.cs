using System.Text.Json;
using System.Text.Json.Serialization;

namespace EngineeringBim.Application.Features.WallTakeoffs;

public sealed record WallTypeRule(string? Name, string? Category);

/// <summary>Tells, per project, which wall types are masonry. Names are the full IFC type names.</summary>
public sealed record WallClassification(int SchemaVersion, string? ProjectCode, WallTypeRule[]? WallTypes)
{
    public const string Masonry = "alvenaria";
    public const string Separate = "separado";
    public const string Excluded = "fora";
    public const string Unclassified = "não classificado";

    public static WallClassification Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        var classification = JsonSerializer.Deserialize<WallClassification>(json, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            AllowDuplicateProperties = false
        }) ?? throw new InvalidOperationException("Classificação vazia.");
        classification.Validate();
        return classification;
    }

    public string CategoryOf(string? typeName) =>
        WallTypes!.FirstOrDefault(rule => rule.Name == typeName)?.Category ?? Unclassified;

    private void Validate()
    {
        if (SchemaVersion != 1) throw new InvalidOperationException("A versão da classificação deve ser 1.");
        if (string.IsNullOrWhiteSpace(ProjectCode)) throw new InvalidOperationException("Informe o código do projeto.");
        if (WallTypes is null || WallTypes.Length == 0) throw new InvalidOperationException("Informe pelo menos um tipo de parede.");
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var rule in WallTypes)
        {
            if (rule is null || string.IsNullOrWhiteSpace(rule.Name) || !names.Add(rule.Name))
                throw new InvalidOperationException("Tipo de parede vazio ou repetido.");
            if (rule.Category is not (Masonry or Separate or Excluded))
                throw new InvalidOperationException($"Categoria inválida para {rule.Name}. Use {Masonry}, {Separate} ou {Excluded}.");
        }
    }
}

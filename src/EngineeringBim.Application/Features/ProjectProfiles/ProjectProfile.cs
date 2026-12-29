using System.Text.Json;
using System.Text.Json.Serialization;

namespace EngineeringBim.Application.Features.ProjectProfiles;

public sealed record ProfileReference(string? Description, double? ProjectElevation, string? Status);
public sealed record ProfileStory(string? Name, double? ProjectElevation, string? Status, ProfileHeight[]? Heights = null);

/// <summary>A height of the story. Relative values depend on <see cref="Measure"/>, see ADR-034.</summary>
public sealed record ProfileHeight(
    string? Element,
    string? Measure,
    double? ValueMillimeters,
    string? Point,
    string? Source,
    string? Revision,
    string? Status);

public sealed record ProfileSourceModel(string? FileName, string? Sha256);

public sealed record ProjectProfile(
    int SchemaVersion,
    string? Status,
    string? ProjectCode,
    string? Revision,
    string? Intervention,
    string? Unit,
    ProfileReference? VerticalReference,
    ProfileStory[]? Stories,
    ProfileSourceModel? SourceModel,
    string[]? Notes)
{
    public static ProjectProfile Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        using var document = JsonDocument.Parse(json);
        RejectDuplicates(document.RootElement);
        return document.RootElement.Deserialize<ProjectProfile>(new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
        }) ?? throw new InvalidOperationException("Perfil vazio.");
    }

    private static void RejectDuplicates(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject())
            {
                if (!names.Add(property.Name))
                    throw new InvalidOperationException($"Propriedade duplicada: {property.Name}.");
                RejectDuplicates(property.Value);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
            foreach (var item in element.EnumerateArray()) RejectDuplicates(item);
    }
}
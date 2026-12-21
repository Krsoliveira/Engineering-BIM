using System.Text.Json;
using System.Text.Json.Serialization;

namespace EngineeringBim.Application.Features.LevelPlanning;

public sealed record PlannedLevel(string Name, double? ProjectElevationMillimeters, bool CreateFloorPlan);

public sealed record LevelPlanConfiguration(int SchemaVersion, PlannedLevel[] Levels)
{
    public static LevelPlanConfiguration Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        using var document = JsonDocument.Parse(json);
        CheckDuplicateProperties(document.RootElement);
        var configuration = document.RootElement.Deserialize<LevelPlanConfiguration>(new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
        }) ?? throw new InvalidOperationException("A configuração de níveis está vazia.");

        if (configuration.SchemaVersion != 1 || configuration.Levels is null
            || configuration.Levels.Length == 0 || configuration.Levels.Any(level => level is null))
            throw new InvalidOperationException("Informe a versão 1 e pelo menos um nível.");
        return configuration;
    }

    private static void CheckDuplicateProperties(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject())
            {
                if (!names.Add(property.Name))
                    throw new InvalidOperationException($"Propriedade duplicada: {property.Name}.");
                CheckDuplicateProperties(property.Value);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray()) CheckDuplicateProperties(item);
        }
    }
}
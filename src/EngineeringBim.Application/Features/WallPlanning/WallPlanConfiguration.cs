using System.Text.Json;
using System.Text.Json.Serialization;
using EngineeringBim.Application.Features.FloorPlanning;
using EngineeringBim.Application.Features.InsertPlanning;
using EngineeringBim.Application.Features.VisualExports;

namespace EngineeringBim.Application.Features.WallPlanning;

public sealed record WallPlanOrigin(double? XMillimeters, double? YMillimeters);
public sealed record WallPlanType(string? Name, double? ThicknessMillimeters);
public sealed record WallPlanLine(string? Id, string? WallType, string? From = null, double? ClearMillimeters = null);
public sealed record WallPlanWall(string? Mark, string? Line, string? Start, string? End);
public sealed record WallPlanOpening(string? Mark, string? Wall, string? FromLine, double? ClearMillimeters,
    double? WidthMillimeters, double? HeightMillimeters, double? SillMillimeters);
public sealed record WallPlanChecks(double? TotalWidthMillimeters = null, double? TotalDepthMillimeters = null);

/// <summary>ADR-030: walls described by named lines and the clear distance between their faces. ADR-032: floors under them. ADR-035: doors and windows in the openings.</summary>
public sealed record WallPlanConfiguration(int SchemaVersion, string? ProjectCode, WallPlanOrigin? Origin,
    string? BaseLevel, string? Phase, double? WallHeightMillimeters, WallPlanType[]? WallTypes,
    WallPlanLine[]? VerticalLines, WallPlanLine[]? HorizontalLines, WallPlanWall[]? Walls,
    WallPlanOpening[]? Openings = null, WallPlanChecks? Checks = null, FloorPlanItem[]? Floors = null,
    InsertPlanItem[]? Inserts = null)
{
    public const int SupportedVersion = 1;

    public static WallPlanConfiguration Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        var configuration = JsonSerializer.Deserialize<WallPlanConfiguration>(json, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            AllowDuplicateProperties = false
        }) ?? throw new InvalidOperationException("O arquivo de medidas está vazio.");
        configuration.ValidateStructure();
        return configuration;
    }

    internal void ValidateStructure()
    {
        if (SchemaVersion != SupportedVersion)
            throw new InvalidOperationException($"A versão do arquivo de medidas deve ser {SupportedVersion}.");
        VisualExportRequest.ValidateToken(ProjectCode, "Projeto"); // it is part of the wall key
        RequireItems(WallTypes, "wallTypes");
        RequireItems(VerticalLines, "verticalLines");
        RequireItems(HorizontalLines, "horizontalLines");
        RequireItems(Walls, "walls");
        if (Openings?.Any(opening => opening is null) == true)
            throw new InvalidOperationException("A lista openings contém um item vazio.");
        if (Floors?.Any(floor => floor is null) == true)
            throw new InvalidOperationException("A lista floors contém um item vazio.");
        if (Inserts?.Any(insert => insert is null) == true)
            throw new InvalidOperationException("A lista inserts contém um item vazio.");
    }

    private static void RequireItems<T>(T[]? items, string field) where T : class
    {
        if (items is null || items.Length == 0 || items.Any(item => item is null))
            throw new InvalidOperationException($"Informe pelo menos um item em {field}, sem itens vazios.");
    }
}

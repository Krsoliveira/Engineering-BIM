using System.Text.Json;
using System.Text.Json.Serialization;
using EngineeringBim.Application.Features.VisualExports;

namespace EngineeringBim.Application.Features.StoryViews;

/// <summary>Outer rectangle of the building, from the internal origin of the model. The margin is added on every side.</summary>
public sealed record StoryViewArea(double? OriginXMillimeters, double? OriginYMillimeters,
    double? WidthMillimeters, double? DepthMillimeters, double? MarginMillimeters);

/// <summary>Vertical limits of sections and elevations, as project elevations.</summary>
public sealed record StoryViewHeights(double? BottomProjectElevationMillimeters, double? TopProjectElevationMillimeters);

/// <summary>A view without a name is not requested. Heights are measured from the level.</summary>
public sealed record StoryViewStory(string? Code, string? Level, double? ProjectElevationMillimeters,
    string? FloorPlanName = null, double? CutHeightMillimeters = null, string? View3DName = null,
    double? BelowLevelMillimeters = null, double? ClipHeightMillimeters = null);

/// <summary>LookTo is +X, -X, +Y or -Y. The position goes from the area origin to the cut, along the axis of LookTo.</summary>
public sealed record StoryViewSection(string? Code, string? Name, string? LookTo, double? PositionMillimeters);

public sealed record StoryViewElevation(string? Code, string? Name, string? LookTo);

/// <summary>ADR-036: floor plans, 3D clips, sections and elevations requested for a project.</summary>
public sealed record StoryViewConfiguration(int SchemaVersion, string? ProjectCode, string? Revision, int? Scale,
    StoryViewArea? Area, StoryViewStory[]? Stories, StoryViewHeights? Heights = null,
    StoryViewSection[]? Sections = null, StoryViewElevation[]? Elevations = null)
{
    public const int SupportedVersion = 1;

    public static StoryViewConfiguration Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        var configuration = JsonSerializer.Deserialize<StoryViewConfiguration>(json, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            AllowDuplicateProperties = false
        }) ?? throw new InvalidOperationException("O arquivo de vistas está vazio.");
        configuration.ValidateStructure();
        return configuration;
    }

    internal void ValidateStructure()
    {
        if (SchemaVersion != SupportedVersion)
            throw new InvalidOperationException($"A versão do arquivo de vistas deve ser {SupportedVersion}.");
        VisualExportRequest.ValidateToken(ProjectCode, "Projeto"); // it is part of the view key
        VisualExportRequest.ValidateToken(Revision, "Revisão");
        if (Area is null) throw new InvalidOperationException("Informe a área da edificação em area.");
        if (Stories is null || Stories.Length == 0) throw new InvalidOperationException("Informe pelo menos um pavimento em stories.");
        if (Stories.Any(item => item is null) || Sections?.Any(item => item is null) == true || Elevations?.Any(item => item is null) == true)
            throw new InvalidOperationException("As listas stories, sections e elevations não aceitam itens vazios.");
    }
}

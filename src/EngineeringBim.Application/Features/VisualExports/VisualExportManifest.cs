namespace EngineeringBim.Application.Features.VisualExports;

public sealed record ExportVector(double X, double Y, double Z);

public sealed record VisualExportView(
    string Id,
    string Name,
    string UniqueId,
    int ScaleDenominator,
    string DisplayStyle,
    bool? RoofHidden,
    ExportVector EyeMeters,
    ExportVector UpDirection,
    ExportVector ForwardDirection,
    string? Phase = null,
    string? PhaseFilter = null,
    PhaseOmissions? WallsOutOfPhase = null,
    PhaseOmissions? RoofsOutOfPhase = null,
    PhaseOmissions? FloorsOutOfPhase = null,
    bool? LevelsHidden = null)
{
    public string? DescribeVisibleLevels() => LevelsHidden == false
        ? $"Os níveis estão visíveis na {Id} e podem reduzir a casa na imagem. Execute Vistas V01 / V02 antes de exportar."
        : null;
}

public sealed record VisualExportArtifact(
    string ViewId,
    string Format,
    string FileName,
    long Bytes,
    string Sha256,
    int? WidthPixels,
    int? HeightPixels);

public sealed record VisualExportManifest(
    int SchemaVersion,
    string ProjectCode,
    string Revision,
    DateTimeOffset CreatedUtc,
    string RevitVersion,
    string RevitBuild,
    string DisplayLengthUnit,
    string CoordinateBasis,
    int? RequestedImageWidthPixels,
    IReadOnlyList<VisualExportView> Views,
    IReadOnlyList<VisualExportArtifact> Artifacts,
    IReadOnlyList<string> Limitations,
    IReadOnlyList<WallPhaseAudit>? WallPhases = null,
    IReadOnlyList<ElementPhaseAudit>? ElementPhases = null);

public sealed record VisualExportResult(string Directory, VisualExportManifest Manifest);
namespace EngineeringBim.Application.Features.ModelInspection;

public sealed record ModelInfo(
    string DocumentTitle,
    string RevitVersion,
    string RevitBuild,
    bool IsFamilyDocument,
    bool IsWorkshared);

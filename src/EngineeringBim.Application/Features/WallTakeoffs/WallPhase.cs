namespace EngineeringBim.Application.Features.WallTakeoffs;

/// <summary>
/// Phases by name, as written in the IFC (ADR-029). The IFC has no phase order, so a wall is never labelled existing or new.
/// </summary>
public sealed record WallPhase(string? Created, string? Demolished, string? PendingReason)
{
    public const string PropertySetName = "EBIM_Fase";
    public const string CreatedPropertyName = "FaseCriacao";
    public const string DemolishedPropertyName = "FaseDemolicao";

    public static readonly WallPhase NotInformed = new(null, null, null);

    public static WallPhase Pending(string reason) => new(null, null, reason);

    public WallPhaseStatus Status => PendingReason is not null ? WallPhaseStatus.Pending
        : Created is null ? WallPhaseStatus.NotInformed : WallPhaseStatus.Informed;
}

public enum WallPhaseStatus { Informed, NotInformed, Pending }

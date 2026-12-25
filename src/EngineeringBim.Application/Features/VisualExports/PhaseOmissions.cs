namespace EngineeringBim.Application.Features.VisualExports;

/// <summary>Situation of an element in the phase of the exported view. The exporter leaves out all but the first one.</summary>
public enum PhaseSituation { InPhase, Demolished, Temporary, Future }

/// <summary>Elements that the phase of the view leaves out of the IFC.</summary>
public sealed record PhaseOmissions(int Demolished, int Temporary, int Future)
{
    public int Total => Demolished + Temporary + Future;

    public static PhaseOmissions Count(IEnumerable<PhaseSituation> situations)
    {
        var counts = situations.CountBy(situation => situation).ToDictionary();
        return new(counts.GetValueOrDefault(PhaseSituation.Demolished), counts.GetValueOrDefault(PhaseSituation.Temporary),
            counts.GetValueOrDefault(PhaseSituation.Future));
    }

    /// <param name="masculine">Gender of the counted noun in Portuguese: "pisos" is masculine, "paredes" and "coberturas" are not.</param>
    public string Describe(bool masculine = false) => masculine
        ? $"{Total} ({Demolished} demolido(s), {Temporary} temporário(s), {Future} futuro(s))"
        : $"{Total} ({Demolished} demolida(s), {Temporary} temporária(s), {Future} futura(s))";
}

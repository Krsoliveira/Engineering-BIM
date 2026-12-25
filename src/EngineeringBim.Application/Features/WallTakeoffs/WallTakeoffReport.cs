using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using EngineeringBim.Domain.Quantities;

namespace EngineeringBim.Application.Features.WallTakeoffs;

public sealed record WallTakeoffSource(string ProjectCode, string IfcFileName, string IfcSha256, string ClassificationSha256, DateTimeOffset CreatedUtc);

/// <summary>Calculation memory of ADR-028, rule 6. Nothing here is released for budgeting.</summary>
public static class WallTakeoffReport
{
    public const string PhaseNotInformed = "não informada no IFC";
    private const string PhasePending = "pendente";
    public const string Release = "não liberado para orçamento";
    private const string Separator = ";"; // pt-BR Excel
    private static readonly CultureInfo Portuguese = CultureInfo.GetCultureInfo("pt-BR");
    private static readonly string[] Limitations =
    [
        "A área líquida representa uma face. Vergas, contravergas, revestimento e perdas não foram calculados.",
        "Os vãos são os recortes do modelo. Recorte que ultrapasse a parede ou se sobreponha a outro exige conferência.",
        "Não foi verificado se há pilares ou vigas dentro das paredes.",
        "Falta a comparação com um levantamento manual."
    ];

    /// <summary>Tells how many walls have a phase in the IFC, for the file as a whole.</summary>
    public static string DescribePhases(WallTakeoff takeoff)
    {
        int informed = takeoff.Lines.Count(line => line.Wall.Phase.Status == WallPhaseStatus.Informed);
        if (informed == takeoff.Lines.Count) return "informada no IFC";
        return takeoff.Lines.All(line => line.Wall.Phase.Status == WallPhaseStatus.NotInformed)
            ? PhaseNotInformed : $"informada em {informed} de {takeoff.Lines.Count} paredes";
    }

    public static string DescribePhase(WallPhaseStatus status, string? createdPhase) => status switch
    {
        WallPhaseStatus.Informed => createdPhase!,
        WallPhaseStatus.NotInformed => PhaseNotInformed,
        _ => PhasePending
    };

    private static IEnumerable<string> PhaseLimitations(WallTakeoff takeoff)
    {
        var phases = takeoff.Lines.Select(line => line.Wall.Phase).ToArray();
        if (phases.Any(phase => phase.Status != WallPhaseStatus.Informed))
            yield return "Há paredes sem fase confiável no IFC. Elas foram medidas, mas não separadas por fase.";
        if (phases.Any(phase => phase.Status == WallPhaseStatus.Informed))
        {
            yield return "O total soma todas as fases. O IFC traz o nome da fase, não a ordem: use os subtotais para separar o que já existe do que será construído.";
            yield return "Paredes demolidas, temporárias ou futuras na fase da vista exportada não estão no IFC e não foram medidas.";
        }
        if (phases.Any(phase => phase.Demolished is not null))
            yield return "Há paredes com fase de demolição. Elas estão no subtotal da fase de criação e identificadas na lista de paredes.";
    }

    public static string ToJson(WallTakeoff takeoff, WallTakeoffSource source) => JsonSerializer.Serialize(new
    {
        schemaVersion = 1,
        criterion = "ADR-028",
        source,
        phase = DescribePhases(takeoff),
        release = Release,
        toleranceSquareMeters = WallNetAreaCheck.ToleranceSquareMeters,
        masonryNetAreaSquareMeters = takeoff.MasonryNetAreaSquareMeters,
        subtotals = takeoff.Subtotals,
        walls = takeoff.Lines,
        limitations = PhaseLimitations(takeoff).Concat(Limitations)
    }, new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Latin1Supplement),
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    });

    public static string SubtotalsToCsv(WallTakeoff takeoff) => Csv(
        ["Categoria", "Tipo", "Espessura (mm)", "Paredes medidas", "Área líquida (m²)", "Área de vãos (m²)", "Paredes a revisar", "Fase", "Situação"],
        takeoff.Subtotals.Select(s => new[] { Cell(s.Category), Cell(s.TypeName), Cell(s.ThicknessMillimeters, 1), Cell(s.MeasuredWalls, 0),
            Cell(s.NetAreaSquareMeters, 3), Cell(s.OpeningAreaSquareMeters, 3), Cell(s.WallsForReview, 0),
            Cell(DescribePhase(s.PhaseStatus, s.CreatedPhase)), Release }));

    public static string WallsToCsv(WallTakeoff takeoff) => Csv(
        ["Parede", "GlobalId", "Categoria", "Tipo", "Pavimento", "Espessura (mm)", "Área líquida (m²)", "Área pelo volume (m²)",
            "Diferença (m²)", "Conferência", "Motivo", "Fase", "Situação", "Fase de demolição", "Pendência da fase"],
        takeoff.Lines.Select(l => new[] { Cell(l.Wall.Tag), Cell(l.Wall.GlobalId), Cell(l.Category), Cell(l.Wall.TypeName), Cell(l.Wall.Storey),
            Cell(l.Wall.ThicknessMillimeters, 1), Cell(l.Wall.NetAreaSquareMeters, 3), Cell(l.Check.AreaFromVolumeSquareMeters, 3),
            Cell(l.Check.DifferenceSquareMeters, 3), Describe(l.Check.Status), Cell(l.Wall.PendingReason),
            Cell(DescribePhase(l.Wall.Phase.Status, l.Wall.Phase.Created)), Release, Cell(l.Wall.Phase.Demolished), Cell(l.Wall.Phase.PendingReason) }));

    public static string OpeningsToCsv(WallTakeoff takeoff) => Csv(
        ["Parede", "Vão", "GlobalId", "Largura (mm)", "Altura (mm)", "Área (m²)", "Motivo da pendência"],
        takeoff.Lines.SelectMany(l => l.Wall.Openings, (l, o) => new[] { Cell(l.Wall.Tag), Cell(o.Tag), Cell(o.GlobalId),
            Cell(o.WidthMillimeters, 1), Cell(o.HeightMillimeters, 1), Cell(o.AreaSquareMeters, 3), Cell(o.PendingReason) }));

    private static string Describe(WallAreaStatus status) => status switch
    {
        WallAreaStatus.Confirmed => "conferida",
        WallAreaStatus.Divergent => "divergente, fora do total",
        _ => "pendente, fora do total"
    };

    private static string Csv(string[] header, IEnumerable<string[]> rows) =>
        string.Concat(rows.Prepend(header).Select(row => string.Join(Separator, row) + "\r\n"));

    private static string Cell(double? value, int decimals) => value?.ToString("F" + decimals, Portuguese) ?? "";

    private static string Cell(string? text)
    {
        if (string.IsNullOrEmpty(text)) return "";
        // Names come from the IFC. A leading sign would make Excel run them as a formula.
        if ("=+-@\t\r".Contains(text[0])) text = "'" + text;
        return text.IndexOfAny([';', '"', '\r', '\n']) < 0 ? text : "\"" + text.Replace("\"", "\"\"") + "\"";
    }
}

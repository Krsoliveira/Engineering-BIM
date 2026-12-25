using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using EngineeringBim.Domain.Quantities;

namespace EngineeringBim.Application.Features.WallTakeoffs;

public sealed record WallTakeoffSource(string ProjectCode, string IfcFileName, string IfcSha256, string ClassificationSha256, DateTimeOffset CreatedUtc);

/// <summary>Calculation memory of ADR-028, rule 6. The IFC has no phase, so nothing here is released for budgeting.</summary>
public static class WallTakeoffReport
{
    public const string Phase = "não informada no IFC";
    public const string Release = "não liberado para orçamento";
    private const string Separator = ";"; // pt-BR Excel
    private static readonly CultureInfo Portuguese = CultureInfo.GetCultureInfo("pt-BR");
    private static readonly string[] Limitations =
    [
        "O IFC não informa a fase. Paredes existentes, a demolir e a construir não foram separadas.",
        "A área líquida representa uma face. Vergas, contravergas, revestimento e perdas não foram calculados.",
        "Os vãos são os recortes do modelo. Recorte que ultrapasse a parede ou se sobreponha a outro exige conferência.",
        "Não foi verificado se há pilares ou vigas dentro das paredes.",
        "Falta a comparação com um levantamento manual."
    ];

    public static string ToJson(WallTakeoff takeoff, WallTakeoffSource source) => JsonSerializer.Serialize(new
    {
        schemaVersion = 1,
        criterion = "ADR-028",
        source,
        phase = Phase,
        release = Release,
        toleranceSquareMeters = WallNetAreaCheck.ToleranceSquareMeters,
        masonryNetAreaSquareMeters = takeoff.MasonryNetAreaSquareMeters,
        subtotals = takeoff.Subtotals,
        walls = takeoff.Lines,
        limitations = Limitations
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
            Cell(s.NetAreaSquareMeters, 3), Cell(s.OpeningAreaSquareMeters, 3), Cell(s.WallsForReview, 0), Phase, Release }));

    public static string WallsToCsv(WallTakeoff takeoff) => Csv(
        ["Parede", "GlobalId", "Categoria", "Tipo", "Pavimento", "Espessura (mm)", "Área líquida (m²)", "Área pelo volume (m²)",
            "Diferença (m²)", "Conferência", "Motivo", "Fase", "Situação"],
        takeoff.Lines.Select(l => new[] { Cell(l.Wall.Tag), Cell(l.Wall.GlobalId), Cell(l.Category), Cell(l.Wall.TypeName), Cell(l.Wall.Storey),
            Cell(l.Wall.ThicknessMillimeters, 1), Cell(l.Wall.NetAreaSquareMeters, 3), Cell(l.Check.AreaFromVolumeSquareMeters, 3),
            Cell(l.Check.DifferenceSquareMeters, 3), Describe(l.Check.Status), Cell(l.Wall.PendingReason), Phase, Release }));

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

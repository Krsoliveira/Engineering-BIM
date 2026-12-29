using System.Text;
using System.Text.Json;
using EngineeringBim.Application.Features.WallPlanning;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class WallPlanSpreadsheetTests
{
    private static readonly Dictionary<string, object?[][]> Room = new()
    {
        ["Obra"] = [["Campo", "Valor", "Explicação"], ["Versão do modelo", 1, "Não alterar."], ["Código da obra", "SALA"], ["Nível de base", "Térreo"],
            ["Fase", "Construção nova"], ["Altura das paredes (mm)", 2800], ["Origem X (mm)", 1000], ["Origem Y (mm)", 500],
            ["Largura total medida (mm)", 3300], ["Comprimento total medido (mm)"]],
        ["Tipos"] = [["Tipo de parede", "Espessura (mm)"], ["Grossa", 200], ["Fina", 100]],
        ["Linhas"] = [["Direção", "Linha", "Tipo de parede", "A partir da linha", "Vão livre (mm)"], ["Vertical", "A", "Grossa"], ["Vertical", "B", "Fina", "A", 3000],
            ["Horizontal", 1, "Grossa"], ["Horizontal", "2", "Fina", 1, 2000]],
        ["Paredes"] = [["Parede", "Fica na linha", "Começa na linha", "Termina na linha"], ["P1", 1, "A", "B"], ["P2", 2, "A", "B"], ["P3", "A", 1, 2], ["P4", "B", 1, 2]],
        ["Vãos"] = [["Vão", "Parede", "A partir da linha", "Distância livre (mm)", "Largura (mm)", "Altura (mm)", "Peitoril (mm)"], ["J1", "P1", "A", 500, 1000, 1200, 1000.5]]
    };

    private static WallPlanConfiguration Parse(Dictionary<string, object?[][]> sheets) =>
        WallPlanSpreadsheet.Parse(SpreadsheetSamples.Build([.. sheets.Select(sheet => (sheet.Key, SpreadsheetSamples.Rows(sheet.Value)))]));

    // Row and column as in Excel: B3 is (3, 2).
    private static Dictionary<string, object?[][]> With(string sheet, int row, int column, object? value)
    {
        var rows = Room[sheet].Select(line => line.ToArray()).ToList();
        while (rows.Count < row) rows.Add([]);
        if (rows[row - 1].Length < column) rows[row - 1] = [.. rows[row - 1], .. new object?[column - rows[row - 1].Length]];
        rows[row - 1][column - 1] = value;
        return new(Room) { [sheet] = [.. rows] };
    }

    private static string Refusal(Dictionary<string, object?[][]> sheets) => Assert.Throws<InvalidOperationException>(() => Parse(sheets)).Message;

    [Fact]
    public void ProducesTheSameConfigurationOfTheJsonFile()
    {
        var expected = WallPlanSamples.Room() with { Openings = [new("J1", "P1", "A", 500, 1000, 1200, 1000.5)], Checks = new(3300) };
        Assert.Equal(JsonSerializer.Serialize(expected), JsonSerializer.Serialize(Parse(Room)));
    }

    [Fact]
    public void OpeningsAreOptional() => Assert.Empty(Parse(new(Room) { ["Vãos"] = [Room["Vãos"][0]] }).Openings!);

    private static readonly object?[] FloorTitles = ["Piso", "Tipo de piso", "Espessura (mm)", "Contorno", "Topo em relação ao nível (mm)"];

    private static Dictionary<string, object?[][]> WithFloors(params object?[][] rows) => new(Room) { ["Pisos"] = rows };

    [Fact]
    public void ReadsTheOptionalFloors()
    {
        const string outline = "Face externa das paredes";
        Assert.Equal([WallPlanSamples.Slab, WallPlanSamples.Screed],
            Parse(WithFloors(FloorTitles, ["L1", "Laje 100 mm", 100, outline, -30], ["L2", "Contrapiso 30 mm", 30, outline, 0])).Floors!);
        Assert.Null(Parse(Room).Floors);
        Assert.Null(Parse(WithFloors(FloorTitles)).Floors);
        Assert.Null(Parse(WithFloors()).Floors);
    }

    [Theory]
    [InlineData(2, "100 mm", "Face externa das paredes", 0, "Pisos!C2: \"100 mm\" está como texto")]
    [InlineData(2, null, "Face externa das paredes", 0, "Pisos!C2: falta informar")]
    [InlineData(2, 100, "Ambiente", 0, "Pisos!D2: use Face externa das paredes")]
    [InlineData(2, 100, null, 0, "Pisos!D2: falta informar")]
    [InlineData(2, 100, "Face externa das paredes", null, "Pisos!E2: falta informar")]
    [InlineData(1, 100, "Face externa das paredes", 0, "Pisos!B1: o título deve ser \"Tipo de piso\"")]
    public void ReportsTheCellOfTheFloorToCorrect(int titleOfTheType, object? thickness, object? outline, object? top, string expected)
    {
        object?[] titles = [FloorTitles[0], titleOfTheType == 1 ? "Tipo" : FloorTitles[1], .. FloorTitles[2..]];
        Assert.Contains(expected, Refusal(WithFloors(titles, ["L1", "Laje 100 mm", thickness, outline, top])), StringComparison.Ordinal);
    }

    [Fact]
    public void ANoteBesideTheFloorsIsRefused() =>
        Assert.Contains("Pisos!G2: há conteúdo fora", Refusal(WithFloors(FloorTitles, ["L1", "Laje", 100, "Face externa das paredes", 0, null, "ver"])), StringComparison.Ordinal);

    [Fact]
    public void ReadsTheOptionalDoorsAndWindows()
    {
        object?[] titles = ["Vão", "Família", "Tipo"];
        Dictionary<string, object?[][]> With(params object?[][] rows) => new(Room) { ["Esquadrias"] = rows };
        Assert.Equal([new("J1", "Janela", "100 x 120"), new("2", "Porta", "80")], Parse(With(titles, ["J1", "Janela", "100 x 120"], [2, "Porta", 80])).Inserts!);
        Assert.Null(Parse(Room).Inserts);
        Assert.Null(Parse(With(titles)).Inserts);
        Assert.Null(Parse(With()).Inserts);
        Assert.Contains("Esquadrias!C2: falta informar", Refusal(With(titles, ["J1", "Janela"])), StringComparison.Ordinal);
        Assert.Contains("Esquadrias!B1: o título deve ser \"Família\"", Refusal(With(["Vão", "Nome", "Tipo"])), StringComparison.Ordinal);
        Assert.Contains("Esquadrias!D2: há conteúdo fora", Refusal(With(titles, ["J1", "Janela", "100 x 120", "ver"])), StringComparison.Ordinal);
    }

    [Fact]
    public void TheJsonFileAcceptsTheSameDoorsAndWindows()
    {
        var room = WallPlanSamples.Room() with { Inserts = [new("J1", "Janela", "100 x 120")] };
        var json = JsonSerializer.Serialize(room, JsonSerializerOptions.Web);
        Assert.Contains("\"inserts\":[{\"opening\":\"J1\",\"family\":\"Janela\",\"type\":\"100 x 120\"}]", json, StringComparison.Ordinal);
        Assert.Equal(room.Inserts, WallPlanConfiguration.Parse(json).Inserts!);
        Assert.Throws<InvalidOperationException>(() => WallPlanConfiguration.Parse(JsonSerializer.Serialize(room with { Inserts = [null!] }, JsonSerializerOptions.Web)));
    }

    [Theory]
    [InlineData("Linhas", 3, 5, "2.860", "Linhas!E3: \"2.860\" está como texto")]
    [InlineData("Linhas", 3, 5, null, "Linhas!E3: falta informar")]
    [InlineData("Linhas", 3, 4, null, "Linhas!D3: falta informar")]
    [InlineData("Linhas", 2, 1, "Diagonal", "Linhas!A2: use Vertical ou Horizontal")]
    [InlineData("Linhas", 4, 2, 1.5, "Linhas!B4: digite um texto ou um número inteiro")]
    [InlineData("Tipos", 5, 2, 90, "Tipos!A5: falta informar")]
    [InlineData("Vãos", 2, 7, null, "Vãos!G2: falta informar")]
    [InlineData("Vãos", 2, 9, "anotação", "Vãos!I2: há conteúdo fora das colunas")]
    [InlineData("Paredes", 1, 3, "Início", "Paredes!C1: o título deve ser \"Começa na linha\"")]
    [InlineData("Obra", 2, 2, 2, "A versão do modelo deve ser 1")]
    [InlineData("Obra", 3, 2, null, "Obra!B3: falta informar")]
    [InlineData("Obra", 7, 2, "zero", "Obra!B7: \"zero\" está como texto")]
    [InlineData("Obra", 4, 1, "Pavimento", "Obra!A4: campo desconhecido")]
    [InlineData("Obra", 4, 1, "Fase", "o campo Fase está repetido")]
    public void ReportsTheCellToCorrect(string sheet, int row, int column, object? value, string expected) =>
        Assert.Contains(expected, Refusal(With(sheet, row, column, value)), StringComparison.Ordinal);

    [Fact]
    public void ReportsMissingSheetsAndEmptyTables()
    {
        Assert.Contains("A aba Vãos não foi encontrada", Refusal(new(Room.Where(sheet => sheet.Key != "Vãos"))), StringComparison.Ordinal);
        var empty = Refusal(new(Room) { ["Tipos"] = [Room["Tipos"][0]], ["Linhas"] = [.. Room["Linhas"][..3]], ["Paredes"] = [Room["Paredes"][0]] });
        Assert.Contains("(3):", empty, StringComparison.Ordinal);
        Assert.Contains("Linhas: informe pelo menos uma linha Horizontal", empty, StringComparison.Ordinal);
    }

    [Fact]
    public void ReportsEveryProblemAtOnceUpToTheLimit()
    {
        var message = Refusal(new(Room) { ["Tipos"] = [Room["Tipos"][0], .. Enumerable.Range(0, 10).Select(_ => new object?[] { "Fina", "90 mm" })] });
        Assert.Equal(8, message.Split('•').Length - 1);
        Assert.Contains("Mais 2 não listados", message, StringComparison.Ordinal);
    }

    [Fact]
    public void ANoteBesideATableDoesNotHideTheOtherProblems()
    {
        var sheets = With("Vãos", 2, 9, "conferir");
        sheets["Tipos"] = With("Tipos", 3, 2, "90 mm")["Tipos"];
        sheets["Obra"] = With("Obra", 3, 2, null)["Obra"];
        var message = Refusal(sheets);
        foreach (var address in new[] { "Obra!B3", "Tipos!B3", "Vãos!I2" }) Assert.Contains(address, message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("<f>1/0</f><v>#DIV/0!</v>", "t=\"e\"", "a fórmula tem erro (#DIV/0!)")]
    [InlineData("<f>90+0</f>", "", "a fórmula está sem resultado")]
    [InlineData("<v>1</v>", "t=\"b\"", "digite um número")]
    public void RefusesFormulasWithoutAValidResult(string content, string type, string expected)
    {
        var sheets = Room.Select(sheet => (sheet.Key, sheet.Key != "Tipos" ? SpreadsheetSamples.Rows(sheet.Value)
            : SpreadsheetSamples.Rows(sheet.Value[..2]) + $"<row r=\"3\"><c r=\"A3\" t=\"inlineStr\"><is><t>Fina</t></is></c><c r=\"B3\" {type}>{content}</c></row>"));
        var error = Assert.Throws<InvalidOperationException>(() => WallPlanSpreadsheet.Parse(SpreadsheetSamples.Build([.. sheets])));
        Assert.Contains($"Tipos!B3: {expected}", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TheExtensionChoosesTheFormat()
    {
        var savedAt = new DateTime(2026, 12, 25, 16, 5, 0);
        using var json = new MemoryStream(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(WallPlanSamples.Room(), JsonSerializerOptions.Web)));
        using var sheet = SpreadsheetSamples.Build([.. Room.Select(item => (item.Key, SpreadsheetSamples.Rows(item.Value)))]);
        Assert.Equal("SALA", WallPlanFile.Read(json, "sala.json", savedAt).Configuration.ProjectCode);
        var file = WallPlanFile.Read(sheet, "Sala.XLSX", savedAt);
        Assert.Equal(("SALA", "Arquivo: Sala.XLSX, salvo em 25/12/2026 16:05"), (file.Configuration.ProjectCode, file.Description));
        Assert.Contains(".xlsm", Assert.Throws<InvalidOperationException>(() => WallPlanFile.Read(sheet, "sala.xlsm", savedAt)).Message, StringComparison.Ordinal);
    }
}

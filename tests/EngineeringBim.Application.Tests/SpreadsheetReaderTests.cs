using EngineeringBim.Application.Features.Spreadsheets;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class SpreadsheetReaderTests
{
    private static SpreadsheetSheet Sheet(string rows, params string[] sharedTexts) =>
        SpreadsheetReader.Read(SpreadsheetSamples.Build([("Dados", rows)], sharedTexts), ["Dados"])["Dados"];

    private static void AssertRefused(Stream file, string expected) => Assert.Contains(expected,
        Assert.Throws<InvalidOperationException>(() => SpreadsheetReader.Read(file, ["Dados"])).Message, StringComparison.Ordinal);

    [Theory]
    [InlineData("""<c r="A1"><v>1910</v></c>""", SpreadsheetCellKind.Number, 1910, "")]
    [InlineData("""<c r="A1"><v>1.5E3</v></c>""", SpreadsheetCellKind.Number, 1500, "")]
    [InlineData("""<c r="A1"><f>1200+710</f><v>1910</v></c>""", SpreadsheetCellKind.Number, 1910, "")]
    [InlineData("""<c r="A1" t="s"><v>1</v></c>""", SpreadsheetCellKind.Text, 0, "Térreo alto")]
    [InlineData("""<c r="A1" t="inlineStr"><is><t> C1 </t></is></c>""", SpreadsheetCellKind.Text, 0, "C1")]
    [InlineData("""<c r="A1" t="str"><f>"C"&amp;1</f><v>C1</v></c>""", SpreadsheetCellKind.Text, 0, "C1")]
    [InlineData("""<c r="A1" t="b"><v>1</v></c>""", SpreadsheetCellKind.Boolean, 0, "")]
    [InlineData("""<c r="A1" t="e"><f>1/0</f><v>#DIV/0!</v></c>""", SpreadsheetCellKind.FormulaError, 0, "#DIV/0!")]
    [InlineData("""<c r="A1"><f>1200+710</f></c>""", SpreadsheetCellKind.FormulaWithoutResult, 0, "")]
    public void ReadsEachKindOfCell(string cell, SpreadsheetCellKind kind, double number, string text) =>
        Assert.Equal(new SpreadsheetCell(kind, number, text), Sheet($"""<row r="1">{cell}</row>""",
            "<si><t>outro</t></si>", "<si><r><t>Térreo</t></r><r><t> alto</t></r><rPh><t>guia</t></rPh></si>").Find(1, 1));

    [Theory]
    [InlineData("""<c r="A1" s="3"/>""")]
    [InlineData("""<c r="A1" t="s"><v>0</v></c>""")] // Excel saved a blank text like this one in the first filled template
    [InlineData("""<c r="A1" t="str"><f>""</f><v></v></c>""")]
    public void BlankCellsAreNotKept(string cell) => Assert.Empty(Sheet($"""<row r="1">{cell}</row>""", "<si><t></t></si>").Cells);

    [Fact]
    public void PositionsAreOptional()
    {
        var sheet = Sheet("""<row><c><v>1</v></c><c><v>2</v></c></row><row r="5"><c r="AB5"><v>3</v></c><c><v>4</v></c></row>""");
        Assert.Equal([(1, 1), (1, 2), (5, 28), (5, 29)], sheet.Cells.Keys.Order());
        Assert.Equal([1, 5], sheet.FilledRows);
        Assert.Equal("Dados!AB5", sheet.AddressOf(5, 28));
    }

    [Fact]
    public void ReadsOnlyTheRequestedSheets()
    {
        var sheets = SpreadsheetReader.Read(SpreadsheetSamples.Build(("Dados", ""), ("Rascunho", "<row r='x'/>")), ["Dados", "Ausente"]);
        Assert.Equal("Dados", Assert.Single(sheets).Key);
    }

    [Fact]
    public void RefusesFilesThatAreNotXlsx()
    {
        AssertRefused(new MemoryStream([0xD0, 0xCF, 0x11, 0xE0, 0xA1]), "senha");
        AssertRefused(new MemoryStream("{ }"u8.ToArray()), "não é uma planilha");
        AssertRefused(new MemoryStream(), "não é uma planilha");
        AssertRefused(new MemoryStream([0x50, 0x4B, 0x03, 0x04, 0x00]), "corrompido");
        AssertRefused(SpreadsheetSamples.Zip(("texto.txt", "x")), "corrompido");
        AssertRefused(SpreadsheetSamples.Build([("Dados", "")], [], ("xl/vbaProject.bin", "x")), "macros");
    }

    [Theory]
    [InlineData("""<row r="1"><c r="A1"><v>abc</v></c></row>""")]
    [InlineData("""<row r="1"><c r="A1" t="s"><v>9</v></c></row>""")]
    [InlineData("""<row r="0"><c><v>1</v></c></row>""")]
    [InlineData("""<row r="1"><c r="ZZZZZZZZZZ1"><v>1</v></c></row>""")]
    [InlineData("""<row r="1"><c r="A1"><v>1</v></c><c r="A1"><v>2</v></c></row>""")]
    public void RefusesBrokenContent(string rows) => AssertRefused(SpreadsheetSamples.Build(("Dados", rows)), "corrompido");

    [Fact]
    public void RefusesXmlWithEntities() => AssertRefused(SpreadsheetSamples.Zip(
        ("_rels/.rels", """<!DOCTYPE r [<!ENTITY e SYSTEM "file:///c:/windows/win.ini">]><r>&e;</r>""")), "corrompido");

    [Fact]
    public void RefusesFilesAboveTheLimits()
    {
        AssertRefused(new MemoryStream(new byte[SpreadsheetReader.MaximumFileBytes + 1]), "5 MB");
        AssertRefused(SpreadsheetSamples.Build(("Dados", new string(' ', (int)SpreadsheetReader.MaximumExpandedBytes))), "descompactada");
    }

    [Fact]
    public void LimitsTheFilledRowsAndIgnoresTheBlankOnes()
    {
        static string Rows(int count) => string.Concat(Enumerable.Repeat("<row><c><v>1</v></c></row>", count));
        var blank = string.Concat(Enumerable.Repeat("<row><c s='1'/></row>", 2000));
        Assert.Equal(1000, Sheet(blank + Rows(1000)).FilledRows.Count());
        AssertRefused(SpreadsheetSamples.Build(("Dados", Rows(1001))), "1.000 linhas");
    }
}

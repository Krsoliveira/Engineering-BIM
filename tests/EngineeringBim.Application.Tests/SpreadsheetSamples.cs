using System.IO.Compression;
using System.Security;
using System.Text;

namespace EngineeringBim.Application.Tests;

// Smallest .xlsx accepted by Excel, written by hand so that each test controls the XML it needs.
internal static class SpreadsheetSamples
{
    private const string Main = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private const string Office = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    private const string Links = "http://schemas.openxmlformats.org/package/2006/relationships";

    internal static MemoryStream Build(params (string Name, string Rows)[] sheets) => Build(sheets, []);

    internal static MemoryStream Build((string Name, string Rows)[] sheets, string[] sharedTexts, params (string Path, string Content)[] extraParts)
    {
        var numbered = sheets.Select((sheet, index) => (sheet.Name, sheet.Rows, Number: index + 1)).ToArray();
        return Zip([
            ("_rels/.rels", $"""<Relationships xmlns="{Links}"><Relationship Id="r1" Type="{Office}/officeDocument" Target="xl/workbook.xml"/></Relationships>"""),
            ("xl/workbook.xml", $"""<workbook xmlns="{Main}" xmlns:r="{Office}"><sheets>{string.Concat(numbered.Select(sheet => $"""<sheet name="{sheet.Name}" sheetId="{sheet.Number}" r:id="s{sheet.Number}"/>"""))}</sheets></workbook>"""),
            ("xl/_rels/workbook.xml.rels", $"""<Relationships xmlns="{Links}"><Relationship Id="t" Type="{Office}/sharedStrings" Target="/xl/sharedStrings.xml"/>{string.Concat(numbered.Select(sheet => $"""<Relationship Id="s{sheet.Number}" Type="{Office}/worksheet" Target="worksheets/sheet{sheet.Number}.xml"/>"""))}</Relationships>"""),
            ("xl/sharedStrings.xml", $"""<sst xmlns="{Main}">{string.Concat(sharedTexts)}</sst>"""),
            .. numbered.Select(sheet => ($"xl/worksheets/sheet{sheet.Number}.xml", $"""<worksheet xmlns="{Main}"><sheetData>{sheet.Rows}</sheetData></worksheet>""")),
            .. extraParts]);
    }

    internal static MemoryStream Zip(params (string Path, string Content)[] parts)
    {
        var file = new MemoryStream();
        using (var archive = new ZipArchive(file, ZipArchiveMode.Create, leaveOpen: true))
            foreach (var (path, content) in parts)
            {
                using var writer = new StreamWriter(archive.CreateEntry(path).Open(), new UTF8Encoding(false));
                writer.Write(content);
            }
        file.Position = 0;
        return file;
    }

    /// <summary>Numbers become number cells, texts become inline texts and null leaves the cell out.</summary>
    internal static string Rows(params object?[][] rows) => string.Concat(rows.Select((row, index) =>
        $"""<row r="{index + 1}">{string.Concat(row.Select((value, column) => Cell($"{(char)('A' + column)}{index + 1}", value)))}</row>"""));

    private static string Cell(string address, object? value) => value switch
    {
        null => "",
        string text => $"""<c r="{address}" t="inlineStr"><is><t>{SecurityElement.Escape(text)}</t></is></c>""",
        _ => FormattableString.Invariant($"""<c r="{address}"><v>{value}</v></c>""")
    };
}

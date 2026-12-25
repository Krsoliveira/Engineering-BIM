using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace EngineeringBim.Application.Features.Spreadsheets;

/// <summary>ADR-031: reads only the text and the numbers of the requested sheets of an .xlsx file. It never writes.</summary>
public static class SpreadsheetReader
{
    public const long MaximumFileBytes = 5 * 1024 * 1024;
    public const long MaximumExpandedBytes = 20 * 1024 * 1024;
    public const int MaximumFilledRows = 1000;
    private const int MaximumRow = 1_048_576, MaximumColumn = 16_384; // limits of the format
    private static readonly byte[] ZipSignature = [0x50, 0x4B, 0x03, 0x04];
    private static readonly byte[] CompoundFileSignature = [0xD0, 0xCF, 0x11, 0xE0]; // .xls and files with a password

    /// <summary>Returns the requested sheets that exist. The others are not read.</summary>
    public static IReadOnlyDictionary<string, SpreadsheetSheet> Read(Stream file, IReadOnlyCollection<string> sheetNames)
    {
        ArgumentNullException.ThrowIfNull(file);
        ArgumentNullException.ThrowIfNull(sheetNames);
        CheckFile(file);
        try
        {
            using var archive = new ZipArchive(file, ZipArchiveMode.Read, leaveOpen: true);
            return ReadSheets(new Package(archive, new ReadAllowance(MaximumExpandedBytes)), sheetNames);
        }
        catch (Exception error) when (error is InvalidDataException or XmlException or FormatException or OverflowException)
        {
            throw new InvalidOperationException("Não foi possível ler a planilha. O arquivo pode estar corrompido. Abra no Excel e salve novamente como .xlsx.", error);
        }
    }

    private static void CheckFile(Stream file)
    {
        if (file.Length > MaximumFileBytes) throw new InvalidOperationException($"A planilha passa de {MaximumFileBytes / 1024 / 1024} MB.");
        var signature = new byte[4];
        file.Position = 0;
        file.ReadAtLeast(signature, signature.Length, throwOnEndOfStream: false);
        file.Position = 0;
        if (signature.SequenceEqual(CompoundFileSignature))
            throw new InvalidOperationException("A planilha tem senha ou está no formato antigo .xls. Salve sem senha, como .xlsx.");
        if (!signature.SequenceEqual(ZipSignature)) throw new InvalidOperationException("O arquivo não é uma planilha .xlsx.");
    }

    private static Dictionary<string, SpreadsheetSheet> ReadSheets(Package package, IReadOnlyCollection<string> sheetNames)
    {
        if (package.HasMacros) throw new InvalidOperationException("A planilha tem macros. Salve como .xlsx, sem macros.");
        var workbookPath = package.RelatedParts("").FirstOrDefault(part => part.Type.EndsWith("/officeDocument", StringComparison.Ordinal))?.Path
            ?? throw new InvalidDataException("workbook");
        var parts = package.RelatedParts(workbookPath);
        var sharedPath = parts.FirstOrDefault(part => part.Type.EndsWith("/sharedStrings", StringComparison.Ordinal))?.Path;
        string[] sharedTexts = sharedPath is null ? [] : [.. Children(package.Load(sharedPath), "si").Select(ReadText)];

        var sheets = new Dictionary<string, SpreadsheetSheet>(StringComparer.Ordinal);
        foreach (var definition in package.Load(workbookPath).Descendants().Where(element => element.Name.LocalName == "sheet"))
        {
            var name = ((string?)definition.Attribute("name") ?? "").Normalize(NormalizationForm.FormC);
            if (!sheetNames.Contains(name)) continue;
            // The relationship id is the only attribute "id" with a namespace.
            var id = definition.Attributes().FirstOrDefault(attribute => attribute.Name.LocalName == "id" && attribute.Name.Namespace != XNamespace.None)?.Value;
            var path = parts.FirstOrDefault(part => part.Id == id)?.Path ?? throw new InvalidDataException(name);
            if (!sheets.TryAdd(name, new(name, ReadCells(name, package.Load(path), sharedTexts))))
                throw new InvalidOperationException($"A aba {name} aparece mais de uma vez.");
        }
        return sheets;
    }

    private static Dictionary<(int Row, int Column), SpreadsheetCell> ReadCells(string sheet, XElement worksheet, string[] sharedTexts)
    {
        var cells = new Dictionary<(int Row, int Column), SpreadsheetCell>();
        int row = 0, filledRows = 0;
        foreach (var line in Children(worksheet, "sheetData").SelectMany(data => Children(data, "row")))
        {
            // Both positions are optional in the format: without them, the item follows the previous one.
            row = (string?)line.Attribute("r") is { } number ? int.Parse(number, NumberStyles.None, CultureInfo.InvariantCulture) : row + 1;
            int column = 0, before = cells.Count;
            foreach (var item in Children(line, "c"))
            {
                column = (string?)item.Attribute("r") is { } reference ? ColumnOf(reference) : column + 1;
                if (row is < 1 or > MaximumRow || column is < 1 or > MaximumColumn) throw new InvalidDataException(sheet);
                if (ReadCell(item, sharedTexts) is { } cell && !cells.TryAdd((row, column), cell)) throw new InvalidDataException(sheet);
            }
            if (cells.Count > before && ++filledRows > MaximumFilledRows)
                throw new InvalidOperationException($"A aba {sheet} passa de {MaximumFilledRows.ToString("#,##0", CultureInfo.GetCultureInfo("pt-BR"))} linhas preenchidas.");
        }
        return cells;
    }

    private static SpreadsheetCell? ReadCell(XElement item, string[] sharedTexts)
    {
        var type = (string?)item.Attribute("t") ?? "n";
        if (type == "inlineStr") return TextCell(string.Concat(Children(item, "is").Select(ReadText)));
        var value = Children(item, "v").FirstOrDefault()?.Value;
        bool isFormula = Children(item, "f").Any();
        if (type == "str" && value is not null) return TextCell(value);
        if (string.IsNullOrEmpty(value)) return isFormula ? new(SpreadsheetCellKind.FormulaWithoutResult) : null;
        return type switch
        {
            "s" => TextCell(SharedText(value, sharedTexts)),
            "b" => new(SpreadsheetCellKind.Boolean),
            "e" => new(SpreadsheetCellKind.FormulaError, Text: value),
            "n" => new(SpreadsheetCellKind.Number, ParseNumber(value)),
            _ => TextCell(value) // dates written as text, by other programs
        };
    }

    private static string SharedText(string value, string[] sharedTexts)
    {
        int index = int.Parse(value, NumberStyles.None, CultureInfo.InvariantCulture);
        return index < sharedTexts.Length ? sharedTexts[index] : throw new InvalidDataException("sharedStrings");
    }

    private static double ParseNumber(string value)
    {
        double number = double.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);
        return double.IsFinite(number) ? number : throw new InvalidDataException(value);
    }

    private static SpreadsheetCell? TextCell(string text) =>
        string.IsNullOrWhiteSpace(text) ? null : new(SpreadsheetCellKind.Text, Text: text.Trim().Normalize(NormalizationForm.FormC));

    // A formatted text comes in pieces. Phonetic guides (rPh) are not part of it.
    private static string ReadText(XElement item) => string.Concat(item.Elements()
        .SelectMany(part => part.Name.LocalName switch { "t" => [part], "r" => Children(part, "t"), _ => Enumerable.Empty<XElement>() })
        .Select(text => text.Value));

    private static int ColumnOf(string reference)
    {
        int column = 0;
        foreach (char letter in reference.TakeWhile(char.IsAsciiLetterUpper)) column = checked(column * 26 + letter - 'A' + 1);
        return column;
    }

    // Local names: Excel has two namespaces for the same content, the usual one and the strict one.
    private static IEnumerable<XElement> Children(XElement parent, string name) => parent.Elements().Where(element => element.Name.LocalName == name);

    private sealed record RelatedPart(string Id, string Type, string Path);

    private sealed class Package(ZipArchive archive, ReadAllowance allowance)
    {
        internal bool HasMacros => archive.Entries.Any(entry => entry.FullName.EndsWith("vbaProject.bin", StringComparison.OrdinalIgnoreCase));

        internal XElement Load(string path)
        {
            var entry = archive.GetEntry(path) ?? throw new InvalidDataException(path);
            using var stream = new LimitedReadStream(entry.Open(), allowance);
            using var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            return XElement.Load(reader);
        }

        /// <summary>Parts linked by the given one. The empty path is the package itself.</summary>
        internal RelatedPart[] RelatedParts(string path)
        {
            int slash = path.LastIndexOf('/') + 1;
            var folder = path[..slash];
            return [.. Load($"{folder}_rels/{path[slash..]}.rels").Elements()
                .Where(link => (string?)link.Attribute("TargetMode") != "External")
                .Select(link => new RelatedPart((string?)link.Attribute("Id") ?? "", (string?)link.Attribute("Type") ?? "", Resolve(folder, (string?)link.Attribute("Target") ?? "")))];
        }

        // Uri solves "../" and absolute targets. The host is only a placeholder: nothing is downloaded.
        private static string Resolve(string folder, string target) =>
            Uri.TryCreate(new Uri("http://pacote/" + folder), target, out var address) ? Uri.UnescapeDataString(address.AbsolutePath).TrimStart('/') : "";
    }
}

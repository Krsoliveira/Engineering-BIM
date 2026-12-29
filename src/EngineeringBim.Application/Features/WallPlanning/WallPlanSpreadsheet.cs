using EngineeringBim.Application.Features.FloorPlanning;
using EngineeringBim.Application.Features.InsertPlanning;
using EngineeringBim.Application.Features.Spreadsheets;

namespace EngineeringBim.Application.Features.WallPlanning;

/// <summary>ADR-031, version 1: turns the sheets of the template into the same configuration of the JSON file. ADR-032 and ADR-035: the sheets of floors and of doors and windows are optional.</summary>
public static class WallPlanSpreadsheet
{
    private const string Work = "Obra", Types = "Tipos", Lines = "Linhas", Walls = "Paredes", Openings = "Vãos", Floors = "Pisos", Inserts = "Esquadrias";
    private const string Vertical = "Vertical", Horizontal = "Horizontal";
    private const string Version = "Versão do modelo", ProjectCode = "Código da obra", BaseLevel = "Nível de base", Phase = "Fase",
        Height = "Altura das paredes (mm)", OriginX = "Origem X (mm)", OriginY = "Origem Y (mm)",
        TotalWidth = "Largura total medida (mm)", TotalDepth = "Comprimento total medido (mm)";
    private static readonly string[] Fields = [Version, ProjectCode, BaseLevel, Phase, Height, OriginX, OriginY, TotalWidth, TotalDepth];
    private static readonly Dictionary<string, string[]> Titles = new(StringComparer.Ordinal)
    {
        [Work] = ["Campo", "Valor", "Explicação"],
        [Types] = ["Tipo de parede", "Espessura (mm)"],
        [Lines] = ["Direção", "Linha", "Tipo de parede", "A partir da linha", "Vão livre (mm)"],
        [Walls] = ["Parede", "Fica na linha", "Começa na linha", "Termina na linha"],
        [Openings] = ["Vão", "Parede", "A partir da linha", "Distância livre (mm)", "Largura (mm)", "Altura (mm)", "Peitoril (mm)"],
        [Floors] = ["Piso", "Tipo de piso", "Espessura (mm)", "Contorno", "Topo em relação ao nível (mm)"],
        [Inserts] = ["Vão", "Família", "Tipo"]
    };

    public static WallPlanConfiguration Parse(Stream file)
    {
        var sheets = SpreadsheetReader.Read(file, Titles.Keys);
        var problems = new List<string>();
        foreach (var name in Titles.Keys) CheckTitles(name, sheets.GetValueOrDefault(name), problems);
        ThrowIfAny(problems);

        var work = ReadFields(sheets[Work], problems);
        ThrowIfAny(problems);
        CheckVersion(work[Version].Number(true), problems);
        ThrowIfAny(problems);

        var configuration = ReadConfiguration(sheets, work, problems);
        foreach (var sheet in sheets.Values) CheckNotesBesideTheTable(sheet, problems);
        ThrowIfAny(problems);
        configuration.ValidateStructure();
        return configuration;
    }

    private static WallPlanConfiguration ReadConfiguration(IReadOnlyDictionary<string, SpreadsheetSheet> sheets, Dictionary<string, CellReader> work, List<string> problems)
    {
        CellReader[][] RowsOf(string name) => ReadRows(sheets[name], problems);
        var origin = new WallPlanOrigin(work[OriginX].Number(true), work[OriginY].Number(true));
        var types = RowsOf(Types).Select(row => new WallPlanType(row[0].Text(true), row[1].Number(true))).ToArray();
        var lines = RowsOf(Lines).Select(ReadLine).ToArray();
        var walls = RowsOf(Walls).Select(row => new WallPlanWall(row[0].Text(true), row[1].Text(true), row[2].Text(true), row[3].Text(true))).ToArray();
        var openings = RowsOf(Openings).Select(row => new WallPlanOpening(row[0].Text(true), row[1].Text(true), row[2].Text(true),
            row[3].Number(true), row[4].Number(true), row[5].Number(true), row[6].Number(true))).ToArray();
        RequireRows(types, Types, problems);
        RequireRows(walls, Walls, problems);
        WallPlanLine[] LinesOf(string direction) => [.. lines.Where(line => line.Direction == direction).Select(line => line.Line)];
        foreach (var direction in new[] { Vertical, Horizontal })
            if (!lines.Any(line => line.Direction is null || line.Direction == direction)) problems.Add($"{Lines}: informe pelo menos uma linha {direction}.");

        return new(WallPlanConfiguration.SupportedVersion, work[ProjectCode].Text(true), origin, work[BaseLevel].Text(true), work[Phase].Text(true),
            work[Height].Number(true), types, LinesOf(Vertical), LinesOf(Horizontal), walls, openings,
            new(work[TotalWidth].Number(false), work[TotalDepth].Number(false)), ReadOptional(sheets.GetValueOrDefault(Floors), ReadFloor, problems),
            ReadOptional(sheets.GetValueOrDefault(Inserts), row => new InsertPlanItem(row[0].Text(true), row[1].Text(true), row[2].Text(true)), problems));
    }

    // Without rows the result is the same of a file without the sheet.
    private static T[]? ReadOptional<T>(SpreadsheetSheet? sheet, Func<CellReader[], T> read, List<string> problems) where T : class
    {
        var rows = sheet is null ? [] : ReadRows(sheet, problems);
        return rows.Length == 0 ? null : [.. rows.Select(read)];
    }

    private static FloorPlanItem ReadFloor(CellReader[] row)
    {
        var outline = row[3].Text(true);
        if (outline is not (null or FloorPlanItem.OuterFaceOfWalls)) row[3].Report($"use {FloorPlanItem.OuterFaceOfWalls}");
        return new(row[0].Text(true), row[1].Text(true), row[2].Number(true), outline, row[4].Number(true));
    }

    private static (string? Direction, WallPlanLine Line) ReadLine(CellReader[] row)
    {
        var direction = row[0].Text(true);
        if (direction is not (null or Vertical or Horizontal)) row[0].Report($"use {Vertical} ou {Horizontal}");
        // Only the first line of each direction leaves both empty.
        bool isReferenced = row[3].HasContent || row[4].HasContent;
        return (direction, new(row[1].Text(true), row[2].Text(true), row[3].Text(isReferenced), row[4].Number(isReferenced)));
    }

    private static void CheckTitles(string name, SpreadsheetSheet? sheet, List<string> problems)
    {
        if (name is Floors or Inserts && (sheet is null || sheet.Cells.Count == 0)) return;
        if (sheet is null)
        {
            problems.Add($"A aba {name} não foi encontrada.");
            return;
        }
        var titles = Titles[name];
        for (int column = 1; column <= titles.Length; column++)
            if (sheet.Find(1, column)?.Text != titles[column - 1]) problems.Add($"{sheet.AddressOf(1, column)}: o título deve ser \"{titles[column - 1]}\".");
    }

    // Content beside the table would be silently ignored.
    private static void CheckNotesBesideTheTable(SpreadsheetSheet sheet, List<string> problems)
    {
        foreach (var (row, column) in sheet.Cells.Keys.Where(position => position.Column > Titles[sheet.Name].Length).Order())
            problems.Add($"{sheet.AddressOf(row, column)}: há conteúdo fora das colunas do modelo. Use outra aba para anotações.");
    }

    private static Dictionary<string, CellReader> ReadFields(SpreadsheetSheet sheet, List<string> problems)
    {
        var found = new Dictionary<string, CellReader>(StringComparer.Ordinal);
        foreach (int row in sheet.FilledRows.Where(row => row > 1))
        {
            var name = sheet.Find(row, 1)?.Text ?? "";
            if (!Fields.Contains(name)) problems.Add($"{sheet.AddressOf(row, 1)}: campo desconhecido.");
            else if (!found.TryAdd(name, new(sheet, row, 2, problems))) problems.Add($"{sheet.AddressOf(row, 1)}: o campo {name} está repetido.");
        }
        problems.AddRange(Fields.Where(field => !found.ContainsKey(field)).Select(field => $"{Work}: falta o campo {field}."));
        return found;
    }

    private static CellReader[][] ReadRows(SpreadsheetSheet sheet, List<string> problems) =>
        [.. sheet.FilledRows.Where(row => row > 1).Select(row => Titles[sheet.Name].Select((_, index) => new CellReader(sheet, row, index + 1, problems)).ToArray())];

    private static void CheckVersion(double? version, List<string> problems)
    {
        if (version is not null && version != WallPlanConfiguration.SupportedVersion)
            problems.Add($"A versão do modelo deve ser {WallPlanConfiguration.SupportedVersion}. Use o modelo que acompanha esta versão do plugin.");
    }

    private static void RequireRows<T>(T[] items, string sheet, List<string> problems)
    {
        if (items.Length == 0) problems.Add($"{sheet}: preencha pelo menos uma linha.");
    }

    private static void ThrowIfAny(List<string> problems)
    {
        if (problems.Count == 0) return;
        var listed = problems.Take(WallPlanSummary.MaximumListed).Select(problem => $"• {problem}");
        var rest = problems.Count > WallPlanSummary.MaximumListed ? $"\nMais {problems.Count - WallPlanSummary.MaximumListed} não listados." : "";
        throw new InvalidOperationException($"Corrija a planilha ({problems.Count}):\n{string.Join("\n", listed)}{rest}");
    }

    /// <summary>One cell and where to report what is wrong with it.</summary>
    private sealed class CellReader(SpreadsheetSheet sheet, int row, int column, List<string> problems)
    {
        private const double LargestExactInteger = 9_007_199_254_740_991;
        private readonly SpreadsheetCell? _cell = sheet.Find(row, column);

        internal bool HasContent => _cell is not null;

        internal void Report(string problem) => problems.Add($"{sheet.AddressOf(row, column)}: {problem}.");

        internal double? Number(bool isRequired)
        {
            if (IsMissingOrBroken(isRequired)) return null;
            if (_cell!.Kind == SpreadsheetCellKind.Number) return _cell.Number;
            // "2.860" may be 2860 or 2,86: the file does not say, so nothing is guessed.
            Report(_cell.Kind == SpreadsheetCellKind.Text ? $"\"{_cell.Text}\" está como texto. Digite só o número, sem ponto de milhar e sem unidade" : "digite um número");
            return null;
        }

        internal string? Text(bool isRequired)
        {
            if (IsMissingOrBroken(isRequired)) return null;
            if (_cell!.Kind == SpreadsheetCellKind.Text) return _cell.Text;
            if (_cell.Kind == SpreadsheetCellKind.Number && double.IsInteger(_cell.Number) && Math.Abs(_cell.Number) <= LargestExactInteger)
                return ((long)_cell.Number).ToString(System.Globalization.CultureInfo.InvariantCulture);
            Report("digite um texto ou um número inteiro");
            return null;
        }

        private bool IsMissingOrBroken(bool isRequired)
        {
            if (_cell is null && isRequired) Report("falta informar");
            else if (_cell?.Kind == SpreadsheetCellKind.FormulaError) Report($"a fórmula tem erro ({_cell.Text})");
            else if (_cell?.Kind == SpreadsheetCellKind.FormulaWithoutResult) Report("a fórmula está sem resultado. Abra no Excel e salve novamente");
            else return _cell is null;
            return true;
        }
    }
}

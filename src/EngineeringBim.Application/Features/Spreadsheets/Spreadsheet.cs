using System.Globalization;

namespace EngineeringBim.Application.Features.Spreadsheets;

public enum SpreadsheetCellKind { Number, Text, Boolean, FormulaError, FormulaWithoutResult }

/// <summary>Cell with content. Empty cells and cells with blank text are not kept.</summary>
public sealed record SpreadsheetCell(SpreadsheetCellKind Kind, double Number = 0, string Text = "");

/// <summary>Rows and columns start at 1, as in Excel.</summary>
public sealed record SpreadsheetSheet(string Name, IReadOnlyDictionary<(int Row, int Column), SpreadsheetCell> Cells)
{
    public IEnumerable<int> FilledRows => Cells.Keys.Select(position => position.Row).Distinct().Order();

    public SpreadsheetCell? Find(int row, int column) => Cells.GetValueOrDefault((row, column));

    public string AddressOf(int row, int column) => $"{Name}!{ColumnName(column)}{row.ToString(CultureInfo.InvariantCulture)}";

    private static string ColumnName(int column)
    {
        var name = "";
        for (; column > 0; column = (column - 1) / 26) name = (char)('A' + (column - 1) % 26) + name;
        return name;
    }
}

using EngineeringBim.Application.Features.WallPlanning;

namespace EngineeringBim.Application.Features.FloorPlanning;

/// <summary>
/// Plan divided by the faces of the walls, with one empty cell all around. One floor has tens of walls: the grid has
/// about four cells per pair of walls, so a hundred walls need some forty thousand.
/// </summary>
internal sealed class WallGrid
{
    private sealed record Band(string Mark, bool IsVertical, int Left, int Bottom, int Right, int Top);

    private readonly double[] _x, _y;
    private readonly bool[,] _vertical, _horizontal, _outside;
    private readonly Band[] _bands;

    internal WallGrid(IReadOnlyList<LayoutWall> walls)
    {
        var areas = walls.Select(wall => WallPlanDrawing.FootprintOf(wall, walls)).ToArray();
        _x = Merge(areas.SelectMany(area => new[] { area.Left, area.Right }));
        _y = Merge(areas.SelectMany(area => new[] { area.Bottom, area.Top }));
        _bands = [.. walls.Zip(areas, (wall, area) => new Band(wall.Mark, WallPlanDrawing.IsVertical(wall),
            FirstCell(_x, area.Left), FirstCell(_y, area.Bottom), FirstCell(_x, area.Right), FirstCell(_y, area.Top)))];
        (_vertical, _horizontal) = (new bool[Columns, Rows], new bool[Columns, Rows]);
        foreach (var band in _bands)
            for (int column = band.Left; column < band.Right; column++)
                for (int row = band.Bottom; row < band.Top; row++) (band.IsVertical ? _vertical : _horizontal)[column, row] = true;
        _outside = new bool[Columns, Rows];
        Fill(0, 0, _outside, (column, row) => !IsWall(column, row));
    }

    private int Columns => _x.Length + 1;
    private int Rows => _y.Length + 1;

    internal int CountEnclosedSpaces() => CountGroups(IsEnclosed);

    internal int CountBlocks() => CountGroups((column, row) => !_outside[column, row]);

    /// <summary>Walls with a stretch that has the outside on both faces.</summary>
    internal string[] FindLooseWalls() => [.. _bands.Where(IsLoose).Select(band => band.Mark)];

    /// <summary>
    /// Requires a single block. Each corner then starts one edge only: two parts that touch at a corner would close a
    /// space between them, and that space already counts as enclosed.
    /// </summary>
    internal IReadOnlyList<PlanPoint> TraceOutline()
    {
        var next = new Dictionary<(int X, int Y), (int X, int Y)>();
        for (int column = 1; column < Columns - 1; column++)
            for (int row = 1; row < Rows - 1; row++)
            {
                if (_outside[column, row]) continue;
                // Corner i of the grid is the start of cell i + 1. The house stays on the left of each edge.
                var (left, bottom, right, top) = (column - 1, row - 1, column, row);
                if (_outside[column, row - 1]) next.Add((left, bottom), (right, bottom));
                if (_outside[column + 1, row]) next.Add((right, bottom), (right, top));
                if (_outside[column, row + 1]) next.Add((right, top), (left, top));
                if (_outside[column - 1, row]) next.Add((left, top), (left, bottom));
            }
        var start = next.Keys.OrderBy(corner => corner.Y).ThenBy(corner => corner.X).First();
        var path = new List<(int X, int Y)>();
        for (var corner = start; path.Count == 0 || corner != start; corner = next[corner]) path.Add(corner);
        return [.. path.Where((corner, index) => IsTurn(path[(index + path.Count - 1) % path.Count], corner, next[corner]))
            .Select(corner => new PlanPoint(_x[corner.X], _y[corner.Y]))];
    }

    private static bool IsTurn((int X, int Y) before, (int X, int Y) corner, (int X, int Y) after) =>
        (before.X == corner.X) != (corner.X == after.X);

    private bool IsWall(int column, int row) => _vertical[column, row] || _horizontal[column, row];
    private bool IsEnclosed(int column, int row) => !IsWall(column, row) && !_outside[column, row];

    private bool IsLoose(Band band)
    {
        var (start, end) = band.IsVertical ? (band.Bottom, band.Top) : (band.Left, band.Right);
        return Enumerable.Range(start, end - start).Any(slice => !IsCrossed(band, slice)
            && !FacesEnclosedSpace(band, slice, -1) && !FacesEnclosedSpace(band, slice, 1));
    }

    private bool IsCrossed(Band band, int slice)
    {
        var (near, far) = band.IsVertical ? (band.Left, band.Right) : (band.Bottom, band.Top);
        return Enumerable.Range(near, far - near).Any(cell => band.IsVertical ? _horizontal[cell, slice] : _vertical[slice, cell]);
    }

    // Walls side by side are crossed until the first free cell.
    private bool FacesEnclosedSpace(Band band, int slice, int step)
    {
        int cell = band.IsVertical ? (step < 0 ? band.Left : band.Right - 1) : (step < 0 ? band.Bottom : band.Top - 1);
        while (IsWall(band.IsVertical ? cell : slice, band.IsVertical ? slice : cell)) cell += step;
        return IsEnclosed(band.IsVertical ? cell : slice, band.IsVertical ? slice : cell);
    }

    private int CountGroups(Func<int, int, bool> belongs)
    {
        var visited = new bool[Columns, Rows];
        int groups = 0;
        for (int column = 0; column < Columns; column++)
            for (int row = 0; row < Rows; row++)
                if (!visited[column, row] && belongs(column, row))
                {
                    Fill(column, row, visited, belongs);
                    groups++;
                }
        return groups;
    }

    private void Fill(int column, int row, bool[,] visited, Func<int, int, bool> belongs)
    {
        var pending = new Stack<(int Column, int Row)>([(column, row)]);
        while (pending.TryPop(out var cell))
        {
            if (cell.Column < 0 || cell.Row < 0 || cell.Column >= Columns || cell.Row >= Rows
                || visited[cell.Column, cell.Row] || !belongs(cell.Column, cell.Row)) continue;
            visited[cell.Column, cell.Row] = true;
            pending.Push((cell.Column + 1, cell.Row));
            pending.Push((cell.Column - 1, cell.Row));
            pending.Push((cell.Column, cell.Row + 1));
            pending.Push((cell.Column, cell.Row - 1));
        }
    }

    // Faces closer than the tolerance become one: Revit refuses edges that short.
    private static double[] Merge(IEnumerable<double> faces)
    {
        var merged = new List<double>();
        foreach (var face in faces.Order())
            if (merged.Count == 0 || face - merged[^1] > WallLayoutResolver.ToleranceMillimeters) merged.Add(face);
        return [.. merged];
    }

    // Cell 0 is the empty border, so the cell that starts at face i is i + 1.
    private static int FirstCell(double[] faces, double face)
    {
        int index = Array.BinarySearch(faces, face);
        return index >= 0 ? index + 1 : ~index;
    }
}

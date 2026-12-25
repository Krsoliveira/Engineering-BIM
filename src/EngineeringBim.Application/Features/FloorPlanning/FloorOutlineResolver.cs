using EngineeringBim.Application.Features.WallPlanning;

namespace EngineeringBim.Application.Features.FloorPlanning;

/// <summary>ADR-032: finds the outer face of the walls. Openings do not open the outline.</summary>
public static class FloorOutlineResolver
{
    public static FloorOutlineResult Resolve(WallLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        var grid = new WallGrid(layout.Walls);
        int spaces = grid.CountEnclosedSpaces();
        if (spaces == 0) return Refuse("as paredes não fecham nenhum espaço. Confira se falta uma parede");

        var problems = new List<string>();
        var loose = grid.FindLooseWalls();
        if (loose.Length > 0)
            problems.Add(Describe($"há trecho de parede sem espaço fechado ao lado: {string.Join(", ", loose)}. Confira se falta uma parede"));
        int blocks = grid.CountBlocks();
        if (blocks > 1) problems.Add(Describe($"as paredes formam {blocks} blocos separados"));
        return problems.Count > 0 ? new(null, problems) : new(new(grid.TraceOutline(), spaces), []);
    }

    private static FloorOutlineResult Refuse(string reason) => new(null, [Describe(reason)]);
    private static string Describe(string reason) => $"Contorno dos pisos: {reason}.";
}

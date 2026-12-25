using EngineeringBim.Application.Features.FloorPlanning;
using EngineeringBim.Application.Features.WallPlanning;

namespace EngineeringBim.Application.Tests;

// 42 m² reference house: nine 90 mm walls and ten openings, described only by clear distances.
internal static class WallPlanSamples
{
    internal const string Block = "Bloco 90 mm";
    internal static readonly FloorPlanItem Slab = new("L1", "Laje 100 mm", 100, FloorPlanItem.OuterFaceOfWalls, -30);
    internal static readonly FloorPlanItem Screed = new("L2", "Contrapiso 30 mm", 30, FloorPlanItem.OuterFaceOfWalls, 0);

    internal static WallPlanConfiguration House() => new(1, "CASA-42", new(0, 0), "Térreo", "Construção nova", 2600, [new(Block, 90)],
        [new("A", Block), new("B", Block, "A", 1910), new("C", Block, "A", 2860), new("D", Block, "C", 2860)],
        [new("1", Block), new("2", Block, "1", 3160), new("3", Block, "2", 1100), new("4", Block, "3", 2370)],
        [new("C1", "4", "A", "D"), new("C2", "1", "A", "D"), new("C3", "A", "1", "4"), new("C4", "D", "1", "4"), new("C5", "C", "1", "4"),
         new("C6", "2", "C", "D"), new("C7", "3", "A", "B"), new("C8", "2", "A", "B"), new("C9", "B", "2", "3")],
        [new("J2", "C1", "A", 895, 1000, 1200, 1200), new("P1a", "C2", "A", 30, 800, 2100, 0), new("J1a", "C2", "A", 1110, 1400, 1400, 1000),
         new("J1b", "C2", "C", 750, 1400, 1400, 1000), new("P1b", "C3", "3", 1510, 800, 2100, 0), new("J3", "C3", "2", 250, 600, 800, 1600),
         new("J1c", "C4", "2", 857, 1400, 1400, 1000), new("P2a", "C5", "2", 35, 700, 2100, 0), new("P2b", "C5", "1", 2450, 700, 2100, 0),
         new("P3", "C9", "2", 70, 600, 2100, 0)],
        new(5990, 6990));

    // One 3 x 2 m room with walls of two thicknesses.
    internal static WallPlanConfiguration Room() => new(1, "SALA", new(1000, 500), "Térreo", "Construção nova", 2800, [new("Grossa", 200), new("Fina", 100)],
        [new("A", "Grossa"), new("B", "Fina", "A", 3000)], [new("1", "Grossa"), new("2", "Fina", "1", 2000)],
        [new("P1", "1", "A", "B"), new("P2", "2", "A", "B"), new("P3", "A", "1", "2"), new("P4", "B", "1", "2")]);
}

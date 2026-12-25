using EngineeringBim.Application.Features.WallPlanning;

namespace EngineeringBim.Application.Features.FloorPlanning;

/// <summary>Collects every problem of the floors, so the user can fix the file at once.</summary>
internal static class FloorPlanValidator
{
    internal static IReadOnlyList<string> FindProblems(IReadOnlyList<FloorPlanItem> floors)
    {
        var problems = new List<string>();
        WallLayoutResolver.CheckUnique(floors.Select(floor => floor.Mark), "Piso", problems);
        foreach (var floor in floors) CheckFields(floor, problems);
        if (problems.Count > 0) return problems;

        CheckTypeThicknesses(floors, problems);
        CheckOverlaps(floors, problems);
        return problems;
    }

    private static void CheckFields(FloorPlanItem floor, List<string> problems)
    {
        void Report(string problem) => problems.Add($"Piso {floor.Mark}: {problem}.");
        if (WallLayoutResolver.IsInvalidName(floor.FloorType)) Report("informe o tipo de piso");
        else if (WallLayoutResolver.HasCharactersRefusedByRevit(floor.FloorType)) Report("o nome do tipo tem caracteres que o Revit não aceita");
        if (!WallLayoutResolver.IsPositive(floor.ThicknessMillimeters)) Report("informe a espessura, maior que zero");
        if (floor.Outline != FloorPlanItem.OuterFaceOfWalls) Report($"o contorno deve ser {FloorPlanItem.OuterFaceOfWalls}");
        if (!WallLayoutResolver.IsFinite(floor.TopOffsetMillimeters)) Report("informe o topo em relação ao nível");
        else if (floor.TopOffsetMillimeters > 0) Report("o topo não pode ficar acima do nível, porque o piso entraria nas paredes");
    }

    private static void CheckTypeThicknesses(IReadOnlyList<FloorPlanItem> floors, List<string> problems)
    {
        foreach (var type in floors.GroupBy(floor => floor.FloorType, StringComparer.OrdinalIgnoreCase))
            if (type.Any(floor => Math.Abs(floor.ThicknessMillimeters!.Value - type.First().ThicknessMillimeters!.Value) > WallPlanPreview.ThicknessToleranceMillimeters))
                problems.Add($"Tipo de piso {type.Key}: há mais de uma espessura no arquivo.");
    }

    // They all have the same outline, so only the heights matter. Sorted from the top, neighbours are enough.
    private static void CheckOverlaps(IReadOnlyList<FloorPlanItem> floors, List<string> problems)
    {
        var sorted = floors.OrderByDescending(floor => floor.TopOffsetMillimeters).ToArray();
        var lowest = sorted.FirstOrDefault();
        foreach (var floor in sorted.Skip(1))
        {
            if (floor.TopOffsetMillimeters - BottomOf(lowest!) > WallPlanPreview.ToleranceMillimeters)
                problems.Add($"Pisos {lowest!.Mark} e {floor.Mark}: ocupam a mesma altura.");
            if (BottomOf(floor) < BottomOf(lowest!)) lowest = floor;
        }
    }

    private static double BottomOf(FloorPlanItem floor) => floor.TopOffsetMillimeters!.Value - floor.ThicknessMillimeters!.Value;
}

using Autodesk.Revit.DB;
using EngineeringBim.Application.Features.WallPlanning;
using EngineeringBim.Revit.FloorPlanning;
using EngineeringBim.Revit.InsertPlanning;
using EngineeringBim.Revit.ModelWriting;

namespace EngineeringBim.Revit.WallPlanning;

/// <summary>Reads what the wall plan is compared with. Lengths leave here in millimetres.</summary>
public static class RevitWallPlanReader
{
    public static WallPlanInventory Read(Document document, string? phaseName)
    {
        ArgumentNullException.ThrowIfNull(document);
        var phases = document.Phases.Cast<Phase>().ToArray();
        var phase = phases.FirstOrDefault(item => item.Name == phaseName);
        var levels = new FilteredElementCollector(document).OfClass(typeof(Level)).Cast<Level>().ToDictionary(level => level.Id);
        // Um tipo básico tem prioridade sobre outro de mesmo nome em outra família.
        var types = new FilteredElementCollector(document).OfClass(typeof(WallType)).Cast<WallType>()
            .Select(type => new ExistingWallType(type.Name, type.Kind == WallKind.Basic, ToMillimeters(type.Width)))
            .OrderByDescending(type => type.IsBasic).ToArray();
        var openings = new FilteredElementCollector(document).OfClass(typeof(Opening)).Cast<Opening>()
            .Where(opening => opening.Host is Wall && opening.IsRectBoundary).ToLookup(opening => opening.Host.Id);
        var schema = ManagedElementStorage.Walls.FindSchema();
        var walls = new FilteredElementCollector(document).OfClass(typeof(Wall)).Cast<Wall>()
            .Where(wall => !wall.IsStackedWallMember && wall.Location is LocationCurve { Curve: Line } && levels.ContainsKey(wall.LevelId))
            .Select(wall => ReadWall(document, wall, levels[wall.LevelId], openings[wall.Id], ManagedElementStorage.Walls.ReadKey(wall, schema), phase)).ToArray();
        return new([.. levels.Values.Select(level => new ExistingLevel(level.Name, ToMillimeters(level.ProjectElevation)))],
            [.. phases.Select(item => item.Name)], types, walls, ToMillimeters(CompoundStructure.GetMinimumLayerThickness()),
            RevitFloorPlanReader.Read(document, phase), RevitInsertPlanReader.Read(document, phase, walls));
    }

    private static ExistingWall ReadWall(Document document, Wall wall, Level level, IEnumerable<Opening> openings, string? key, Phase? phase)
    {
        var line = (Line)((LocationCurve)wall.Location).Curve;
        var (start, end) = InFileOrder(line.GetEndPoint(0), line.GetEndPoint(1));
        double baseElevation = level.ProjectElevation + ReadLength(wall, BuiltInParameter.WALL_BASE_OFFSET);
        var direction = (end - start).Normalize();
        return new(wall.Id.Value, key, wall.WallType.Name, document.GetElement(wall.CreatedPhaseId)?.Name ?? "", ToMillimeters(wall.Width),
            ToMillimeters(baseElevation), ToMillimeters(ReadLength(wall, BuiltInParameter.WALL_USER_HEIGHT_PARAM)),
            ToMillimeters(start.X), ToMillimeters(start.Y), ToMillimeters(end.X), ToMillimeters(end.Y),
            [.. openings.Select(opening => ReadOpening(opening, start, direction, baseElevation))], phase is not null && IsDemolished(wall, phase));
    }

    private static LayoutOpening ReadOpening(Opening opening, XYZ start, XYZ direction, double baseElevation)
    {
        var corners = opening.BoundaryRect;
        double first = (corners[0] - start).DotProduct(direction), second = (corners[1] - start).DotProduct(direction);
        double bottom = Math.Min(corners[0].Z, corners[1].Z), top = Math.Max(corners[0].Z, corners[1].Z);
        return new("", ToMillimeters(Math.Min(first, second)), ToMillimeters(Math.Abs(second - first)),
            ToMillimeters(top - bottom), ToMillimeters(bottom - baseElevation));
    }

    // O arquivo descreve cada parede do menor X e Y para o maior. A tolerância evita trocar as pontas por ruído numérico.
    private static (XYZ Start, XYZ End) InFileOrder(XYZ first, XYZ second)
    {
        double tolerance = ToInternal(WallPlanPreview.ToleranceMillimeters);
        bool isReversed = Math.Abs(first.X - second.X) > tolerance ? first.X > second.X : first.Y > second.Y;
        return isReversed ? (second, first) : (first, second);
    }

    internal static bool IsDemolished(Element element, Phase phase) =>
        element.GetPhaseStatus(phase.Id) is ElementOnPhaseStatus.Demolished or ElementOnPhaseStatus.Past or ElementOnPhaseStatus.Temporary;

    private static double ReadLength(Wall wall, BuiltInParameter parameter) => wall.get_Parameter(parameter)?.AsDouble()
        ?? throw new InvalidOperationException($"A parede {wall.Id.Value} não informa {LabelUtils.GetLabelFor(parameter)}.");

    internal static double ToInternal(double millimeters) => UnitUtils.ConvertToInternalUnits(millimeters, UnitTypeId.Millimeters);
    internal static double ToMillimeters(double length) => UnitUtils.ConvertFromInternalUnits(length, UnitTypeId.Millimeters);
}

using Autodesk.Revit.DB;
using EngineeringBim.Application.Features.ProjectProfiles;

namespace EngineeringBim.Revit.Readers;

/// <summary>Reads what the project profile is compared with. Lengths leave here in millimetres.</summary>
public static class RevitProfileModelReader
{
    public static IReadOnlyList<ProfileModelLevel> Read(Document document)
    {
        ArgumentNullException.ThrowIfNull(document);
        var levels = new FilteredElementCollector(document).OfClass(typeof(Level)).Cast<Level>().ToArray();
        // Elemento demolido em qualquer fase não representa a obra pronta.
        var walls = new FilteredElementCollector(document).OfClass(typeof(Wall)).Cast<Wall>()
            .Where(wall => !wall.IsStackedWallMember && IsKept(wall)).ToLookup(wall => wall.LevelId.Value);
        var floors = new FilteredElementCollector(document).OfClass(typeof(Floor)).Cast<Floor>()
            .Where(IsKept).ToLookup(floor => floor.LevelId.Value);

        return [.. levels.Select(level => new ProfileModelLevel(
            level.Name,
            ToMillimeters(level.ProjectElevation),
            [.. walls[level.Id.Value].Select(wall => ToMillimeters(level.ProjectElevation
                + ReadLength(wall, BuiltInParameter.WALL_BASE_OFFSET) + ReadLength(wall, BuiltInParameter.WALL_USER_HEIGHT_PARAM)))],
            [.. floors[level.Id.Value].Select(floor => floor.get_BoundingBox(null)).OfType<BoundingBoxXYZ>()
                .Select(box => ToMillimeters(box.Max.Z))]))];
    }

    private static bool IsKept(Element element) => element.DemolishedPhaseId == ElementId.InvalidElementId;

    private static double ReadLength(Wall wall, BuiltInParameter parameter) => wall.get_Parameter(parameter)?.AsDouble()
        ?? throw new InvalidOperationException($"A parede {wall.Id.Value} não informa {LabelUtils.GetLabelFor(parameter)}.");

    private static double ToMillimeters(double value) => UnitUtils.ConvertFromInternalUnits(value, UnitTypeId.Millimeters);
}

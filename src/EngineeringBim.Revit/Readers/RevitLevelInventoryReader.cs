using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using EngineeringBim.Application.Features.LevelInventory;

namespace EngineeringBim.Revit.Readers;

public sealed class RevitLevelInventoryReader(UIApplication application) : ILevelInventoryReader
{
    public LevelInventory? Read()
    {
        var document = application.ActiveUIDocument?.Document;
        if (document is null || !document.IsValidObject || document.IsFamilyDocument) return null;

        var levels = new FilteredElementCollector(document).OfClass(typeof(Level)).Cast<Level>().ToArray();
        var plans = new FilteredElementCollector(document).OfClass(typeof(ViewPlan)).Cast<ViewPlan>()
            .Where(view => !view.IsTemplate && view.GenLevel is not null)
            .ToLookup(view => view.GenLevel.Id.Value);
        var elements = new FilteredElementCollector(document).WhereElementIsNotElementType()
            .ToElements().ToLookup(element => element.LevelId.Value);
        var walls = new FilteredElementCollector(document).OfClass(typeof(Wall)).Cast<Wall>().ToArray();
        var wallBases = walls.ToLookup(wall => ConstraintId(wall, BuiltInParameter.WALL_BASE_CONSTRAINT));
        var wallTops = walls.ToLookup(wall => ConstraintId(wall, BuiltInParameter.WALL_HEIGHT_TYPE));

        var result = levels.Select(level => new LevelInfo(
            level.Id.Value,
            level.Name,
            ToMillimeters(level.Elevation),
            ToMillimeters(level.ProjectElevation),
            plans[level.Id.Value].OrderBy(view => view.ViewType).ThenBy(view => view.Name)
                .Select(view => new LevelPlan(view.Name, view.ViewType.ToString())).ToArray(),
            elements[level.Id.Value].Count(),
            wallBases[level.Id.Value].Count(),
            wallTops[level.Id.Value].Count())).ToArray();

        return new LevelInventory(document.Title, result);
    }

    private static long ConstraintId(Wall wall, BuiltInParameter parameter) =>
        wall.get_Parameter(parameter)?.AsElementId().Value ?? ElementId.InvalidElementId.Value;

    private static double ToMillimeters(double value) =>
        UnitUtils.ConvertFromInternalUnits(value, UnitTypeId.Millimeters);
}
using Autodesk.Revit.DB;
using EngineeringBim.Application.Features.InsertPlanning;
using EngineeringBim.Application.Features.WallPlanning;
using EngineeringBim.Revit.ModelWriting;
using EngineeringBim.Revit.WallPlanning;

namespace EngineeringBim.Revit.InsertPlanning;

/// <summary>Reads the doors and windows that the plan is compared with. Lengths leave here in millimetres.</summary>
internal static class RevitInsertPlanReader
{
    private static readonly BuiltInParameter[] Widths = [BuiltInParameter.DOOR_WIDTH, BuiltInParameter.WINDOW_WIDTH, BuiltInParameter.FAMILY_WIDTH_PARAM];
    private static readonly BuiltInParameter[] Heights = [BuiltInParameter.DOOR_HEIGHT, BuiltInParameter.WINDOW_HEIGHT, BuiltInParameter.FAMILY_HEIGHT_PARAM];

    internal static InsertPlanInventory Read(Document document, Phase? phase, IReadOnlyList<ExistingWall> walls)
    {
        var schema = ManagedElementStorage.Inserts.FindSchema();
        var byId = walls.ToDictionary(wall => wall.Id);
        return new([.. Types(document).Select(ReadType)],
            [.. DoorsAndWindows(document).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>()
                .Where(insert => insert.Host is Wall && insert.SuperComponent is null)
                .Select(insert => ReadInsert(document, insert, byId.GetValueOrDefault(insert.Host.Id.Value), ManagedElementStorage.Inserts.ReadKey(insert, schema), phase))]);
    }

    internal static IEnumerable<FamilySymbol> Types(Document document) =>
        DoorsAndWindows(document).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>();

    private static FilteredElementCollector DoorsAndWindows(Document document) => new FilteredElementCollector(document)
        .WherePasses(new ElementMulticategoryFilter([BuiltInCategory.OST_Doors, BuiltInCategory.OST_Windows]));

    private static ExistingInsertType ReadType(FamilySymbol type) => new(type.FamilyName, type.Name,
        type.Category.BuiltInCategory == BuiltInCategory.OST_Doors,
        type.Family.FamilyPlacementType == FamilyPlacementType.OneLevelBasedHosted && !type.Family.IsInPlace,
        ReadSize(type, Widths), ReadSize(type, Heights));

    private static ExistingInsert ReadInsert(Document document, FamilyInstance insert, ExistingWall? wall, string? key, Phase? phase) =>
        new(insert.Id.Value, key, insert.Host.Id.Value, insert.Symbol.FamilyName, insert.Symbol.Name, document.GetElement(insert.CreatedPhaseId)?.Name ?? "",
            wall is null ? null : ReadPlace(document, insert, wall), phase is not null && RevitWallPlanReader.IsDemolished(insert, phase));

    private static LayoutOpening? ReadPlace(Document document, FamilyInstance insert, ExistingWall wall)
    {
        double length = Math.Sqrt(Math.Pow(wall.EndX - wall.StartX, 2) + Math.Pow(wall.EndY - wall.StartY, 2));
        double Along(XYZ point) => ((RevitWallPlanReader.ToMillimeters(point.X) - wall.StartX) * (wall.EndX - wall.StartX)
            + (RevitWallPlanReader.ToMillimeters(point.Y) - wall.StartY) * (wall.EndY - wall.StartY)) / length;

        if (insert.Location is LocationPoint { Point: var point } && ReadSize(insert, Widths) is double width && ReadSize(insert, Heights) is double height)
            return new("", Along(point) - width / 2, width, height, ReadSillElevation(document, insert, point) - wall.BaseElevationMillimeters);

        // Sem medidas ou ponto de inserção, a caixa que envolve o elemento ainda mostra que o lugar está ocupado.
        if (insert.get_BoundingBox(null) is not { } box) return null;
        double[] ends = [Along(box.Min), Along(box.Max), Along(new XYZ(box.Min.X, box.Max.Y, 0)), Along(new XYZ(box.Max.X, box.Min.Y, 0))];
        double bottom = RevitWallPlanReader.ToMillimeters(box.Min.Z), top = RevitWallPlanReader.ToMillimeters(box.Max.Z);
        return new("", ends.Min(), ends.Max() - ends.Min(), top - bottom, bottom - wall.BaseElevationMillimeters);
    }

    // O peitoril é medido a partir do nível da própria porta ou janela, que pode não ser o nível da parede.
    private static double ReadSillElevation(Document document, FamilyInstance insert, XYZ point) =>
        RevitWallPlanReader.ToMillimeters(insert.get_Parameter(BuiltInParameter.INSTANCE_SILL_HEIGHT_PARAM) is { HasValue: true } sill && document.GetElement(insert.LevelId) is Level level
            ? level.ProjectElevation + sill.AsDouble() : point.Z);

    // A medida pode ser do tipo ou de cada elemento. Só a do tipo permite conferir antes de criar.
    private static double? ReadSize(FamilyInstance insert, BuiltInParameter[] parameters) =>
        ReadSize((Element)insert, parameters) ?? ReadSize((Element)insert.Symbol, parameters);

    private static double? ReadSize(Element element, BuiltInParameter[] parameters) => parameters
        .Select(parameter => element.get_Parameter(parameter)).Where(parameter => parameter is { HasValue: true, StorageType: StorageType.Double })
        .Select(parameter => RevitWallPlanReader.ToMillimeters(parameter!.AsDouble())).Where(size => size > 0).Select(size => (double?)size).FirstOrDefault();
}

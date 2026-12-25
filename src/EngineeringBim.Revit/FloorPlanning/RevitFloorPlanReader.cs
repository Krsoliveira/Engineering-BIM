using Autodesk.Revit.DB;
using EngineeringBim.Application.Features.FloorPlanning;
using EngineeringBim.Application.Features.WallPlanning;
using EngineeringBim.Revit.ModelWriting;
using EngineeringBim.Revit.WallPlanning;

namespace EngineeringBim.Revit.FloorPlanning;

/// <summary>Reads the floors that the plan is compared with. Lengths leave here in millimetres.</summary>
internal static class RevitFloorPlanReader
{
    internal static FloorPlanInventory Read(Document document, Phase? phase)
    {
        var schema = ManagedElementStorage.Floors.FindSchema();
        return new([.. new FilteredElementCollector(document).OfClass(typeof(Autodesk.Revit.DB.FloorType)).Cast<Autodesk.Revit.DB.FloorType>()
            .Select(type => new ExistingFloorType(type.Name, type.IsFoundationSlab, RevitWallPlanReader.ToMillimeters(type.GetCompoundStructure()?.GetWidth() ?? 0)))
            .OrderBy(type => type.IsFoundation)],
            [.. new FilteredElementCollector(document).OfClass(typeof(Floor)).Cast<Floor>().Select(floor => ReadFloor(document, floor, ManagedElementStorage.Floors.ReadKey(floor, schema), phase)).OfType<ExistingFloor>()],
            RevitWallPlanReader.ToMillimeters(CompoundStructure.GetMinimumLayerThickness()));
    }

    // Piso sem caixa não tem geometria no modelo, então não ocupa lugar.
    private static ExistingFloor? ReadFloor(Document document, Floor floor, string? key, Phase? phase)
    {
        if (floor.get_BoundingBox(null) is not { } box) return null;
        double Millimeters(double value) => RevitWallPlanReader.ToMillimeters(value);
        return new(floor.Id.Value, key, floor.FloorType.Name, document.GetElement(floor.CreatedPhaseId)?.Name ?? "", Millimeters(box.Min.Z), Millimeters(box.Max.Z),
            new(Millimeters(box.Min.X), Millimeters(box.Min.Y), Millimeters(box.Max.X), Millimeters(box.Max.Y)),
            ReadCorners(document, floor), phase is not null && RevitWallPlanReader.IsDemolished(floor, phase));
    }

    // Só um contorno único, de linhas retas e sem furos descreve o piso pelos cantos.
    private static PlanPoint[]? ReadCorners(Document document, Floor floor)
    {
        if (document.GetElement(floor.SketchId) is not Sketch { Profile.Size: 1 } sketch || floor.FindInserts(true, true, true, true).Count > 0) return null;
        var edges = sketch.Profile.get_Item(0).Cast<Curve>().ToArray();
        return edges.All(edge => edge is Line)
            ? [.. edges.Select(edge => edge.GetEndPoint(0)).Select(point => new PlanPoint(RevitWallPlanReader.ToMillimeters(point.X), RevitWallPlanReader.ToMillimeters(point.Y)))]
            : null;
    }
}

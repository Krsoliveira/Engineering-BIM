using Autodesk.Revit.DB;
using View = Autodesk.Revit.DB.View;
using EngineeringBim.Application.Features.StoryViews;
using EngineeringBim.Revit.ModelWriting;

namespace EngineeringBim.Revit.StoryViews;

/// <summary>Reads what the requested views are compared with. Lengths leave here in millimetres.</summary>
public static class RevitStoryViewReader
{
    private const double ParallelTolerance = 1e-6;

    public static StoryViewInventory Read(Document document)
    {
        ArgumentNullException.ThrowIfNull(document);
        var schema = ManagedElementStorage.StoryViews.FindSchema();
        var levels = new FilteredElementCollector(document).OfClass(typeof(Level)).Cast<Level>()
            .Select(level => new StoryViewLevel(level.Name, ToMillimeters(level.ProjectElevation))).ToArray();
        var views = new FilteredElementCollector(document).OfClass(typeof(View)).Cast<View>()
            .Where(view => view.IsValidObject && !view.IsTemplate)
            .Select(view => ManagedElementStorage.StoryViews.ReadKey(view, schema) is { } key
                ? new ExistingStoryView(view.UniqueId, view.Name, key, ReadState(view))
                : new ExistingStoryView(view.UniqueId, view.Name)).ToArray();
        var types = Enum.GetValues<StoryViewKind>().Select(kind => (Kind: kind, Type: FindType(document, kind)))
            .Where(item => item.Type is not null).ToDictionary(item => item.Kind, item => item.Type!.Name);
        return new(levels, views, types, ReadWallLimits(document));
    }

    internal static ViewFamilyType? FindType(Document document, StoryViewKind kind)
    {
        var family = kind switch
        {
            StoryViewKind.FloorPlan => ViewFamily.FloorPlan,
            StoryViewKind.View3D => ViewFamily.ThreeDimensional,
            StoryViewKind.Section => ViewFamily.Section,
            _ => ViewFamily.Elevation
        };
        return new FilteredElementCollector(document).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>()
            .Where(type => type.ViewFamily == family).OrderBy(type => type.Id.Value).FirstOrDefault();
    }

    /// <summary>ViewDirection points to the viewer, so the view looks the opposite way. Null when it is not along X or Y.</summary>
    internal static LookDirection? ReadLook(View view)
    {
        var look = view.ViewDirection.Negate();
        if (look.IsAlmostEqualTo(XYZ.BasisX, ParallelTolerance)) return LookDirection.PositiveX;
        if (look.IsAlmostEqualTo(XYZ.BasisX.Negate(), ParallelTolerance)) return LookDirection.NegativeX;
        if (look.IsAlmostEqualTo(XYZ.BasisY, ParallelTolerance)) return LookDirection.PositiveY;
        return look.IsAlmostEqualTo(XYZ.BasisY.Negate(), ParallelTolerance) ? LookDirection.NegativeY : null;
    }

    private static StoryViewState ReadState(View view)
    {
        switch (view)
        {
            case ViewPlan { ViewType: ViewType.FloorPlan } plan:
                using (var range = plan.GetViewRange())
                    return new(StoryViewKind.FloorPlan, view.Scale, view.CropBoxActive, ReadLimits(view.CropBox), plan.GenLevel?.Name,
                        ReadHeight(plan, range, PlanViewPlane.CutPlane), ReadHeight(plan, range, PlanViewPlane.TopClipPlane));
            case View3D view3D:
                return new(StoryViewKind.View3D, view.Scale, view3D.IsSectionBoxActive, ReadLimits(view3D.GetSectionBox()));
            case ViewSection { ViewType: ViewType.Section or ViewType.Elevation }:
                var look = ReadLook(view);
                return new(view.ViewType == ViewType.Section ? StoryViewKind.Section : StoryViewKind.Elevation, view.Scale, view.CropBoxActive,
                    ReadViewDepth(view, look, ReadLimits(view.CropBox)), Look: look);
            default:
                return new(null, 0, false, ReadLimits(view.CropBox));
        }
    }

    // A altura só é comparável quando o plano está preso ao nível da própria planta.
    private static double? ReadHeight(ViewPlan plan, PlanViewRange range, PlanViewPlane plane) =>
        range.GetLevelId(plane) == plan.GenLevel?.Id ? ToMillimeters(range.GetOffset(plane)) : null;

    // O recorte dá a largura e a altura. O plano e a profundidade vêm da origem da vista e do deslocamento do recorte distante.
    private static ModelBox ReadViewDepth(View view, LookDirection? look, ModelBox crop)
    {
        double depth = ToMillimeters(view.get_Parameter(BuiltInParameter.VIEWER_BOUND_OFFSET_FAR)?.AsDouble() ?? double.NaN);
        double x = ToMillimeters(view.Origin.X), y = ToMillimeters(view.Origin.Y);
        return look switch
        {
            LookDirection.PositiveX => crop with { MinX = x, MaxX = x + depth },
            LookDirection.NegativeX => crop with { MinX = x - depth, MaxX = x },
            LookDirection.PositiveY => crop with { MinY = y, MaxY = y + depth },
            LookDirection.NegativeY => crop with { MinY = y - depth, MaxY = y },
            _ => crop
        };
    }

    private static ModelBox? ReadWallLimits(Document document)
    {
        var boxes = new FilteredElementCollector(document).OfClass(typeof(Wall)).Cast<Wall>()
            .Select(wall => wall.get_BoundingBox(null)).Where(box => box is not null).Select(ReadLimits).ToArray();
        return boxes.Length == 0 ? null : new(boxes.Min(box => box.MinX), boxes.Min(box => box.MinY), boxes.Min(box => box.MinZ),
            boxes.Max(box => box.MaxX), boxes.Max(box => box.MaxY), boxes.Max(box => box.MaxZ));
    }

    private static ModelBox ReadLimits(BoundingBoxXYZ box)
    {
        XYZ[] corners = [.. from x in new[] { box.Min.X, box.Max.X } from y in new[] { box.Min.Y, box.Max.Y } from z in new[] { box.Min.Z, box.Max.Z }
            select box.Transform.OfPoint(new XYZ(x, y, z))];
        return new(ToMillimeters(corners.Min(point => point.X)), ToMillimeters(corners.Min(point => point.Y)), ToMillimeters(corners.Min(point => point.Z)),
            ToMillimeters(corners.Max(point => point.X)), ToMillimeters(corners.Max(point => point.Y)), ToMillimeters(corners.Max(point => point.Z)));
    }

    internal static double ToInternal(double millimeters) => UnitUtils.ConvertToInternalUnits(millimeters, UnitTypeId.Millimeters);
    private static double ToMillimeters(double value) => UnitUtils.ConvertFromInternalUnits(value, UnitTypeId.Millimeters);
}

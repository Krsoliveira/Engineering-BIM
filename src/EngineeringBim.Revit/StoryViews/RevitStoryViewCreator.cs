using Autodesk.Revit.DB;
using View = Autodesk.Revit.DB.View;
using EngineeringBim.Application.Features.StoryViews;

namespace EngineeringBim.Revit.StoryViews;

/// <summary>Creates one view. The caller owns the transaction.</summary>
internal static class RevitStoryViewCreator
{
    internal static View Create(Document document, PlannedStoryView planned, ElementId typeId, ElementId? floorPlanId)
    {
        View view = planned.Kind switch
        {
            StoryViewKind.FloorPlan => ViewPlan.Create(document, typeId, FindLevel(document, planned.Level!).Id),
            StoryViewKind.View3D => View3D.CreateIsometric(document, typeId),
            StoryViewKind.Section => ViewSection.CreateSection(document, typeId, ToSectionBox(planned)),
            _ => CreateElevation(document, planned, typeId, floorPlanId
                ?? throw new InvalidOperationException($"A elevação {planned.Name} precisa de uma planta do arquivo."))
        };
        // O template do tipo poderia travar a escala e o recorte pedidos. O template em si não é alterado.
        if (view.ViewTemplateId != ElementId.InvalidElementId) view.ViewTemplateId = ElementId.InvalidElementId;
        view.Name = planned.Name;
        view.Scale = planned.Scale;
        document.Regenerate();

        switch (view)
        {
            case ViewPlan plan:
                SetViewRange(plan, planned);
                SetCrop(plan, planned.Box);
                break;
            case View3D view3D:
                view3D.SetSectionBox(new BoundingBoxXYZ { Min = LowCorner(planned.Box), Max = HighCorner(planned.Box) });
                break;
            default:
                if (planned.Kind == StoryViewKind.Elevation) SetCrop(view, planned.Box);
                break;
        }
        return view;
    }

    private static Level FindLevel(Document document, string name) =>
        new FilteredElementCollector(document).OfClass(typeof(Level)).Cast<Level>().First(level => level.Name == name);

    // Na criação, BasisZ é a direção para onde o corte olha, e a profundidade vai de Min.Z a Max.Z.
    private static BoundingBoxXYZ ToSectionBox(PlannedStoryView planned)
    {
        var look = ToVector(planned.Look!.Value);
        var transform = Transform.Identity;
        transform.Origin = PlaneCenter(planned, planned.Box.MinZ);
        transform.BasisX = XYZ.BasisZ.CrossProduct(look);
        transform.BasisY = XYZ.BasisZ;
        transform.BasisZ = look;
        var size = HighCorner(planned.Box) - LowCorner(planned.Box);
        bool isAlongX = StoryViewResolver.IsAlongX(planned.Look.Value);
        double width = isAlongX ? size.Y : size.X, depth = isAlongX ? size.X : size.Y;
        return new BoundingBoxXYZ { Transform = transform, Min = new XYZ(-width / 2, 0, 0), Max = new XYZ(width / 2, size.Z, depth) };
    }

    // A documentação não diz a direção de cada índice do símbolo. Cada um é testado, e os que não servem são revertidos.
    private static ViewSection CreateElevation(Document document, PlannedStoryView planned, ElementId typeId, ElementId floorPlanId)
    {
        var floorPlan = (ViewPlan)document.GetElement(floorPlanId);
        var position = PlaneCenter(planned, 0) + new XYZ(0, 0, floorPlan.GenLevel.ProjectElevation);
        var marker = ElevationMarker.CreateElevationMarker(document, typeId, position, planned.Scale);
        document.Regenerate();
        for (int index = 0; index < marker.MaximumViewCount; index++)
        {
            if (!marker.IsAvailableIndex(index)) continue;
            using var attempt = new SubTransaction(document);
            attempt.Start();
            var view = marker.CreateElevation(document, floorPlanId, index);
            document.Regenerate();
            if (RevitStoryViewReader.ReadLook(view) == planned.Look)
            {
                attempt.Commit();
                return view;
            }
            attempt.RollBack();
        }
        throw new InvalidOperationException($"O símbolo de elevação do projeto não oferece a direção pedida em {planned.Name}.");
    }

    private static void SetViewRange(ViewPlan plan, PlannedStoryView planned)
    {
        using var range = plan.GetViewRange();
        foreach (var (plane, height) in new[]
        {
            (PlanViewPlane.TopClipPlane, planned.TopHeightMillimeters), (PlanViewPlane.CutPlane, planned.CutHeightMillimeters),
            (PlanViewPlane.BottomClipPlane, 0d), (PlanViewPlane.ViewDepthPlane, 0d)
        })
        {
            if (plane != PlanViewPlane.CutPlane) range.SetLevelId(plane, plan.GenLevel.Id); // o corte sempre usa o nível da planta
            range.SetOffset(plane, RevitStoryViewReader.ToInternal(height));
        }
        plan.SetViewRange(range);
    }

    // O recorte usa os eixos da vista. A profundidade (Z) fica como o Revit criou.
    private static void SetCrop(View view, ModelBox box)
    {
        view.CropBoxActive = true;
        var crop = view.CropBox;
        var toView = crop.Transform.Inverse;
        XYZ first = toView.OfPoint(LowCorner(box)), second = toView.OfPoint(HighCorner(box));
        crop.Min = new XYZ(Math.Min(first.X, second.X), Math.Min(first.Y, second.Y), crop.Min.Z);
        crop.Max = new XYZ(Math.Max(first.X, second.X), Math.Max(first.Y, second.Y), crop.Max.Z);
        view.CropBox = crop;
        view.CropBoxVisible = false;
    }

    private static XYZ PlaneCenter(PlannedStoryView planned, double elevation)
    {
        var box = planned.Box;
        double middleX = (box.MinX + box.MaxX) / 2, middleY = (box.MinY + box.MaxY) / 2;
        return planned.Look!.Value switch
        {
            LookDirection.PositiveX => ToPoint(box.MinX, middleY, elevation),
            LookDirection.NegativeX => ToPoint(box.MaxX, middleY, elevation),
            LookDirection.PositiveY => ToPoint(middleX, box.MinY, elevation),
            _ => ToPoint(middleX, box.MaxY, elevation)
        };
    }

    private static XYZ ToVector(LookDirection look) => look switch
    {
        LookDirection.PositiveX => XYZ.BasisX,
        LookDirection.NegativeX => XYZ.BasisX.Negate(),
        LookDirection.PositiveY => XYZ.BasisY,
        _ => XYZ.BasisY.Negate()
    };

    internal static XYZ LowCorner(ModelBox box) => ToPoint(box.MinX, box.MinY, box.MinZ);
    internal static XYZ HighCorner(ModelBox box) => ToPoint(box.MaxX, box.MaxY, box.MaxZ);

    private static XYZ ToPoint(double x, double y, double z) =>
        new(RevitStoryViewReader.ToInternal(x), RevitStoryViewReader.ToInternal(y), RevitStoryViewReader.ToInternal(z));
}

using Autodesk.Revit.UI;
using EngineeringBim.Application.Features.ModelInspection;
using EngineeringBim.Revit.Readers;

namespace EngineeringBim.Revit.Host.Bootstrap;

internal static class CompositionRoot
{
    internal static GetModelInfoHandler CreateInspector(UIApplication app) =>
        new(new RevitModelInfoReader(app));
}

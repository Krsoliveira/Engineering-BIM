using Autodesk.Revit.UI;
using EngineeringBim.Application.Features.ModelInspection;

namespace EngineeringBim.Revit.Readers;

public sealed class RevitModelInfoReader(UIApplication application) : IModelInfoReader
{
    public ModelInfo? Read()
    {
        var document = application.ActiveUIDocument?.Document;
        if (document is null || !document.IsValidObject) return null;

        var app = document.Application;
        var version = app.SubVersionNumber;
        return new ModelInfo(document.Title,
            string.IsNullOrWhiteSpace(version) ? app.VersionNumber : version,
            app.VersionBuild, document.IsFamilyDocument, document.IsWorkshared);
    }
}

using TaskDialog = Autodesk.Revit.UI.TaskDialog;
using Autodesk.Revit.UI;
using EngineeringBim.Revit.Host.Ribbon;

namespace EngineeringBim.Revit.Host;

public sealed class App : IExternalApplication
{
    public Result OnStartup(UIControlledApplication application)
    {
        try
        {
            RibbonBuilder.Register(application);
            return Result.Succeeded;
        }
        catch (Exception error)
        {
            TaskDialog.Show("Engineering BIM",
                $"Não foi possível criar o painel de diagnóstico ({error.GetType().Name}).");
            return Result.Failed;
        }
    }

    public Result OnShutdown(UIControlledApplication application) => Result.Succeeded;
}

using Autodesk.Revit.UI;
using EngineeringBim.Revit.Host.Commands;

namespace EngineeringBim.Revit.Host.Ribbon;

internal static class RibbonBuilder
{
    internal static void Register(UIControlledApplication app)
    {
        const string tab = "Engineering BIM";
        const string panelName = "Diagnóstico";
        const string id = "EngineeringBim.InspectModel";
        try { app.CreateRibbonTab(tab); }
        catch (Autodesk.Revit.Exceptions.ArgumentException)
        {
            // A aba já existe. Reutilizar o painel evita duplicar o botão.
        }

        var panel = app.GetRibbonPanels(tab).FirstOrDefault(p => p.Name == panelName)
            ?? app.CreateRibbonPanel(tab, panelName);
        if (panel.GetItems().Any(item => item.Name == id)) return;

        var command = typeof(InspectModelCommand);
        panel.AddItem(new PushButtonData(id, "Model Inspector",
            command.Assembly.Location, command.FullName!)
        {
            ToolTip = "Consulte o documento ativo e a versão do Revit sem alterar o modelo."
        });
    }
}

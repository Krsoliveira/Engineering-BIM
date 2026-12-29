using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;
using EngineeringBim.Revit.Host.Commands;

namespace EngineeringBim.Revit.Host.Ribbon;

internal static class RibbonBuilder
{
    private const string Tab = "Engineering BIM";
    private const string IdPrefix = "EngineeringBim.";

    internal static void Register(UIControlledApplication app)
    {
        try { app.CreateRibbonTab(Tab); }
        catch (Autodesk.Revit.Exceptions.ArgumentException)
        {
            // A aba já existe.
        }

        var diagnostic = GetOrCreatePanel(app, "Diagnóstico");
        AddButton<InspectModelCommand>(diagnostic, "InspectModel", "Model\nInspector",
            "Consulte o documento ativo e a versão do Revit sem alterar o modelo.");
        AddButton<InspectLevelsCommand>(diagnostic, "InspectLevels", "Inventário\nde níveis",
            "Consulte níveis, plantas e restrições de paredes sem alterar o modelo.");
        AddButton<PreviewLevelPlanCommand>(diagnostic, "PreviewLevelPlan", "Prévia\nde níveis",
            "Compare uma proposta JSON com os níveis do projeto em modo somente leitura.");
        AddButton<ApplyLevelPlanCommand>(diagnostic, "ApplyLevelPlan", "Criar níveis\ne plantas",
            "Crie níveis e plantas a partir de uma proposta revisada.");
        AddButton<InspectProjectProfileCommand>(diagnostic, "InspectProjectProfile", "Perfil\ndo projeto",
            "Consulte e valide um perfil JSON do projeto.");
        AddButton<InspectMunicipalProfileCommand>(diagnostic, "InspectMunicipalProfile", "Regras\nmunicipais",
            "Consulte fontes e dados de regras municipais do projeto.");

        var visual = GetOrCreatePanel(app, "Visualização");
        AddButton<GenerateVisualViewsCommand>(visual, "GenerateVisualViews", "Vistas\nV01 / V02",
            "Crie ou atualize as vistas 3D gerenciadas V01 e V02.");
        AddButton<ExportVisualViewsCommand>(visual, "ExportVisualViews", "Exportar\nV01 / V02",
            "Prepare a exportação das vistas gerenciadas para PNG e IFC.");
        AddButton<CreateStoryViewsCommand>(visual, "CreateStoryViews", "Vistas por\npavimento",
            "Crie plantas, recortes 3D, cortes e elevações a partir de um arquivo revisado. As vistas que já existem não são alteradas.");

        var modeling = GetOrCreatePanel(app, "Modelagem");
        AddButton<PreviewWallPlanCommand>(modeling, "PreviewWallPlan", "Prévia\nde paredes",
            "Compare um arquivo de medidas com as paredes e os pisos do projeto, sem alterar o modelo.");
        AddButton<ApplyWallPlanCommand>(modeling, "ApplyWallPlan", "Criar paredes\ne pisos",
            "Crie paredes, vãos e pisos a partir de um arquivo de medidas revisado. O que já existe não é alterado.");

        var quantities = GetOrCreatePanel(app, "Quantitativos");
        AddButton<MeasureWallsCommand>(quantities, "MeasureWalls", "Levantar\nparedes",
            "Meça a área líquida das paredes de um IFC exportado, sem alterar o modelo.");

        ApplyIcons(app);
        app.ThemeChanged += (_, change) =>
        {
            if (change.ThemeChangedType == ThemeType.UITheme) ApplyIcons(app);
        };
    }

    private static RibbonPanel GetOrCreatePanel(UIControlledApplication app, string name) =>
        app.GetRibbonPanels(Tab).FirstOrDefault(panel => panel.Name == name) ?? app.CreateRibbonPanel(Tab, name);

    private static void AddButton<TCommand>(RibbonPanel panel, string name, string text, string toolTip)
        where TCommand : IExternalCommand
    {
        string id = IdPrefix + name;
        if (panel.GetItems().Any(item => item.Name == id)) return;
        var command = typeof(TCommand);
        panel.AddItem(new PushButtonData(id, text, command.Assembly.Location, command.FullName!) { ToolTip = toolTip });
    }

    private static void ApplyIcons(UIControlledApplication app)
    {
        bool dark = UIThemeManager.CurrentTheme == UITheme.Dark;
        var buttons = app.GetRibbonPanels(Tab).SelectMany(panel => panel.GetItems()).OfType<PushButton>()
            .Where(button => button.Name.StartsWith(IdPrefix, StringComparison.Ordinal));
        foreach (var button in buttons)
        {
            string name = button.Name[IdPrefix.Length..];
            button.LargeImage = RibbonIcons.Load(name, dark, RibbonIcons.LargeSize);
            button.Image = RibbonIcons.Load(name, dark, RibbonIcons.SmallSize);
        }
    }
}

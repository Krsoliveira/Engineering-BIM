using Autodesk.Revit.UI;
using EngineeringBim.Revit.Host.Commands;

namespace EngineeringBim.Revit.Host.Ribbon;

internal static class RibbonBuilder
{
    internal static void Register(UIControlledApplication app)
    {
        const string tab = "Engineering BIM";
        try { app.CreateRibbonTab(tab); }
        catch (Autodesk.Revit.Exceptions.ArgumentException)
        {
            // A aba já existe.
        }

        var diagnostic = app.GetRibbonPanels(tab).FirstOrDefault(p => p.Name == "Diagnóstico")
            ?? app.CreateRibbonPanel(tab, "Diagnóstico");
        const string inspectorId = "EngineeringBim.InspectModel";
        if (!diagnostic.GetItems().Any(item => item.Name == inspectorId))
        {
            var command = typeof(InspectModelCommand);
            diagnostic.AddItem(new PushButtonData(inspectorId, "Model Inspector",
                command.Assembly.Location, command.FullName!)
            {
                ToolTip = "Consulte o documento ativo e a versão do Revit sem alterar o modelo."
            });
        }

        const string levelsId = "EngineeringBim.InspectLevels";
        if (!diagnostic.GetItems().Any(item => item.Name == levelsId))
        {
            var command = typeof(InspectLevelsCommand);
            diagnostic.AddItem(new PushButtonData(levelsId, "Inventário de níveis",
                command.Assembly.Location, command.FullName!)
            {
                ToolTip = "Consulte níveis, plantas e restrições de paredes sem alterar o modelo."
            });
        }

        const string previewId = "EngineeringBim.PreviewLevelPlan";
        if (!diagnostic.GetItems().Any(item => item.Name == previewId))
        {
            var command = typeof(PreviewLevelPlanCommand);
            diagnostic.AddItem(new PushButtonData(previewId, "Prévia de níveis",
                command.Assembly.Location, command.FullName!)
            {
                ToolTip = "Compare uma proposta JSON com os níveis do projeto em modo somente leitura."
            });
        }

        const string applyLevelsId = "EngineeringBim.ApplyLevelPlan";
        if (!diagnostic.GetItems().Any(item => item.Name == applyLevelsId))
        {
            var command = typeof(ApplyLevelPlanCommand);
            diagnostic.AddItem(new PushButtonData(applyLevelsId, "Criar níveis e plantas",
                command.Assembly.Location, command.FullName!)
            {
                ToolTip = "Crie níveis e plantas a partir de uma proposta revisada."
            });
        }

        const string profileId = "EngineeringBim.InspectProjectProfile";
        if (!diagnostic.GetItems().Any(item => item.Name == profileId))
        {
            var command = typeof(InspectProjectProfileCommand);
            diagnostic.AddItem(new PushButtonData(profileId, "Perfil do projeto",
                command.Assembly.Location, command.FullName!)
            {
                ToolTip = "Consulte e valide um perfil JSON do projeto."
            });
        }

        const string municipalId = "EngineeringBim.InspectMunicipalProfile";
        if (!diagnostic.GetItems().Any(item => item.Name == municipalId))
        {
            var command = typeof(InspectMunicipalProfileCommand);
            diagnostic.AddItem(new PushButtonData(municipalId, "Regras municipais",
                command.Assembly.Location, command.FullName!)
            {
                ToolTip = "Consulte fontes e dados de regras municipais do projeto."
            });
        }

        var visual = app.GetRibbonPanels(tab).FirstOrDefault(p => p.Name == "Visualização")
            ?? app.CreateRibbonPanel(tab, "Visualização");
        const string visualId = "EngineeringBim.GenerateVisualViews";
        if (!visual.GetItems().Any(item => item.Name == visualId))
        {
            var command = typeof(GenerateVisualViewsCommand);
            visual.AddItem(new PushButtonData(visualId, "Vistas V01 / V02",
                command.Assembly.Location, command.FullName!)
            {
                ToolTip = "Crie ou atualize as vistas 3D gerenciadas V01 e V02."
            });
        }
        const string exportId = "EngineeringBim.ExportVisualViews";
        if (!visual.GetItems().Any(item => item.Name == exportId))
        {
            var command = typeof(ExportVisualViewsCommand);
            visual.AddItem(new PushButtonData(exportId, "Exportar V01 / V02",
                command.Assembly.Location, command.FullName!)
            {
                ToolTip = "Prepare a exportação das vistas gerenciadas para PNG e IFC."
            });
        }

        var modeling = app.GetRibbonPanels(tab).FirstOrDefault(p => p.Name == "Modelagem")
            ?? app.CreateRibbonPanel(tab, "Modelagem");
        const string previewWallsId = "EngineeringBim.PreviewWallPlan";
        if (!modeling.GetItems().Any(item => item.Name == previewWallsId))
        {
            var command = typeof(PreviewWallPlanCommand);
            modeling.AddItem(new PushButtonData(previewWallsId, "Prévia de paredes",
                command.Assembly.Location, command.FullName!)
            {
                ToolTip = "Compare um arquivo de medidas com as paredes e os pisos do projeto, sem alterar o modelo."
            });
        }
        const string applyWallsId = "EngineeringBim.ApplyWallPlan";
        if (!modeling.GetItems().Any(item => item.Name == applyWallsId))
        {
            var command = typeof(ApplyWallPlanCommand);
            modeling.AddItem(new PushButtonData(applyWallsId, "Criar paredes\ne pisos",
                command.Assembly.Location, command.FullName!)
            {
                ToolTip = "Crie paredes, vãos e pisos a partir de um arquivo de medidas revisado. O que já existe não é alterado."
            });
        }

        var quantities = app.GetRibbonPanels(tab).FirstOrDefault(p => p.Name == "Quantitativos")
            ?? app.CreateRibbonPanel(tab, "Quantitativos");
        const string wallsId = "EngineeringBim.MeasureWalls";
        if (!quantities.GetItems().Any(item => item.Name == wallsId))
        {
            var command = typeof(MeasureWallsCommand);
            quantities.AddItem(new PushButtonData(wallsId, "Levantar paredes",
                command.Assembly.Location, command.FullName!)
            {
                ToolTip = "Meça a área líquida das paredes de um IFC exportado, sem alterar o modelo."
            });
        }
    }
}

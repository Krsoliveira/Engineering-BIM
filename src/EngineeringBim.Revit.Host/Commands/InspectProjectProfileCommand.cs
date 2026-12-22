using System.IO;
using System.Globalization;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using EngineeringBim.Application.Features.ProjectProfiles;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace EngineeringBim.Revit.Host.Commands;

[Transaction(TransactionMode.ReadOnly)]
public sealed class InspectProjectProfileCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            var doc = commandData.Application.ActiveUIDocument?.Document;
            if (doc is null || !doc.IsValidObject || doc.IsFamilyDocument)
            {
                TaskDialog.Show("Perfil do projeto", "Abra um projeto para consultar o perfil.");
                return Result.Cancelled;
            }

            var file = new OpenFileDialog { Title = "Selecionar perfil do projeto", Filter = "Perfil JSON (*.json)|*.json", CheckFileExists = true };
            if (file.ShowDialog() != true) return Result.Cancelled;
            if (!doc.IsValidObject || !doc.Equals(commandData.Application.ActiveUIDocument?.Document))
                throw new InvalidOperationException("O documento ativo mudou. Execute novamente.");

            var profile = ProjectProfile.Parse(File.ReadAllText(file.FileName));
            var result = ProjectProfileValidator.Validate(profile);
            var lines = new StringBuilder();
            lines.AppendLine($"Identificação: {profile.ProjectCode ?? "Não informada"}");
            lines.AppendLine($"Revisão: {profile.Revision ?? "Não informada"}");
            lines.AppendLine($"Intervenção: {profile.Intervention ?? "Não informada"}");
            lines.AppendLine($"Referência: {profile.VerticalReference?.Description ?? "Não informada"}");
            foreach (var story in profile.Stories ?? [])
            {
                if (story is null) continue;
                var elevation = story.ProjectElevation?.ToString("0.###", CultureInfo.GetCultureInfo("pt-BR")) ?? "Não informada";
                lines.AppendLine($"{story.Name}: {elevation} mm ({story.Status})");
            }
            foreach (var error in result.Errors) lines.AppendLine($"Erro: {error}");
            foreach (var warning in result.Warnings) lines.AppendLine($"Atenção: {warning}");
            using var dialog = new TaskDialog("Perfil do projeto")
            {
                TitleAutoPrefix = false,
                MainInstruction = doc.Title,
                MainContent = $"Perfil {profile.Status ?? "sem estado"} · {result.Errors.Count} erro(s) · {result.Warnings.Count} aviso(s)",
                ExpandedContent = lines.ToString(),
                FooterText = "Engineering BIM · Consulta somente leitura",
                CommonButtons = TaskDialogCommonButtons.Close
            };
            dialog.Show();
            return Result.Succeeded;
        }
        catch (Autodesk.Revit.Exceptions.OperationCanceledException) { return Result.Cancelled; }
        catch (Exception error)
        {
            message = $"Não foi possível consultar o perfil. {error.Message}";
            return Result.Failed;
        }
    }
}
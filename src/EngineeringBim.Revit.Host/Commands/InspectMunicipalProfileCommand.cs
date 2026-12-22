using System.IO;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using EngineeringBim.Application.Features.MunicipalRules;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace EngineeringBim.Revit.Host.Commands;

[Transaction(TransactionMode.ReadOnly)]
public sealed class InspectMunicipalProfileCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            var doc = commandData.Application.ActiveUIDocument?.Document;
            if (doc is null || !doc.IsValidObject || doc.IsFamilyDocument)
            {
                TaskDialog.Show("Regras municipais", "Abra um projeto para consultar as regras.");
                return Result.Cancelled;
            }
            var file = new OpenFileDialog { Title = "Selecionar regras municipais", Filter = "Perfil JSON (*.json)|*.json", CheckFileExists = true };
            if (file.ShowDialog() != true) return Result.Cancelled;
            if (!doc.IsValidObject || !doc.Equals(commandData.Application.ActiveUIDocument?.Document))
                throw new InvalidOperationException("O documento ativo mudou.");

            var profile = MunicipalProfile.Parse(File.ReadAllText(file.FileName));
            var result = MunicipalProfileValidator.Validate(profile, DateOnly.FromDateTime(DateTime.Today));
            var detail = new StringBuilder();
            detail.AppendLine($"Município: {profile.Municipality ?? "Não informado"} / {profile.State ?? "UF não informada"}");
            detail.AppendLine($"Zona: {profile.Zone ?? "Não informada"} · Revisão: {profile.Revision ?? "Não informada"}");
            foreach (var rule in profile.Rules ?? [])
            {
                if (rule is null) continue;
                detail.AppendLine($"{rule.Key}: {rule.Value?.ToString(System.Globalization.CultureInfo.GetCultureInfo("pt-BR")) ?? "Não informado"} {rule.Unit}");
                detail.AppendLine($"Fonte: {rule.SourceTitle ?? "Não informada"} · Dispositivo: {rule.Provision ?? "Não informado"}");
                detail.AppendLine($"Vigência informada: {rule.EffectiveFrom ?? "Não informada"} a {rule.EffectiveUntil ?? "Sem término informado"} · Revisão: {rule.ReviewDate ?? "Não informada"}");
                detail.AppendLine($"Endereço: {rule.SourceUrl ?? "Não informado"}");
            }
            foreach (var error in result.Errors) detail.AppendLine($"Erro: {error}");
            foreach (var warning in result.Warnings) detail.AppendLine($"Atenção: {warning}");
            using var dialog = new TaskDialog("Regras municipais")
            {
                TitleAutoPrefix = false,
                MainInstruction = doc.Title,
                MainContent = $"{result.Errors.Count} erro(s) · {result.Warnings.Count} aviso(s). Confira os detalhes.",
                ExpandedContent = detail.ToString(),
                FooterText = "Engineering BIM · Consulta somente leitura",
                CommonButtons = TaskDialogCommonButtons.Close
            };
            dialog.Show();
            return Result.Succeeded;
        }
        catch (Autodesk.Revit.Exceptions.OperationCanceledException) { return Result.Cancelled; }
        catch (Exception error)
        {
            message = $"Não foi possível consultar as regras municipais. {error.Message}";
            return Result.Failed;
        }
    }
}
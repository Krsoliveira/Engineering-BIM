using System.Globalization;

namespace EngineeringBim.Application.Features.WallPlanning;

/// <summary>Measures and where they came from. The time shows whether the last changes were saved.</summary>
public sealed record WallPlanFile(WallPlanConfiguration Configuration, string Name, DateTime SavedAt)
{
    public const string SpreadsheetExtension = ".xlsx", JsonExtension = ".json";

    public string Description => $"Arquivo: {Name}, salvo em {SavedAt.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)}";

    public static WallPlanFile Read(Stream content, string name, DateTime savedAt)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(name);
        var configuration = Path.GetExtension(name).ToLowerInvariant() switch
        {
            SpreadsheetExtension => WallPlanSpreadsheet.Parse(content),
            JsonExtension => ReadJson(content),
            _ => throw new InvalidOperationException($"Selecione um arquivo {SpreadsheetExtension} ou {JsonExtension}. Planilhas .xls e .xlsm precisam ser salvas como {SpreadsheetExtension}.")
        };
        return new(configuration, name, savedAt);
    }

    private static WallPlanConfiguration ReadJson(Stream content)
    {
        using var reader = new StreamReader(content, leaveOpen: true);
        return WallPlanConfiguration.Parse(reader.ReadToEnd());
    }
}

using System.Globalization;
using EngineeringBim.Application.Features.FloorPlanning;
using EngineeringBim.Application.Features.InsertPlanning;

namespace EngineeringBim.Application.Features.WallPlanning;

/// <summary>Text shown before creating walls. The preview and the confirmation use the same one.</summary>
public static class WallPlanSummary
{
    public const int MaximumListed = 8;
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("pt-BR");

    public static string Format(WallPlanConfiguration configuration, WallPlanPreviewResult preview)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(preview);
        var lines = new List<string>();
        if (preview.Layout is { } layout)
        {
            var create = preview.Items.Where(item => item.Action == WallPlanAction.Create).ToArray();
            lines.Add($"Nível {configuration.BaseLevel} · Fase {configuration.Phase} · Altura {Number(configuration.WallHeightMillimeters!.Value)} mm");
            lines.Add($"Origem: X {Number(configuration.Origin!.XMillimeters!.Value)} mm, Y {Number(configuration.Origin.YMillimeters!.Value)} mm");
            lines.Add($"Largura total: {Number(layout.WidthMillimeters)} mm{Closure(layout.WidthDifferenceMillimeters)}");
            lines.Add($"Comprimento total: {Number(layout.DepthMillimeters)} mm{Closure(layout.DepthDifferenceMillimeters)}");
            lines.Add(preview.CanApply
                ? $"Criar: {create.Length} parede(s), {create.Sum(item => preview.EmptyOpeningsOf(item.Wall).Count())} vão(s), {preview.TypesToCreate.Count} tipo(s) de parede"
                : "Criar: nada enquanto houver conflitos");
            lines.Add($"Reutilizar: {preview.Items.Count(item => item.Action == WallPlanAction.Reuse)} parede(s)");
            if (preview.Floors is { } floors) AddFloors(lines, configuration, floors, preview.CanApply);
            if (preview.Inserts is { } inserts) AddInserts(lines, configuration, inserts, preview.CanApply);
        }
        var conflicts = preview.Conflicts.Concat(preview.Items.Where(item => item.Action == WallPlanAction.Conflict)
            .Select(item => $"Parede {item.Wall.Mark}: {item.Explanation}")).Concat(FindFloorConflicts(preview.Floors)).Concat(FindInsertConflicts(preview.Inserts)).ToArray();
        AddList(lines, "Conflitos", conflicts);
        AddList(lines, "Avisos", [.. preview.Warnings, .. preview.Floors?.Warnings ?? [], .. preview.Inserts?.Warnings ?? []]);
        return string.Join("\n", lines);
    }

    public static string FormatWalls(WallPlanPreviewResult preview)
    {
        ArgumentNullException.ThrowIfNull(preview);
        return string.Join("\n", preview.Items.Select(item =>
            $"{item.Wall.Mark} · {item.Wall.WallType} · {Number(item.Wall.LengthMillimeters)} mm entre eixos · {item.Wall.Openings.Count} vão(s) · {Describe(item.Action, preview.CanApply)}"));
    }

    public static string FormatFloors(WallPlanPreviewResult preview)
    {
        ArgumentNullException.ThrowIfNull(preview);
        return string.Join("\n", (preview.Floors?.Items ?? []).Select(item =>
            $"{item.Floor.Mark} · {item.Floor.Type.Name} · {Number(item.Floor.Type.ThicknessMillimeters)} mm · topo {Number(item.Floor.TopOffsetMillimeters)} mm · {Describe(item.Action, preview.CanApply)}"));
    }

    public static string FormatInserts(WallPlanPreviewResult preview)
    {
        ArgumentNullException.ThrowIfNull(preview);
        return string.Join("\n", (preview.Inserts?.Items ?? []).Select(item =>
            $"{item.Insert.Opening.Mark} · {item.Insert.Family}: {item.Insert.Type} · {Number(item.Insert.Opening.WidthMillimeters)} x {Number(item.Insert.Opening.HeightMillimeters)} mm · peitoril {Number(item.Insert.Opening.SillMillimeters)} mm · parede {item.Insert.Wall.Mark} · {Describe(item.Action, preview.CanApply)}"));
    }

    /// <summary>Marks of the walls already in the model that receive a new door or window.</summary>
    public static IReadOnlyList<string> FindExistingWallsToCut(WallPlanPreviewResult preview)
    {
        ArgumentNullException.ThrowIfNull(preview);
        var reused = preview.Items.Where(item => item.Action == WallPlanAction.Reuse).Select(item => item.Wall.Mark).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return [.. (preview.Inserts?.Items ?? []).Where(item => item.Action == WallPlanAction.Create).Select(item => item.Insert.Wall.Mark).Where(reused.Contains).Distinct(StringComparer.OrdinalIgnoreCase)];
    }

    /// <summary>What differs from the file after creating, for the error that undoes everything.</summary>
    public static string DescribeDivergence(WallPlanPreviewResult preview)
    {
        ArgumentNullException.ThrowIfNull(preview);
        return string.Join(" ", preview.Conflicts.Concat(preview.Floors?.Conflicts ?? []).Concat(preview.Inserts?.Conflicts ?? [])
            .Concat(preview.Items.Where(item => item.Action != WallPlanAction.Reuse).Select(item => $"Parede {item.Wall.Mark}: {item.Explanation}"))
            .Concat((preview.Floors?.Items ?? []).Where(item => item.Action != WallPlanAction.Reuse).Select(item => $"Piso {item.Floor.Mark}: {item.Explanation}"))
            .Concat((preview.Inserts?.Items ?? []).Where(item => item.Action != WallPlanAction.Reuse).Select(DescribeInsert))
            .Take(MaximumListed));
    }

    public static string Describe(WallPlanAction action, bool canApply) => action switch
    {
        WallPlanAction.Create => canApply ? "Criar" : "Sem conflito",
        WallPlanAction.Reuse => "Reutilizar",
        _ => "Conflito"
    };

    private static void AddFloors(List<string> lines, WallPlanConfiguration configuration, FloorPlanPreviewResult floors, bool canApply)
    {
        if (configuration.Floors is null or [])
        {
            lines.Add("Pisos: nenhum informado");
            return;
        }
        if (canApply)
            lines.Add($"Criar: {floors.Items.Count(item => item.Action == WallPlanAction.Create)} piso(s), {floors.TypesToCreate.Count} tipo(s) de piso\nReutilizar: {floors.Items.Count(item => item.Action == WallPlanAction.Reuse)} piso(s)");
        if (floors.Outline is { } outline)
            lines.Add($"Contorno dos pisos: {Area(outline.AreaSquareMeters)} m², {outline.EnclosedSpaces} espaço(s) fechado(s). Confira se algum é descoberto: ele também recebe piso");
    }

    private static void AddInserts(List<string> lines, WallPlanConfiguration configuration, InsertPlanPreviewResult inserts, bool canApply)
    {
        if (configuration.Inserts is null or [])
        {
            lines.Add("Portas e janelas de família: nenhuma informada. Os vãos ficam vazios");
            return;
        }
        if (!canApply) return;
        var create = inserts.Items.Where(item => item.Action == WallPlanAction.Create).ToArray();
        lines.Add($"Criar: {create.Count(item => item.IsDoor == true)} porta(s) e {create.Count(item => item.IsDoor == false)} janela(s) de família\nReutilizar: {inserts.Items.Count - create.Length} porta(s) e janela(s)");
    }

    private static IEnumerable<string> FindInsertConflicts(InsertPlanPreviewResult? inserts) => inserts is null ? []
        : inserts.Conflicts.Concat(inserts.Items.Where(item => item.Action == WallPlanAction.Conflict).Select(DescribeInsert));

    private static string DescribeInsert(InsertPreviewItem item) => $"Esquadria do vão {item.Insert.Opening.Mark}: {item.Explanation}";

    private static IEnumerable<string> FindFloorConflicts(FloorPlanPreviewResult? floors) => floors is null ? []
        : floors.Conflicts.Concat(floors.Items.Where(item => item.Action == WallPlanAction.Conflict).Select(item => $"Piso {item.Floor.Mark}: {item.Explanation}"));

    private static void AddList(List<string> lines, string title, IReadOnlyList<string> items)
    {
        if (items.Count == 0) return;
        lines.Add($"\n{title} ({items.Count}):");
        lines.AddRange(items.Take(MaximumListed).Select(item => $"• {item}"));
        if (items.Count > MaximumListed) lines.Add($"Mais {items.Count - MaximumListed} não listados.");
    }

    private static string Closure(double? difference) => difference is not double value ? ", sem medida para conferir"
        : Math.Abs(value) <= WallLayoutResolver.ToleranceMillimeters ? ", confere com a informada"
        : $", {Number(Math.Abs(value))} mm {(value > 0 ? "maior" : "menor")} que a informada";

    internal static string Area(double squareMeters) => squareMeters.ToString("#,##0.000", Culture);
    internal static string Number(double value) => value.ToString("#,##0.#", Culture);
}

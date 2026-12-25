using System.Text.RegularExpressions;
using EngineeringBim.Application.Ifc;
using static EngineeringBim.Application.Ifc.IfcStepValue;

namespace EngineeringBim.Application.Features.WallTakeoffs;

/// <summary>A wall of the IFC. The tag is the Revit element id.</summary>
public sealed record IfcWallPhase(string? GlobalId, string? Tag, WallPhase Phase);

/// <summary>Reads only the phases, so it does not depend on the units or quantities of the file (ADR-029).</summary>
public sealed class IfcWallPhaseReader
{
    private static readonly HashSet<string> WallTypes = ["IFCWALL", "IFCWALLSTANDARDCASE", "IFCWALLELEMENTEDCASE"];

    private readonly IfcStepDocument _document;
    private readonly ILookup<int, IfcEntity> _definitions;

    internal IfcWallPhaseReader(IfcStepDocument document)
    {
        _document = document;
        _definitions = document.Entities.Values.Where(e => e.Type == "IFCRELDEFINESBYPROPERTIES")
            .SelectMany(e => References(e.Fields[4]), (e, id) => (Id: id, Set: document.Get(e.Fields[5])))
            .ToLookup(pair => pair.Id, pair => pair.Set);
    }

    /// <summary>Returns an empty list when the file has no walls.</summary>
    public static IReadOnlyList<IfcWallPhase> Read(string step) => Read(IfcStepDocument.Parse(step));

    public static IReadOnlyList<IfcWallPhase> Read(IfcStepDocument document)
    {
        var reader = new IfcWallPhaseReader(document);
        return Walls(document).Select(wall => new IfcWallPhase(Text(wall.Fields[0]), Text(wall.Fields[7]), reader.PhaseOf(wall))).ToArray();
    }

    internal static IEnumerable<IfcEntity> Walls(IfcStepDocument document) =>
        document.Entities.Values.Where(e => WallTypes.Contains(e.Type)).OrderBy(e => e.Id);

    /// <summary>A phase problem never removes the wall from the measurement: the area does not depend on it.</summary>
    internal WallPhase PhaseOf(IfcEntity wall)
    {
        var sets = _definitions[wall.Id].Where(e => e.Type == "IFCPROPERTYSET" && Text(e.Fields[2]) == WallPhase.PropertySetName).ToArray();
        if (sets.Length == 0) return WallPhase.NotInformed;
        if (sets.Length > 1) return WallPhase.Pending($"{WallPhase.PropertySetName} duplicado.");
        var properties = References(sets[0].Fields[4]).Select(id => _document.Get("#" + id)).ToLookup(e => Text(e.Fields[0]));
        foreach (string name in new[] { WallPhase.CreatedPropertyName, WallPhase.DemolishedPropertyName })
        {
            if (properties[name].Count() > 1) return WallPhase.Pending($"{name} duplicada.");
            if (properties[name].Any(e => PhaseName(e) is null)) return WallPhase.Pending($"{name} vazia ou em formato inesperado.");
        }
        return properties[WallPhase.CreatedPropertyName].SingleOrDefault() is { } created
            ? new(PhaseName(created), properties[WallPhase.DemolishedPropertyName].Select(PhaseName).SingleOrDefault(), null)
            : WallPhase.Pending($"{WallPhase.CreatedPropertyName} ausente.");
    }

    private static string? PhaseName(IfcEntity property)
    {
        if (property.Type != "IFCPROPERTYSINGLEVALUE") return null;
        var value = Regex.Match(property.Fields[2].Trim(), @"^IFC(?:LABEL|TEXT)\(('.*')\)$", RegexOptions.Singleline);
        return value.Success && Text(value.Groups[1].Value) is { } name && !string.IsNullOrWhiteSpace(name) ? name : null;
    }
}

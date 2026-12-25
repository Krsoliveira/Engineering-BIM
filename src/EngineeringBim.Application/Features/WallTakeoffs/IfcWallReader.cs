using System.Text.RegularExpressions;
using EngineeringBim.Application.Ifc;
using static EngineeringBim.Application.Ifc.IfcStepValue;

namespace EngineeringBim.Application.Features.WallTakeoffs;

/// <summary>
/// Reads the quantities declared for each wall. GrossSideArea and GrossVolume are never read (ADR-028, rule 8).
/// Anything that cannot be measured is returned as pending, with the reason.
/// </summary>
public sealed class IfcWallReader
{
    private const string WallQuantitySet = "Qto_WallBaseQuantities";
    private const string OpeningQuantitySet = "Qto_OpeningElementBaseQuantities";
    private const double ToleranceMillimeters = 1;
    private static readonly HashSet<string> WallTypes = ["IFCWALL", "IFCWALLSTANDARDCASE", "IFCWALLELEMENTEDCASE"];

    private readonly IfcStepDocument _document;
    private readonly double _millimeters, _squareMeters, _cubicMeters;
    private readonly ILookup<int, IfcEntity> _definitions, _types, _storeys, _openings;
    private readonly HashSet<int> _composed;

    private IfcWallReader(IfcStepDocument document)
    {
        _document = document;
        _millimeters = document.SiUnitScale(".LENGTHUNIT.", 1) * 1000;
        _squareMeters = document.SiUnitScale(".AREAUNIT.", 2);
        _cubicMeters = document.SiUnitScale(".VOLUMEUNIT.", 3);
        _definitions = Relate("IFCRELDEFINESBYPROPERTIES", objects: 4, target: 5);
        _types = Relate("IFCRELDEFINESBYTYPE", objects: 4, target: 5);
        _storeys = Relate("IFCRELCONTAINEDINSPATIALSTRUCTURE", objects: 4, target: 5);
        _openings = OfType("IFCRELVOIDSELEMENT").ToLookup(e => Reference(e.Fields[4]), e => document.Get(e.Fields[5]));
        _composed = OfType("IFCRELAGGREGATES").Select(e => Reference(e.Fields[4])).ToHashSet();
    }

    public static IReadOnlyList<WallQuantities> Read(string step)
    {
        try
        {
            var reader = new IfcWallReader(IfcStepDocument.Parse(step));
            var walls = reader._document.Entities.Values.Where(e => WallTypes.Contains(e.Type))
                .OrderBy(e => e.Id).Select(reader.ReadWall).ToArray();
            return walls.Length > 0 ? walls : throw new InvalidDataException("O IFC não contém paredes.");
        }
        catch (Exception error) when (error is FormatException or OverflowException or IndexOutOfRangeException
            or InvalidOperationException
            || error is ArgumentException and not ArgumentNullException)
        {
            throw new InvalidDataException("O IFC tem dados fora do formato esperado. " + error.Message, error);
        }
    }

    private WallQuantities ReadWall(IfcEntity wall)
    {
        var quantities = Quantities(wall, WallQuantitySet, out string? problem);
        if (_composed.Contains(wall.Id)) problem = "Parede composta. As partes são medidas separadamente.";
        double? thickness = Value(quantities, "Width", "IFCQUANTITYLENGTH", _millimeters);
        double? area = Value(quantities, "NetSideArea", "IFCQUANTITYAREA", _squareMeters);
        double? volume = Value(quantities, "NetVolume", "IFCQUANTITYVOLUME", _cubicMeters);
        if (!(thickness > 0 && area > 0 && volume > 0))
            problem ??= "Espessura, área líquida ou volume líquido ausente ou inválido.";
        return new(Text(wall.Fields[0]), Text(wall.Fields[7]), NameOf(_types[wall.Id]), NameOf(_storeys[wall.Id]), thickness, area, volume,
            _openings[wall.Id].OrderBy(e => e.Id).Select(opening => ReadOpening(opening, thickness)).ToArray(), problem)
        { Phase = ReadPhase(wall) };
    }

    /// <summary>A phase problem never removes the wall from the measurement: the area does not depend on it.</summary>
    private WallPhase ReadPhase(IfcEntity wall)
    {
        var sets = _definitions[wall.Id].Where(e => e.Type == "IFCPROPERTYSET" && Text(e.Fields[2]) == WallPhase.PropertySetName).ToArray();
        if (sets.Length == 0) return WallPhase.NotInformed;
        if (sets.Length > 1) return WallPhase.Pending($"{WallPhase.PropertySetName} duplicado.");
        var properties = References(sets[0].Fields[4]).Select(Entity).ToLookup(e => Text(e.Fields[0]));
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

    private WallOpening ReadOpening(IfcEntity opening, double? wallThickness)
    {
        string? id = Text(opening.Fields[0]), tag = Text(opening.Fields[7]);
        WallOpening Pending(string reason) => new(id, tag, null, null, reason);
        var quantities = Quantities(opening, OpeningQuantitySet, out string? problem);
        if (problem is not null) return Pending(problem);
        double? width = Value(quantities, "Width", "IFCQUANTITYLENGTH", _millimeters);
        double? height = Value(quantities, "Height", "IFCQUANTITYLENGTH", _millimeters);
        double? depth = Value(quantities, "Depth", "IFCQUANTITYLENGTH", _millimeters);
        if (!(width > 0 && height > 0 && depth > 0)) return Pending("Largura, altura ou profundidade do vão ausente ou inválida.");
        if (!(depth >= wallThickness - ToleranceMillimeters)) return Pending("O vão não atravessa a parede.");
        return IsRectangle(opening, width.Value, height.Value, depth.Value)
            ? new(id, tag, width, height, null)
            : Pending("O sólido do vão não é um retângulo com as medidas declaradas.");
    }

    /// <summary>Confronts the declared measures with the solid: a single right prism over a rectangle.</summary>
    private bool IsRectangle(IfcEntity opening, double width, double height, double depth)
    {
        if (opening.Fields[6] == "$") return false;
        var solids = References(_document.Get(opening.Fields[6]).Fields[2]).Select(Entity)
            .Where(e => e.Type == "IFCSHAPEREPRESENTATION" && e.Fields[1] == "'Body'")
            .SelectMany(e => References(e.Fields[3])).Select(Entity).ToArray();
        if (solids.Length != 1 || solids[0].Type != "IFCEXTRUDEDAREASOLID") return false;
        var direction = Vector(_document.Get(solids[0].Fields[2]).Fields[0], 3);
        var profile = _document.Get(solids[0].Fields[0]);
        if (direction[0] != 0 || direction[1] != 0 || direction[2] == 0 || !Near(Number(solids[0].Fields[3]) * _millimeters, depth)
            || profile.Type != "IFCARBITRARYCLOSEDPROFILEDEF") return false;
        var curve = _document.Get(profile.Fields[2]);
        if (curve.Type != "IFCINDEXEDPOLYCURVE" || curve.Fields[1] != "$") return false;
        var points = Items(_document.Get(curve.Fields[0]).Fields[0])
            .Select(item => Vector(item, 2).Select(v => v * _millimeters).ToArray()).ToArray();
        if (points.Length != 5 || !Near(Distance(points[0], points[4]), 0)) return false;
        double first = Distance(points[0], points[1]), second = Distance(points[1], points[2]);
        // Equal opposite sides and equal diagonals define a rectangle.
        return Near(first, Distance(points[2], points[3])) && Near(second, Distance(points[3], points[0]))
            && Near(Distance(points[0], points[2]), Distance(points[1], points[3]))
            && (Near(first, width) && Near(second, height) || Near(first, height) && Near(second, width));
    }

    private Dictionary<string, IfcEntity> Quantities(IfcEntity element, string setName, out string? problem)
    {
        var sets = _definitions[element.Id].Where(e => e.Type == "IFCELEMENTQUANTITY" && Text(e.Fields[2]) == setName).ToArray();
        var quantities = sets.Length == 1 ? References(sets[0].Fields[5]).Select(Entity).ToArray() : [];
        bool repeated = quantities.DistinctBy(e => e.Fields[0]).Count() != quantities.Length;
        problem = sets.Length == 0 ? $"{setName} ausente." : sets.Length > 1 || repeated ? $"{setName} duplicado." : null;
        return problem is null ? quantities.ToDictionary(e => Text(e.Fields[0])!) : [];
    }

    private static double? Value(Dictionary<string, IfcEntity> quantities, string name, string type, double scale) =>
        // A quantity with its own unit is not in the project unit.
        quantities.TryGetValue(name, out var e) && e.Type == type && e.Fields[2] == "$" ? Number(e.Fields[3]) * scale : null;

    private ILookup<int, IfcEntity> Relate(string type, int objects, int target) =>
        OfType(type).SelectMany(e => References(e.Fields[objects]), (e, id) => (Id: id, Target: _document.Get(e.Fields[target])))
            .ToLookup(pair => pair.Id, pair => pair.Target);

    private IEnumerable<IfcEntity> OfType(string type) => _document.Entities.Values.Where(e => e.Type == type);
    private IfcEntity Entity(int id) => _document.Get("#" + id);
    private static string? NameOf(IEnumerable<IfcEntity> related) => related.SingleOrDefault() is { } e ? Text(e.Fields[2]) : null;
    private static bool Near(double a, double b) => Math.Abs(a - b) <= ToleranceMillimeters;
    private static double Distance(double[] a, double[] b) => Math.Sqrt(Math.Pow(a[0] - b[0], 2) + Math.Pow(a[1] - b[1], 2));
}

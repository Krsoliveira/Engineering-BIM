using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using EngineeringBim.Application.Ifc;
using static EngineeringBim.Application.Ifc.IfcStepValue;

namespace EngineeringBim.Application.Features.VisualExports;

public sealed record IfcQuantityChange(int SlabId, int QuantityId, string Name, double Before, double After);
public sealed record IfcRoofQuantityCorrectionResult(string Step, IReadOnlyList<IfcQuantityChange> Changes);

/// <summary>
/// Corrects the Autodesk double area conversion on extruded, unvoided roof parts.
/// Geometry, GUIDs, parent quantities and unrelated entities remain unchanged.
/// This is a narrow IFC4 workaround, not a general IFC quantity calculator.
/// </summary>
public static class IfcRoofQuantityCorrection
{
    private const double DuplicateAreaFactor = 0.09290304; // ft² to m², applied twice upstream
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    public static IfcRoofQuantityCorrectionResult Correct(string step)
    {
        var document = IfcStepDocument.Parse(step);
        var entities = document.Entities;
        IfcEntity Get(string reference) => document.Get(reference);
        var roofs = entities.Values.Where(e => e.Type == "IFCROOF").Select(e => e.Id).ToHashSet();
        var parts = entities.Values.Where(e => e.Type == "IFCRELAGGREGATES" && roofs.Contains(Reference(e.Fields[4])))
            .SelectMany(e => References(e.Fields[5])).ToHashSet();
        var changes = new List<IfcQuantityChange>();
        var patches = new Dictionary<int, string>();
        foreach (var slab in entities.Values.Where(e => parts.Contains(e.Id) && e.Type == "IFCSLAB" && e.Fields[8] == ".ROOF."))
        {
            var sets = entities.Values.Where(e => e.Type == "IFCRELDEFINESBYPROPERTIES" && References(e.Fields[4]).Contains(slab.Id))
                .Select(e => Get(e.Fields[5])).Where(e => e.Type == "IFCELEMENTQUANTITY" && e.Fields[2] == "'Qto_SlabBaseQuantities'").ToArray();
            if (sets.Length == 0) continue;
            if (sets.Length != 1) throw new InvalidDataException("Quantitativos duplicados na parte da cobertura.");
            var quantities = References(sets[0].Fields[5]).Select(id => Get("#" + id)).ToArray();
            IfcEntity? Quantity(string name) => quantities.SingleOrDefault(e => e.Fields[0] == "'" + name + "'");
            var netArea = Quantity("NetArea");
            var grossArea = Quantity("GrossArea");
            if (netArea is null || grossArea is null) continue;
            // Leave valid data and unrelated differences untouched. Only this verified signature is corrected.
            if (!Near(Number(netArea.Fields[3]), Number(grossArea.Fields[3]) * DuplicateAreaFactor)) continue;
            if (entities.Values.Any(e => e.Type == "IFCRELVOIDSELEMENT" && Reference(e.Fields[4]) == slab.Id))
                throw new InvalidDataException("A correção de cobertura com aberturas requer validação específica.");
            double lengthUnit = document.SiUnitScale(".LENGTHUNIT.", 1), areaUnit = document.SiUnitScale(".AREAUNIT.", 2),
                volumeUnit = document.SiUnitScale(".VOLUMEUNIT.", 3);
            var shape = Get(slab.Fields[6]);
            var bodies = References(shape.Fields[2]).Select(id => Get("#" + id))
                .Where(e => e.Type == "IFCSHAPEREPRESENTATION" && e.Fields[1] == "'Body'").ToArray();
            if (bodies.Length != 1) throw new InvalidDataException("Um corpo de cobertura é necessário.");
            var items = References(bodies[0].Fields[3]).ToArray();
            if (items.Length != 1) throw new InvalidDataException("Corpo de cobertura composto não suportado na correção.");
            var solid = Get("#" + items[0]);
            if (solid.Type != "IFCEXTRUDEDAREASOLID") throw new InvalidDataException("A correção exige cobertura extrudada.");
            var profile = Get(solid.Fields[0]);
            if (profile.Type != "IFCARBITRARYCLOSEDPROFILEDEF") throw new InvalidDataException("Perfil de cobertura não suportado.");
            var curve = Get(profile.Fields[2]);
            if (curve.Type != "IFCINDEXEDPOLYCURVE" || curve.Fields[1] != "$" || curve.Fields[2] != ".F.")
                throw new InvalidDataException("A correção exige polígono fechado sem arcos.");
            var pointList = Get(curve.Fields[0]);
            if (pointList.Type != "IFCCARTESIANPOINTLIST2D") throw new InvalidDataException("Perfil 2D necessário.");
            var points = Items(pointList.Fields[0]).Select(item => Vector(item, 2)).ToArray();
            if (points.Length < 4 || !Near(points[0][0], points[^1][0]) || !Near(points[0][1], points[^1][1]))
                throw new InvalidDataException("Polígono de cobertura aberto ou degenerado.");
            double twiceArea = 0;
            for (int i = 1; i < points.Length; i++)
                twiceArea += points[i - 1][0] * points[i][1] - points[i][0] * points[i - 1][1];
            double area = Math.Abs(twiceArea) / 2 * lengthUnit * lengthUnit / areaUnit;
            var dir = Get(solid.Fields[2]);
            if (dir.Type != "IFCDIRECTION") throw new InvalidDataException("Direção de extrusão inválida.");
            var v = Vector(dir.Fields[0], 3);
            double norm = Math.Sqrt(v.Sum(x => x * x));
            double depth = Number(solid.Fields[3]);
            if (norm <= 0 || depth <= 0 || Math.Abs(v[2]) / norm < 1e-9 || area <= 0)
                throw new InvalidDataException("Extrusão de cobertura degenerada.");
            double volume = area * areaUnit * depth * lengthUnit * Math.Abs(v[2]) / norm / volumeUnit;
            if (!Near(Number(grossArea.Fields[3]), area))
                throw new InvalidDataException("A área bruta não confere com a geometria da cobertura.");
            var grossVolume = Quantity("GrossVolume") ?? throw new InvalidDataException("GrossVolume ausente.");
            var netVolume = Quantity("NetVolume") ?? throw new InvalidDataException("NetVolume ausente.");
            foreach (var q in new[] { grossVolume, netVolume })
                if (!Near(Number(q.Fields[3]), volume * DuplicateAreaFactor))
                    throw new InvalidDataException("A divergência não corresponde à dupla conversão conhecida.");
            foreach (var (q, value, type) in new[] { (netArea, area, "IFCQUANTITYAREA"),
                         (grossVolume, volume, "IFCQUANTITYVOLUME"), (netVolume, volume, "IFCQUANTITYVOLUME") })
            {
                if (q.Type != type || q.Fields[2] != "$") throw new InvalidDataException("Unidade explícita de quantitativo não suportada.");
                var owners = entities.Values.Where(e => e.Type == "IFCELEMENTQUANTITY" && References(e.Fields[5]).Contains(q.Id)).ToArray();
                if (owners.Length != 1 || entities.Values.Where(e => e.Type == "IFCRELDEFINESBYPROPERTIES" && Reference(e.Fields[5]) == owners[0].Id)
                    .SelectMany(e => References(e.Fields[4])).Distinct().Count() != 1)
                    throw new InvalidDataException("Quantitativo compartilhado não pode ser corrigido isoladamente.");
                var fields = (string[])q.Fields.Clone();
                fields[3] = StepReal(value);
                string whitespace = Regex.Match(step.Substring(q.Start, q.Length), IfcStepDocument.LeadingTrivia, RegexOptions.Singleline).Value;
                patches.Add(q.Id, whitespace + $"#{q.Id}={q.Type}({string.Join(',', fields)})");
                changes.Add(new(slab.Id, q.Id, q.Fields[0].Trim('\''), Number(q.Fields[3]), value));
            }
        }
        var output = new StringBuilder(step);
        foreach (var e in entities.Values.Where(e => patches.ContainsKey(e.Id)).OrderByDescending(e => e.Start))
            output.Remove(e.Start, e.Length).Insert(e.Start, patches[e.Id]);
        return new(output.ToString(), changes);
    }

    private static bool Near(double a, double b) => Math.Abs(a - b) <= Math.Max(1e-9, Math.Abs(b) * 1e-7);
    /// <summary>ISO 10303-21 requires a decimal point in every REAL, also before an exponent.</summary>
    private static string StepReal(double value)
    {
        string text = value.ToString("R", Invariant);
        if (text.Contains('.')) return text;
        int exponent = text.IndexOf('E');
        return exponent < 0 ? text + "." : text.Insert(exponent, ".");
    }
}

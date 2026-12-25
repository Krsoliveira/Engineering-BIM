using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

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
    private sealed record Entity(int Id, string Type, string[] Fields, int Start, int Length);
    private sealed record Slice(string Text, int Start);

    public static IfcRoofQuantityCorrectionResult Correct(string step)
    {
        ArgumentNullException.ThrowIfNull(step);
        var entities = new Dictionary<int, Entity>();
        foreach (var slice in Split(step, ';'))
        {
            var m = Regex.Match(slice.Text, @"^\s*#(\d+)\s*=\s*(IFC[A-Z0-9_]+)\s*\((.*)\)\s*$",
                RegexOptions.Singleline | RegexOptions.CultureInvariant);
            if (!m.Success) continue;
            int id = int.Parse(m.Groups[1].Value, Invariant);
            entities.Add(id, new Entity(id, m.Groups[2].Value,
                Split(m.Groups[3].Value, ',').Select(s => s.Text.Trim()).ToArray(), slice.Start, slice.Text.Length));
        }
        Entity Get(string reference) => entities.TryGetValue(Reference(reference), out var e)
            ? e : throw new InvalidDataException("Referência IFC ausente: " + reference);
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
            Entity? Quantity(string name) => quantities.SingleOrDefault(e => e.Fields[0] == "'" + name + "'");
            var netArea = Quantity("NetArea");
            var grossArea = Quantity("GrossArea");
            if (netArea is null || grossArea is null) continue;
            // Leave valid data and unrelated differences untouched. Only this verified signature is corrected.
            if (!Near(Number(netArea.Fields[3]), Number(grossArea.Fields[3]) * DuplicateAreaFactor)) continue;
            if (entities.Values.Any(e => e.Type == "IFCRELVOIDSELEMENT" && Reference(e.Fields[4]) == slab.Id))
                throw new InvalidDataException("A correção de cobertura com aberturas requer validação específica.");
            var project = entities.Values.Single(e => e.Type == "IFCPROJECT");
            var units = References(Get(project.Fields[8]).Fields[0]).Select(id => Get("#" + id)).ToArray();
            double Unit(string kind, int power)
            {
                var unit = units.SingleOrDefault(e => e.Type == "IFCSIUNIT" && e.Fields[1] == kind)
                    ?? throw new InvalidDataException("Unidade IFC não suportada: " + kind);
                string expected = power switch { 1 => ".METRE.", 2 => ".SQUARE_METRE.", _ => ".CUBIC_METRE." };
                if (unit.Fields[3] != expected)
                    throw new InvalidDataException("Unidade IFC diferente de metro SI.");
                double scale = unit.Fields[2] switch { "$" => 1, ".MILLI." => .001, ".CENTI." => .01,
                    _ => throw new InvalidDataException("Prefixo SI não suportado.") };
                return Math.Pow(scale, power);
            }
            double lengthUnit = Unit(".LENGTHUNIT.", 1), areaUnit = Unit(".AREAUNIT.", 2), volumeUnit = Unit(".VOLUMEUNIT.", 3);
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
            var points = Split(Unwrap(pointList.Fields[0]), ',').Select(s => Vector(s.Text, 2)).ToArray();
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
                string whitespace = Regex.Match(step.Substring(q.Start, q.Length), @"^\s*").Value;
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
    private static double Number(string s)
    {
        double n = double.Parse(s, NumberStyles.Float, Invariant);
        if (!double.IsFinite(n)) throw new InvalidDataException("Número IFC não finito.");
        return n;
    }
    /// <summary>ISO 10303-21 requires a decimal point in every REAL, also before an exponent.</summary>
    private static string StepReal(double value)
    {
        string text = value.ToString("R", Invariant);
        if (text.Contains('.')) return text;
        int exponent = text.IndexOf('E');
        return exponent < 0 ? text + "." : text.Insert(exponent, ".");
    }
    private static int Reference(string s) => int.Parse(s.Trim().TrimStart('#'), Invariant);
    private static IEnumerable<int> References(string s) => Split(Unwrap(s), ',').Select(x => Reference(x.Text));
    private static string Unwrap(string s)
    {
        s = s.Trim();
        if (s.Length < 2 || s[0] != '(' || s[^1] != ')') throw new InvalidDataException("Lista IFC inválida.");
        return s[1..^1];
    }
    private static double[] Vector(string s, int count)
    {
        var a = Split(Unwrap(s), ',').Select(x => Number(x.Text)).ToArray();
        if (a.Length != count) throw new InvalidDataException("Vetor IFC inválido.");
        return a;
    }
    private static IEnumerable<Slice> Split(string text, char delimiter)
    {
        int depth = 0, start = 0;
        bool quoted = false, comment = false;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (comment) { if (c == '*' && i + 1 < text.Length && text[i + 1] == '/') { comment = false; i++; } continue; }
            if (!quoted && c == '/' && i + 1 < text.Length && text[i + 1] == '*') { comment = true; i++; continue; }
            if (c == '\'') { if (quoted && i + 1 < text.Length && text[i + 1] == '\'') { i++; continue; } quoted = !quoted; }
            if (quoted) continue;
            if (c == '(') depth++;
            if (c == ')') depth--;
            if (c == delimiter && depth == 0) { yield return new(text[start..i], start); start = i + 1; }
        }
        if (quoted || comment || depth != 0) throw new InvalidDataException("STEP incompleto.");
        if (start < text.Length) yield return new(text[start..], start);
    }
}

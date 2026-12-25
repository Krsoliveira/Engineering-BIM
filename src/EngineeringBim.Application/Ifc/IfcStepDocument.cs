using System.Globalization;
using System.Text.RegularExpressions;

namespace EngineeringBim.Application.Ifc;

public sealed record IfcEntity(int Id, string Type, string[] Fields, int Start, int Length);

/// <summary>Entities of an ISO 10303-21 file. A reader for the entities used here, not a schema validator.</summary>
public sealed class IfcStepDocument
{
    // A comment before an entity must not hide it.
    internal const string LeadingTrivia = @"^(?:\s|/\*.*?\*/)*";
    private readonly Dictionary<int, IfcEntity> _entities = [];

    private IfcStepDocument() { }

    public IReadOnlyDictionary<int, IfcEntity> Entities => _entities;

    public static IfcStepDocument Parse(string step)
    {
        ArgumentNullException.ThrowIfNull(step);
        var document = new IfcStepDocument();
        foreach (var slice in IfcStepValue.Split(step, ';'))
        {
            var m = Regex.Match(slice.Text, LeadingTrivia + @"#(\d+)\s*=\s*(IFC[A-Z0-9_]+)\s*\((.*)\)\s*$",
                RegexOptions.Singleline | RegexOptions.CultureInvariant);
            if (!m.Success) continue;
            int id = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
            document._entities.Add(id, new IfcEntity(id, m.Groups[2].Value,
                IfcStepValue.Split(m.Groups[3].Value, ',').Select(s => s.Text.Trim()).ToArray(), slice.Start, slice.Text.Length));
        }
        return document;
    }

    public IfcEntity Get(string reference) => _entities.TryGetValue(IfcStepValue.Reference(reference), out var e)
        ? e : throw new InvalidDataException("Referência IFC ausente: " + reference);

    /// <summary>Factor that converts a value in the project unit to metres raised to <paramref name="power"/>.</summary>
    public double SiUnitScale(string kind, int power)
    {
        var project = _entities.Values.Single(e => e.Type == "IFCPROJECT");
        var unit = IfcStepValue.References(Get(project.Fields[8]).Fields[0]).Select(id => Get("#" + id))
            .SingleOrDefault(e => e.Type == "IFCSIUNIT" && e.Fields[1] == kind)
            ?? throw new InvalidDataException("Unidade IFC não suportada: " + kind);
        string expected = power switch { 1 => ".METRE.", 2 => ".SQUARE_METRE.", _ => ".CUBIC_METRE." };
        if (unit.Fields[3] != expected)
            throw new InvalidDataException("Unidade IFC diferente de metro SI.");
        double scale = unit.Fields[2] switch { "$" => 1, ".MILLI." => .001, ".CENTI." => .01,
            _ => throw new InvalidDataException("Prefixo SI não suportado.") };
        return Math.Pow(scale, power);
    }
}

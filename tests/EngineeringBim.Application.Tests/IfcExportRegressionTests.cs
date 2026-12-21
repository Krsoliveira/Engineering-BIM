using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class IfcExportRegressionTests
{
    private const string Sample = """
        ISO-10303-21;
        DATA;
        #1=IFCWALL('wall',$,'Parede; d''água',$);
        #2=IFCWALL('other',$,$,$);
        #3=IFCPROPERTYSINGLEVALUE('IsExternal',$,IFCBOOLEAN(.T.),$);
        #4=IFCPROPERTYSET('pset',$,'Pset_WallCommon',$,(#3));
        #5=IFCQUANTITYLENGTH('Length',$,$,5.2,$);
        #6=IFCELEMENTQUANTITY('qto',$,'Qto_WallBaseQuantities',$,$,(#5));
        #7=IFCRELDEFINESBYPROPERTIES('rel1',$,$,$,(#1),#4);
        #8=IFCRELDEFINESBYPROPERTIES('rel2',$,$,$,(#1),#6);
        ENDSEC;
        END-ISO-10303-21;
        """;

    [Fact]
    public void DetectsPropertySetsAndQuantitiesLinkedToTheSameWall()
    {
        Assert.True(IfcStepInspection.HasWallData(Sample));
    }

    [Theory]
    [InlineData("(#1),#6", "(#2),#6")]
    [InlineData("(#1),#6", "(#1),#99")]
    [InlineData("(#3));", "(#99));")]
    [InlineData("(#5));", "(#99));")]
    [InlineData("Pset_WallCommon", "OtherPropertySet")]
    [InlineData("Qto_WallBaseQuantities", "OtherQuantity")]
    public void RejectsMissingOrUnlinkedWallData(string from, string to)
    {
        Assert.Contains(from, Sample);
        Assert.False(IfcStepInspection.HasWallData(Sample.Replace(from, to, StringComparison.Ordinal)));
    }

    [Fact]
    public void AcceptsMultilineStepEntities()
    {
        var multiline = Sample.Replace("(#1),#6", "(\n#1\n),\n#6", StringComparison.Ordinal);
        Assert.True(IfcStepInspection.HasWallData(multiline));
    }

    [Fact]
    public void PilotIfcContainsLinkedWallPropertiesAndQuantities()
    {
        var path = Environment.GetEnvironmentVariable("ENGINEERING_BIM_IFC_REGRESSION_FILE");
        if (string.IsNullOrWhiteSpace(path))
        {
            Assert.Skip("Informe ENGINEERING_BIM_IFC_REGRESSION_FILE para verificar um IFC exportado do piloto.");
            return;
        }

        Assert.True(IfcStepInspection.HasWallData(File.ReadAllText(path)),
            "O IFC do piloto deve conter Pset_WallCommon e Qto_WallBaseQuantities associados à mesma parede.");
    }
}

// Inspection of the STEP entities used by the pilot, not a complete IFC schema validator.
internal static class IfcStepInspection
{
    private sealed record Entity(string Type, IReadOnlyList<string> Fields);

    private static readonly Regex EntityPattern = new(
        @"^\s*#(?<id>\d+)\s*=\s*(?<type>IFC[A-Z0-9_]+)\s*\((?<fields>.*)\)\s*$",
        RegexOptions.Singleline | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex ReferencePattern = new(@"#(\d+)", RegexOptions.CultureInvariant);

    public static bool HasWallData(string step)
    {
        var entities = new Dictionary<int, Entity>();
        foreach (var statement in Split(step, ';'))
        {
            var match = EntityPattern.Match(statement);
            if (!match.Success) continue;
            var id = int.Parse(match.Groups["id"].Value, CultureInfo.InvariantCulture);
            entities.Add(id, new Entity(match.Groups["type"].Value.ToUpperInvariant(),
                Split(match.Groups["fields"].Value, ',').ToArray()));
        }

        var propertyWalls = new HashSet<int>();
        var quantityWalls = new HashSet<int>();
        foreach (var relation in entities.Values.Where(e => e.Type == "IFCRELDEFINESBYPROPERTIES" && e.Fields.Count == 6))
        {
            var definition = References(relation.Fields[5]).ToArray();
            if (definition.Length != 1 || !entities.TryGetValue(definition[0], out var target)) continue;
            if (target.Fields.Count < 5) continue;

            var name = target.Fields[2].Trim();
            HashSet<int>? destination = null;
            string? childType = null;
            var childField = 0;
            if (target.Type == "IFCPROPERTYSET" && name == "'Pset_WallCommon'")
            {
                destination = propertyWalls;
                childType = "IFCPROPERTY";
                childField = 4;
            }
            else if (target.Type == "IFCELEMENTQUANTITY" && name == "'Qto_WallBaseQuantities'" && target.Fields.Count >= 6)
            {
                destination = quantityWalls;
                childType = "IFCQUANTITY";
                childField = 5;
            }
            if (destination is null || childType is null) continue;
            if (!References(target.Fields[childField]).Any(id =>
                entities.TryGetValue(id, out var child) && child.Type.StartsWith(childType, StringComparison.Ordinal))) continue;

            foreach (var wall in References(relation.Fields[4]))
                if (entities.TryGetValue(wall, out var element) && element.Type is "IFCWALL" or "IFCWALLSTANDARDCASE")
                    destination.Add(wall);
        }
        return propertyWalls.Overlaps(quantityWalls);
    }

    private static IEnumerable<int> References(string field) =>
        ReferencePattern.Matches(field).Select(match => int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture));

    private static IEnumerable<string> Split(string text, char delimiter)
    {
        var part = new StringBuilder();
        var depth = 0;
        var quoted = false;
        var comment = false;
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (comment)
            {
                if (c == '*' && i + 1 < text.Length && text[i + 1] == '/')
                {
                    comment = false;
                    i++;
                    part.Append(' ');
                }
                continue;
            }
            if (!quoted && c == '/' && i + 1 < text.Length && text[i + 1] == '*')
            {
                comment = true;
                i++;
                continue;
            }
            if (c == '\'')
            {
                part.Append(c);
                if (quoted && i + 1 < text.Length && text[i + 1] == '\'')
                {
                    part.Append(text[++i]);
                    continue;
                }
                quoted = !quoted;
                continue;
            }
            if (!quoted)
            {
                if (c == '(') depth++;
                if (c == ')') depth--;
                if (c == delimiter && depth == 0)
                {
                    yield return part.ToString().Trim();
                    part.Clear();
                    continue;
                }
            }
            part.Append(c);
        }
        if (part.Length > 0) yield return part.ToString().Trim();
    }
}

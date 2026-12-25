using System.Globalization;

namespace EngineeringBim.Application.Ifc;

/// <summary>Field values of an ISO 10303-21 entity.</summary>
public static class IfcStepValue
{
    internal sealed record Slice(string Text, int Start);

    public static double Number(string s)
    {
        double n = double.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture);
        if (!double.IsFinite(n)) throw new InvalidDataException("Número IFC não finito.");
        return n;
    }

    public static int Reference(string s) => int.Parse(s.Trim().TrimStart('#'), CultureInfo.InvariantCulture);

    public static IEnumerable<int> References(string s) => Items(s).Select(Reference);

    public static IEnumerable<string> Items(string s) => Split(Unwrap(s), ',').Select(x => x.Text);

    public static double[] Vector(string s, int count)
    {
        var a = Items(s).Select(Number).ToArray();
        if (a.Length != count) throw new InvalidDataException("Vetor IFC inválido.");
        return a;
    }

    private static string Unwrap(string s)
    {
        s = s.Trim();
        if (s.Length < 2 || s[0] != '(' || s[^1] != ')') throw new InvalidDataException("Lista IFC inválida.");
        return s[1..^1];
    }

    /// <summary>Splits at the delimiter, ignoring it inside strings, comments and nested lists.</summary>
    internal static IEnumerable<Slice> Split(string text, char delimiter)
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

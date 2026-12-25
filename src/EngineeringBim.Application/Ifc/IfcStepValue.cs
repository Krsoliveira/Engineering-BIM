using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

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

    /// <summary>Decodes a STEP string, or returns null for an omitted value.</summary>
    public static string? Text(string s)
    {
        s = s.Trim();
        if (s == "$") return null;
        if (s.Length < 2 || s[0] != '\'' || s[^1] != '\'') throw new InvalidDataException("Texto IFC inválido.");
        return Regex.Replace(s[1..^1], @"''|\\\\|\\S\\(.)|\\X\\([0-9A-F]{2})|\\X2\\((?:[0-9A-F]{4})+)\\X0\\", m =>
            m.Value == "''" ? "'"
            : m.Value == @"\\" ? @"\"
            : m.Groups[1].Success ? ((char)(m.Groups[1].Value[0] + 128)).ToString()
            : m.Groups[2].Success ? ((char)Convert.ToByte(m.Groups[2].Value, 16)).ToString()
            : Encoding.BigEndianUnicode.GetString(Convert.FromHexString(m.Groups[3].Value)));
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

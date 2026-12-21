using System.Buffers.Binary;
using System.Text;

namespace EngineeringBim.Application.Features.VisualExports;

public sealed record PngDimensions(int Width, int Height);

public static class ExportFileHeaders
{
    public static PngDimensions ReadPngDimensions(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        Span<byte> header = stackalloc byte[24];
        stream.ReadExactly(header);
        ReadOnlySpan<byte> signature = [137, 80, 78, 71, 13, 10, 26, 10];
        if (!header[..8].SequenceEqual(signature)
            || BinaryPrimitives.ReadUInt32BigEndian(header[8..12]) != 13
            || !header[12..16].SequenceEqual("IHDR"u8))
            throw new InvalidDataException("O arquivo não possui cabeçalho PNG válido.");

        var width = BinaryPrimitives.ReadUInt32BigEndian(header[16..20]);
        var height = BinaryPrimitives.ReadUInt32BigEndian(header[20..24]);
        if (width is 0 or > int.MaxValue || height is 0 or > int.MaxValue)
            throw new InvalidDataException("O PNG possui dimensões inválidas.");
        return new PngDimensions((int)width, (int)height);
    }

    public static bool HasIfc4Header(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        using var reader = new StreamReader(stream, Encoding.UTF8, true, 4096, leaveOpen: true);
        var buffer = new char[65536];
        var count = reader.ReadBlock(buffer, 0, buffer.Length);
        var header = new string(buffer, 0, count).TrimStart('\uFEFF', ' ', '\r', '\n', '\t');
        if (!header.StartsWith("ISO-10303-21;", StringComparison.Ordinal)) return false;
        var schemaStart = header.IndexOf("FILE_SCHEMA", StringComparison.OrdinalIgnoreCase);
        var headerEnd = header.IndexOf("ENDSEC;", StringComparison.OrdinalIgnoreCase);
        if (schemaStart < 0 || headerEnd < schemaStart) return false;
        var schemaEnd = header.IndexOf(';', schemaStart);
        if (schemaEnd < schemaStart || schemaEnd > headerEnd) return false;
        return header[schemaStart..(schemaEnd + 1)].Contains("'IFC4'", StringComparison.OrdinalIgnoreCase);
    }
}
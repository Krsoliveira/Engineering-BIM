namespace EngineeringBim.Application.Features.Spreadsheets;

/// <summary>Bytes still accepted from the whole file. The size written in the zip is not trusted.</summary>
internal sealed class ReadAllowance(long bytes)
{
    private long _remaining = bytes;

    internal void Consume(int count)
    {
        _remaining -= count;
        if (_remaining < 0) throw new InvalidOperationException("A planilha é grande demais depois de descompactada.");
    }
}

internal sealed class LimitedReadStream(Stream inner, ReadAllowance allowance) : Stream
{
    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

    public override int Read(byte[] buffer, int offset, int count)
    {
        int read = inner.Read(buffer, offset, count);
        allowance.Consume(read);
        return read;
    }

    public override void Flush() { }
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

    protected override void Dispose(bool disposing)
    {
        if (disposing) inner.Dispose();
        base.Dispose(disposing);
    }
}

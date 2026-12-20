using EngineeringBim.Application.Features.ModelInspection;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class GetModelInfoHandlerTests
{
    private sealed class Reader(Func<ModelInfo?> read) : IModelInfoReader
    {
        public ModelInfo? Read() => read();
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void PreservesDocumentAndRuntimeData(bool family, bool shared)
    {
        var expected = new ModelInfo("Ampliação", "2026.5.1", "build-01", family, shared);
        Assert.Equal(expected, new GetModelInfoHandler(new Reader(() => expected)).Execute());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void BlankTitleGetsDisplayFallback(string title)
    {
        var info = new ModelInfo(title, "2026", "build-02", false, false);
        var result = new GetModelInfoHandler(new Reader(() => info)).Execute();
        Assert.Equal(info with { DocumentTitle = "Sem título" }, result);
    }

    [Fact]
    public void ReadsOncePerExecutionAndNeverReturnsStaleData()
    {
        var calls = 0;
        var handler = new GetModelInfoHandler(new Reader(() =>
            ++calls == 1 ? new ModelInfo("Projeto", "2026", "build-03", false, false) : null));
        Assert.NotNull(handler.Execute());
        Assert.Null(handler.Execute());
        Assert.Equal(2, calls);
    }

    [Fact]
    public void ReadFailureIsDistinctFromNoDocument()
    {
        var handler = new GetModelInfoHandler(new Reader(() => throw new InvalidOperationException()));
        Assert.Throws<InvalidOperationException>(() => handler.Execute());
    }
}

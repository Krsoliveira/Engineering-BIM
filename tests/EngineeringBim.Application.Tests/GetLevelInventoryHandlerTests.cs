using EngineeringBim.Application.Features.LevelInventory;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class GetLevelInventoryHandlerTests
{
    private sealed class Reader(Func<LevelInventory?> read) : ILevelInventoryReader
    {
        public LevelInventory? Read() => read();
    }

    [Fact]
    public void SortsByProjectElevationThenId()
    {
        var levels = new[] { CreateLevel(4, 3000), CreateLevel(3, 0), CreateLevel(2, 0) };
        var handler = new GetLevelInventoryHandler(new Reader(() => new LevelInventory("Projeto", levels)));

        var result = Assert.IsType<LevelInventory>(handler.Execute());

        Assert.Equal(new long[] { 2, 3, 4 }, result.Levels.Select(level => level.Id));
        Assert.Equal("Projeto", result.DocumentTitle);
    }

    [Fact]
    public void ReadsCurrentDocumentOnEveryExecution()
    {
        var calls = 0;
        var handler = new GetLevelInventoryHandler(new Reader(() =>
            ++calls == 1 ? new LevelInventory("Projeto", Array.Empty<LevelInfo>()) : null));

        Assert.Empty(Assert.IsType<LevelInventory>(handler.Execute()).Levels);
        Assert.Null(handler.Execute());
        Assert.Equal(2, calls);
    }

    [Fact]
    public void PropagatesReaderFailure()
    {
        var handler = new GetLevelInventoryHandler(new Reader(() => throw new InvalidOperationException()));
        Assert.Throws<InvalidOperationException>(() => handler.Execute());
    }

    private static LevelInfo CreateLevel(long id, double elevation) =>
        new(id, $"Nível {id}", elevation, elevation, Array.Empty<LevelPlan>(), 0, 0, 0);
}
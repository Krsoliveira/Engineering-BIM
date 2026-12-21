namespace EngineeringBim.Application.Features.LevelInventory;

public sealed class GetLevelInventoryHandler(ILevelInventoryReader reader)
{
    private readonly ILevelInventoryReader _reader = reader ?? throw new ArgumentNullException(nameof(reader));

    public LevelInventory? Execute()
    {
        var inventory = _reader.Read();
        return inventory is null ? null : inventory with
        {
            Levels = inventory.Levels.OrderBy(level => level.ProjectElevationMillimeters)
                .ThenBy(level => level.Id).ToArray()
        };
    }
}
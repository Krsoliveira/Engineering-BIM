using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace EngineeringBim.Revit.WallPlanning;

// O UniqueId do dono distingue a parede criada pelo plugin de uma cópia, que leva a marca junto.
internal static class ManagedWallStorage
{
    private static readonly Guid SchemaId = new("ac5356c8-5d3d-45e4-bfe3-9be43fb589ee");
    private const string SchemaName = "EngineeringBimManagedWall";
    private const string KeyField = "WallKey";
    private const string OwnerField = "OwnerUniqueId";

    internal static Schema? FindSchema()
    {
        var schema = Schema.Lookup(SchemaId);
        if (schema is not null && (schema.SchemaName != SchemaName
            || schema.GetField(KeyField) is null || schema.GetField(OwnerField) is null))
            throw new InvalidOperationException("O esquema de identificação das paredes é incompatível.");
        return schema;
    }

    internal static Schema GetOrCreateSchema()
    {
        var existing = FindSchema();
        if (existing is not null) return existing;

        var builder = new SchemaBuilder(SchemaId);
        builder.SetSchemaName(SchemaName);
        builder.SetReadAccessLevel(AccessLevel.Public);
        builder.SetWriteAccessLevel(AccessLevel.Public);
        builder.AddSimpleField(KeyField, typeof(string));
        builder.AddSimpleField(OwnerField, typeof(string));
        return builder.Finish();
    }

    internal static string? ReadKey(Wall wall, Schema? schema)
    {
        if (schema is null) return null;
        using var entity = wall.GetEntity(schema);
        return entity.IsValid() && entity.Get<string>(OwnerField) == wall.UniqueId ? entity.Get<string>(KeyField) : null;
    }

    internal static void Mark(Wall wall, string key, Schema schema)
    {
        using var entity = new Entity(schema);
        entity.Set(KeyField, key);
        entity.Set(OwnerField, wall.UniqueId);
        wall.SetEntity(entity);
    }
}

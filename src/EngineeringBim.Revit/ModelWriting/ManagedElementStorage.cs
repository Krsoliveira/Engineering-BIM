using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace EngineeringBim.Revit.ModelWriting;

// O UniqueId do dono distingue o elemento criado pelo plugin de uma cópia, que leva a marca junto.
// Identificador, nome e campos ficam gravados nos modelos: mudar qualquer um deles perde o que já foi criado.
internal sealed class ManagedElementStorage
{
    internal static readonly ManagedElementStorage Walls = new("ac5356c8-5d3d-45e4-bfe3-9be43fb589ee", "EngineeringBimManagedWall", "WallKey", "das paredes");
    internal static readonly ManagedElementStorage Floors = new("83b9187b-a7ce-4c19-9dae-906e30522416", "EngineeringBimManagedFloor", "FloorKey", "dos pisos");
    internal static readonly ManagedElementStorage StoryViews = new("8976d3f6-9d26-4932-a8c8-95a960374998", "EngineeringBimManagedStoryView", "ViewKey", "das vistas por pavimento");
    private const string OwnerField = "OwnerUniqueId";

    private readonly Guid _schemaId;
    private readonly string _schemaName, _keyField, _elements;

    private ManagedElementStorage(string schemaId, string schemaName, string keyField, string elements) =>
        (_schemaId, _schemaName, _keyField, _elements) = (new(schemaId), schemaName, keyField, elements);

    internal Schema? FindSchema()
    {
        var schema = Schema.Lookup(_schemaId);
        if (schema is not null && (schema.SchemaName != _schemaName
            || schema.GetField(_keyField) is null || schema.GetField(OwnerField) is null))
            throw new InvalidOperationException($"O esquema de identificação {_elements} é incompatível.");
        return schema;
    }

    internal Schema GetOrCreateSchema()
    {
        var existing = FindSchema();
        if (existing is not null) return existing;

        var builder = new SchemaBuilder(_schemaId);
        builder.SetSchemaName(_schemaName);
        builder.SetReadAccessLevel(AccessLevel.Public);
        builder.SetWriteAccessLevel(AccessLevel.Public);
        builder.AddSimpleField(_keyField, typeof(string));
        builder.AddSimpleField(OwnerField, typeof(string));
        return builder.Finish();
    }

    internal string? ReadKey(Element element, Schema? schema)
    {
        if (schema is null) return null;
        using var entity = element.GetEntity(schema);
        return entity.IsValid() && entity.Get<string>(OwnerField) == element.UniqueId ? entity.Get<string>(_keyField) : null;
    }

    internal void Mark(Element element, string key, Schema schema)
    {
        using var entity = new Entity(schema);
        entity.Set(_keyField, key);
        entity.Set(OwnerField, element.UniqueId);
        element.SetEntity(entity);
    }
}

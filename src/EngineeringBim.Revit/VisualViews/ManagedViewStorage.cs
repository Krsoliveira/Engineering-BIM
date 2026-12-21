using Autodesk.Revit.DB;
using View = Autodesk.Revit.DB.View;
using Autodesk.Revit.DB.ExtensibleStorage;
using EngineeringBim.Application.Features.VisualViews;

namespace EngineeringBim.Revit.VisualViews;

internal static class ManagedViewStorage
{
    private static readonly Guid SchemaId = new("f3337502-096a-44e8-ab41-24f6f05562e8");
    private const string SchemaName = "EngineeringBimManagedView";
    private const string KeyField = "ViewKey";
    private const string OwnerField = "OwnerUniqueId";

    internal static Schema? FindSchema()
    {
        var schema = Schema.Lookup(SchemaId);
        if (schema is not null && (schema.SchemaName != SchemaName
            || schema.GetField(KeyField) is null || schema.GetField(OwnerField) is null))
            throw new InvalidOperationException("O esquema de identificação das vistas é incompatível.");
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

    internal static string? ReadKey(View view, Schema? schema)
    {
        if (schema is null || view is not View3D || view.IsTemplate) return null;
        using var entity = view.GetEntity(schema);
        if (!entity.IsValid() || entity.Get<string>(OwnerField) != view.UniqueId) return null;
        var key = entity.Get<string>(KeyField);
        return key is "V01" or "V02" ? key : null;
    }

    internal static void Mark(View view, VisualViewDefinition definition, Schema schema)
    {
        using var entity = new Entity(schema);
        entity.Set(KeyField, definition.Id);
        entity.Set(OwnerField, view.UniqueId);
        view.SetEntity(entity);
    }
}

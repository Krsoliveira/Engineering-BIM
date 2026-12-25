using Autodesk.Revit.DB;
using EngineeringBim.Application.Features.ModelWriting;

namespace EngineeringBim.Revit.ModelWriting;

internal static class RevitModelWriting
{
    internal static void EnsureWritable(Document? document)
    {
        if (ModelWriteGuard.GetRefusal(ReadState(document)) is { } refusal)
            throw new InvalidOperationException(refusal);
    }

    private static ModelWriteState ReadState(Document? document)
    {
        // As demais propriedades não podem ser lidas em um documento fechado.
        if (document is null || !document.IsValidObject)
            return new ModelWriteState(false, false, false, false, false, false);
        return new ModelWriteState(
            IsAvailable: true,
            IsFamily: document.IsFamilyDocument,
            IsLinked: document.IsLinked,
            IsReadOnly: document.IsReadOnly,
            HasOpenTransaction: document.IsModifiable,
            IsWorkshared: document.IsWorkshared);
    }
}

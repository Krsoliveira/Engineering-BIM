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

    // Reverte depois de uma falha. O chamador relança a causa quando a reversão termina.
    internal static void RollBackOrWarn(Transaction transaction, Exception cause)
    {
        TransactionStatus status;
        try
        {
            status = transaction.GetStatus();
            if (status == TransactionStatus.Started) status = transaction.RollBack();
        }
        catch (Exception rollbackError)
        {
            throw new InvalidOperationException(DescribeIncompleteRollback(rollbackError.Message, cause),
                new AggregateException(cause, rollbackError));
        }
        if (status != TransactionStatus.RolledBack)
            throw new InvalidOperationException(DescribeIncompleteRollback(status.ToString(), cause), cause);
    }

    private static string DescribeIncompleteRollback(string detail, Exception cause) =>
        $"A reversão não foi confirmada ({detail}). Não salve o modelo. Causa inicial: {cause.Message}";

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

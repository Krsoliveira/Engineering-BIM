using EngineeringBim.Application.Features.ModelWriting;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class ModelWriteGuardTests
{
    private static readonly ModelWriteState Writable = new(
        IsAvailable: true, IsFamily: false, IsLinked: false,
        IsReadOnly: false, HasOpenTransaction: false, IsWorkshared: false);

    [Fact]
    public void EditableProjectIsAccepted() => Assert.Null(ModelWriteGuard.GetRefusal(Writable));

    [Fact]
    public void UnavailableDocumentIsRefused() =>
        AssertRefused(Writable with { IsAvailable = false }, "Abra um projeto");

    [Fact]
    public void FamilyIsRefused() => AssertRefused(Writable with { IsFamily = true }, "família");

    [Fact]
    public void LinkedDocumentIsRefused() => AssertRefused(Writable with { IsLinked = true }, "vinculado");

    [Fact]
    public void ReadOnlyDocumentIsRefused() => AssertRefused(Writable with { IsReadOnly = true }, "somente leitura");

    [Fact]
    public void OpenTransactionIsRefused() =>
        AssertRefused(Writable with { HasOpenTransaction = true }, "transação aberta");

    [Fact]
    public void WorksharedModelIsRefused() =>
        AssertRefused(Writable with { IsWorkshared = true }, "compartilhamento de trabalho");

    [Fact]
    public void MissingStateIsRejected() =>
        Assert.Throws<ArgumentNullException>(() => ModelWriteGuard.GetRefusal(null!));

    private static void AssertRefused(ModelWriteState state, string expectedReason) =>
        Assert.Contains(expectedReason, ModelWriteGuard.GetRefusal(state), StringComparison.Ordinal);
}

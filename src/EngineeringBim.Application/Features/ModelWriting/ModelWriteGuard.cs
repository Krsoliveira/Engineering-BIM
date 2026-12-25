namespace EngineeringBim.Application.Features.ModelWriting;

public sealed record ModelWriteState(
    bool IsAvailable,
    bool IsFamily,
    bool IsLinked,
    bool IsReadOnly,
    bool HasOpenTransaction,
    bool IsWorkshared);

// Regras 2 e 3 do ADR-027 para comandos que criam ou atualizam elementos no modelo.
public static class ModelWriteGuard
{
    public static string? GetRefusal(ModelWriteState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (!state.IsAvailable) return "Abra um projeto válido e editável.";
        if (state.IsFamily) return "O documento é uma família. Abra um projeto.";
        if (state.IsLinked) return "O documento é um modelo vinculado. Abra o projeto diretamente.";
        if (state.IsReadOnly) return "O projeto está aberto como somente leitura.";
        if (state.HasOpenTransaction) return "Há uma transação aberta no projeto. Conclua a operação em andamento e tente novamente.";
        if (state.IsWorkshared)
            return "O projeto usa compartilhamento de trabalho, que ainda não foi validado para este comando. Nenhuma alteração foi feita.";
        return null;
    }
}

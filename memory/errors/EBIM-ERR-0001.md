# Erro | CS1705 ao compilar para .NET 8 com as DLLs do Revit 2026.5.1

## Metadados para o índice

```json
{
  "id": "EBIM-ERR-0001",
  "type": "error",
  "path": "errors/EBIM-ERR-0001.md",
  "status": "FIXED",
  "title": "CS1705 ao compilar para .NET 8 com as DLLs do Revit 2026.5.1",
  "stage": "FND-004.C",
  "category": "compatibilidade",
  "context": "Projeto experimental com net8.0-windows e Revit 2026.5.1",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "dotnet",
    "CS1705"
  ],
  "evidence": [
    "../documentation/CHANGELOG.md",
    "../documentation/Matriz-Compatibilidade.md"
  ],
  "relatedDecisions": [
    "ADR-004"
  ],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [
    "EBIM-LES-0001"
  ],
  "relatedRegressions": [
    "EBIM-REG-0001"
  ],
  "severity": "HIGH",
  "nonObvious": true
}
```

## Diagnóstico

Em FND-004.C, o projeto experimental deveria compilar com as referências locais RevitAPI.dll e RevitAPIUI.dll. A compilação para `net8.0-windows` falhou com CS1705 e bloqueou a integração. As DLLs da build 2026.5.1 exigiam System.Runtime 10.

Para reproduzir sob autorização específica, referenciar essas DLLs no experimento com o alvo original e verificar o diagnóstico CS1705. Em FND-004.C.1, a integração passou para `net10.0-windows`, C# 14 e x64. O histórico registra compilação bem-sucedida após a correção.

A cada mudança de build, conferir a versão de System.Runtime exigida pelas duas DLLs antes de escolher o alvo. A conclusão é específica da build examinada. A regressão deve comparar o resultado original com a compilação corrigida.

Nenhuma ocorrência anterior com ID foi identificada no índice consultado.

## Encerramento

- [x] Causa, reprodução e correção documentadas.
- [ ] Revisar a lição e vincular o teste com evidências da falha original e da aprovação após a correção.
- [ ] Conferir os vínculos recíprocos e as evidências antes de encerrar.

## Revisão

Fontes de FND-004.C em [CHANGELOG.md](../../documentation/CHANGELOG.md), [Matriz-Compatibilidade.md](../../documentation/Matriz-Compatibilidade.md). Decisão relacionada [ADR-004](../../governance/decisions/ADR-001-015.md).

Em 2026-12-18, o assistente conferiu as fontes documentais sem repetir o experimento. As datas dos metadados indicam a criação e revisão do registro. Severidade proposta para revisão. A correção histórica aguarda validação de regressão. No MEM-003.C.5.B.1, foram conferidos os vínculos recíprocos com [EBIM-LES-0001](../lessons/EBIM-LES-0001.md) e [EBIM-REG-0001](../regressions/EBIM-REG-0001.md). A lição permanece em rascunho e a regressão aguarda execução autorizada.

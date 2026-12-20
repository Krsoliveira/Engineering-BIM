# Teste de regressão | Compatibilidade das DLLs do Revit 2026.5.1 com o alvo .NET

## Metadados para o índice

```json
{
  "id": "EBIM-REG-0001",
  "type": "regression",
  "path": "regressions/EBIM-REG-0001.md",
  "status": "PLANNED",
  "title": "Compatibilidade das DLLs do Revit 2026.5.1 com o alvo .NET",
  "stage": "MEM-003.B.3",
  "category": "compatibilidade",
  "context": "FND-004.C e FND-004.C.1, Revit 2026.5.1, x64",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "dotnet",
    "CS1705"
  ],
  "evidence": [],
  "relatedDecisions": [
    "ADR-004"
  ],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0001"
  ],
  "relatedLessons": [
    "EBIM-LES-0001"
  ],
  "relatedRegressions": [],
  "mode": "MANUAL",
  "testRef": "EBIM-REG-0001 — Compatibilidade das DLLs do Revit 2026.5.1 com o alvo .NET"
}
```

## Caso reproduzível

**Planejado. Execução pendente de autorização específica.**

Em FND-004.C, o alvo `net8.0-windows` gerou CS1705 porque as DLLs exigiam System.Runtime 10. O histórico de FND-004.C.1 registra compilação bem-sucedida com `net10.0-windows`, C# 14 e x64. Uma mudança de build pode alterar essa compatibilidade.

### Preparação

Obter autorização para preparar e compilar o experimento isolado no disco D. Confirmar o SDK local, o cache NuGet no D e a disponibilidade dos pacotes de referência dos dois alvos. Usar o mesmo código experimental que consome a API, sem modificar a solução principal. Manter as referências Autodesk com `Private=false`.

### Procedimento e critérios

1. Registrar data, versão do SDK, build do Revit e versões de System.Runtime referenciadas por RevitAPI.dll e RevitAPIUI.dll. Confirmar a build 2026.5.1 e System.Runtime 10 em ambas. Se divergirem, documentar a diferença e suspender a comparação histórica.
2. Compilar em Release para `net8.0-windows` e registrar código de saída e diagnóstico. Exigir saída de erro com CS1705 relativo à incompatibilidade de System.Runtime. Uma dependência ausente não comprova essa falha.
3. Repetir para `net10.0-windows`, mantendo código, DLLs, SDK, C# 14 e x64 constantes e saídas separadas. Exigir saída zero, zero erros e geração do assembly esperado.
4. Aprovar apenas com evidências dos dois resultados. Se o alvo corrigido falhar, registrar os diagnósticos. Se faltar um pré-requisito, registrar o impedimento.

Não abrir o Revit, registrar o plugin ou distribuir DLLs. Limitar eventual limpeza aos arquivos gerados pelo experimento e somente com autorização.

## Rastreabilidade

Consultar [EBIM-ERR-0001](../errors/EBIM-ERR-0001.md) e [EBIM-LES-0001](../lessons/EBIM-LES-0001.md). Consultar a [matriz de compatibilidade](../../documentation/Matriz-Compatibilidade.md) e a [ADR-004](../../governance/decisions/ADR-001-015.md). O modo manual permite conferir as DLLs locais e interpretar a origem do diagnóstico.

## Revisão

Em 18/12/2026, o assistente revisou o protocolo com base no erro e na lição. Nenhuma execução realizada nesta etapa. Após execução autorizada, registrar data, ambiente, alteração avaliada, resultado por passo e referências às evidências. Revisar os vínculos inversos antes do encerramento.

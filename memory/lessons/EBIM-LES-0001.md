# Lição | Conferir as dependências das DLLs do Revit antes de escolher o alvo .NET

## Metadados para o índice

```json
{
  "id": "EBIM-LES-0001",
  "type": "lesson",
  "path": "lessons/EBIM-LES-0001.md",
  "status": "DRAFT",
  "title": "Conferir as dependências das DLLs do Revit antes de escolher o alvo .NET",
  "stage": "FND-004.C",
  "category": "compatibilidade",
  "context": "Revit 2026.5.1, RevitAPI.dll e RevitAPIUI.dll",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "dotnet",
    "CS1705"
  ],
  "evidence": [
    "errors/EBIM-ERR-0001.md"
  ],
  "relatedDecisions": [
    "ADR-004"
  ],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0001"
  ],
  "relatedLessons": [],
  "relatedRegressions": [
    "EBIM-REG-0001"
  ]
}
```

## Aprendizado

Em FND-004.C, a escolha de `net8.0-windows` deixou o projeto experimental incompatível com as DLLs do Revit 2026.5.1. A referência a System.Runtime 10 nas DLLs permitia antecipar a falha CS1705 antes da compilação.

Em FND-004.C.1, a integração compilou com `net10.0-windows`, C# 14 e x64. Essa conclusão vale para a build examinada. Outras builds exigem nova conferência, mesmo dentro do mesmo ano do Revit.

## Prevenção

1. Ao preparar ou atualizar a integração, identifique a build instalada e os caminhos de RevitAPI.dll e RevitAPIUI.dll usados pelo projeto.
2. Confira a versão de System.Runtime referenciada por cada DLL e compare com a versão disponível no framework de destino. Se houver divergência, investigue antes de alterar a configuração.
3. Na regressão autorizada, mantenha as mesmas DLLs e compare o CS1705 no alvo original com a compilação bem-sucedida no alvo corrigido. Registre os dois resultados. O carregamento do plugin exige validação própria.

## Revisão

Origem em [EBIM-ERR-0001](../errors/EBIM-ERR-0001.md). Consultar a [matriz de compatibilidade](../../documentation/Matriz-Compatibilidade.md) e a [ADR-004](../../governance/decisions/ADR-001-015.md).

Em 18/12/2026, o assistente conferiu a lição com o registro de origem durante MEM-003.B.2. A compilação citada é histórica. No MEM-003.C.5.B.1, foram conferidos os vínculos recíprocos com EBIM-ERR-0001 e com o protocolo [EBIM-REG-0001](../regressions/EBIM-REG-0001.md). A regressão continua planejada. Revisar a lição após a execução autorizada e a análise das evidências. A lição permanece em rascunho.

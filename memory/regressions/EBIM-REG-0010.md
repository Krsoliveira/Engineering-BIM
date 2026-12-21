# Teste de regressão | Cota extrema aceita na criação de níveis

## Metadados para o índice

```json
{
  "id": "EBIM-REG-0010",
  "type": "regression",
  "path": "regressions/EBIM-REG-0010.md",
  "status": "PASSED",
  "title": "Regressão manual — Cota extrema aceita na criação de níveis",
  "stage": "Níveis / issue 17",
  "category": "integração Revit",
  "context": "Revit 2026.5.10.38, cópia descartável do RES-001",
  "createdOn": "2026-12-21",
  "updatedOn": "2026-12-21",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "níveis",
    "regressão"
  ],
  "evidence": [
    "../src/EngineeringBim.Revit/LevelPlanning/RevitLevelPlanService.cs",
    "../src/EngineeringBim.Revit.Host/Commands/ApplyLevelPlanCommand.cs"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0010"
  ],
  "relatedLessons": [
    "EBIM-LES-0010"
  ],
  "relatedRegressions": [],
  "mode": "MANUAL",
  "testRef": "memory/regressions/EBIM-REG-0010.md"
}
```

## Caso reproduzível e evidência

Em uma cópia RES-001, propor Nível temporário A a 6000 mm seguido de Nível inválido B a 1e30 mm, sem plantas. Confirmar a operação. Esperado rejeitar a segunda cota e reverter toda a transação. Consultar Inventário de níveis e confirmar apenas o nível inicial. Em 21/12/2026 o comando rejeitou a segunda cota e o inventário mostrou somente um nível. Fechar a cópia sem salvar.

## Revalidação da compilação final

Na cópia RES-001-revalidacao-niveis, após criar o segundo pavimento de teste, a proposta com um nível temporário e uma cota extrema foi rejeitada. O inventário e uma consulta independente confirmaram apenas os dois níveis anteriores e a planta associada. O Revit foi fechado sem salvar.

## Limites

Resultado observado apenas na cópia e versão especificadas. O estado de revisão permanece DRAFT.
# Lição | Cota extrema aceita na criação de níveis

## Metadados para o índice

```json
{
  "id": "EBIM-LES-0010",
  "type": "lesson",
  "path": "lessons/EBIM-LES-0010.md",
  "status": "DRAFT",
  "title": "Cota extrema aceita na criação de níveis",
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
  "relatedLessons": [],
  "relatedRegressions": [
    "EBIM-REG-0010"
  ]
}
```

## Aprendizado e prevenção

Valide cotas de criação contra os limites da API e confira a reversão quando uma falha ocorre após mudanças dentro de uma transação.

## Limites

Resultado observado apenas na cópia e versão especificadas. O estado de revisão permanece DRAFT.
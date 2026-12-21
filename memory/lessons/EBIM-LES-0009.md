# Lição | Documento ativo recusado na criação de níveis

## Metadados para o índice

```json
{
  "id": "EBIM-LES-0009",
  "type": "lesson",
  "path": "lessons/EBIM-LES-0009.md",
  "status": "DRAFT",
  "title": "Documento ativo recusado na criação de níveis",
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
    "EBIM-ERR-0009"
  ],
  "relatedLessons": [],
  "relatedRegressions": [
    "EBIM-REG-0009"
  ]
}
```

## Aprendizado e prevenção

Compare documentos Revit com Equals e revalide o documento ativo após confirmações. Cubra o fluxo pelo botão real em uma cópia.

## Limites

Resultado observado apenas na cópia e versão especificadas. O estado de revisão permanece DRAFT.
# Erro | Cota extrema aceita na criação de níveis

## Metadados para o índice

```json
{
  "id": "EBIM-ERR-0010",
  "type": "error",
  "path": "errors/EBIM-ERR-0010.md",
  "status": "INVESTIGATING",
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
  "relatedErrors": [],
  "relatedLessons": [
    "EBIM-LES-0010"
  ],
  "relatedRegressions": [
    "EBIM-REG-0010"
  ],
  "severity": "MEDIUM",
  "nonObvious": true
}
```

## Diagnóstico

O Revit aceitou um nível com cota 1e30 mm e concluiu a transação na cópia de teste. O comando passou a validar a cota usando XYZ.IsWithinLengthLimits. O arquivo foi fechado sem salvar.

## Limites

Resultado observado apenas na cópia e versão especificadas. O estado de revisão permanece DRAFT.
# Erro | Documento ativo recusado na criação de níveis

## Metadados para o índice

```json
{
  "id": "EBIM-ERR-0009",
  "type": "error",
  "path": "errors/EBIM-ERR-0009.md",
  "status": "INVESTIGATING",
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
  "relatedErrors": [],
  "relatedLessons": [
    "EBIM-LES-0009"
  ],
  "relatedRegressions": [
    "EBIM-REG-0009"
  ],
  "severity": "MEDIUM",
  "nonObvious": true
}
```

## Diagnóstico

A comparação de referências do documento retornou desigual para objetos que representavam o mesmo documento ativo. O comando falhou antes da transação. Após a correção para Equals, a criação e a repetição passaram no Revit 2026.5.10.38 em uma cópia.

## Limites

Resultado observado apenas na cópia e versão especificadas. O estado de revisão permanece DRAFT.
# Teste de regressão | Documento ativo recusado na criação de níveis

## Metadados para o índice

```json
{
  "id": "EBIM-REG-0009",
  "type": "regression",
  "path": "regressions/EBIM-REG-0009.md",
  "status": "PASSED",
  "title": "Regressão manual — Documento ativo recusado na criação de níveis",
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
  "relatedLessons": [
    "EBIM-LES-0009"
  ],
  "relatedRegressions": [],
  "mode": "MANUAL",
  "testRef": "memory/regressions/EBIM-REG-0009.md"
}
```

## Caso reproduzível e evidência

Em uma cópia RES-001, executar Criar níveis e plantas com Nível 1 a 0 mm e Nível 2 – Teste a 3000 mm. Esperado na primeira execução 1 nível criado, 1 planta criada e 1 nível reutilizado. Repetir e confirmar 0 níveis e 0 plantas criados, com 2 níveis reutilizados. Em 21/12/2026 os dois resultados foram observados. A falha inicial recusou o projeto válido. Fechar a cópia sem salvar.

## Revalidação da compilação final

Na cópia RES-001-revalidacao-niveis, a compilação final criou um nível e uma planta e reutilizou um nível. Na segunda execução, criou zero níveis e zero plantas e reutilizou dois níveis. O Revit foi fechado sem salvar e o hash do RVT coincidiu com o da origem.

## Limites

Resultado observado apenas na cópia e versão especificadas. O estado de revisão permanece DRAFT.
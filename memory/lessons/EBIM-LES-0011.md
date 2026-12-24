# Lição | Verificar parâmetros opcionais e manter rastreabilidade externa dos recortes

## Metadados para o índice

```json
{
  "id": "EBIM-LES-0011",
  "type": "lesson",
  "path": "lessons/EBIM-LES-0011.md",
  "status": "DRAFT",
  "title": "Verificar parâmetros opcionais e manter rastreabilidade externa dos recortes",
  "stage": "VIS-004 / correção do RES-001",
  "category": "integração Revit",
  "context": "Revit 26.5.10.38, pyRevit IronPython 2.7.12, nova cópia no disco D",
  "createdOn": "2026-12-23",
  "updatedOn": "2026-12-23",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "opening",
    "parametros",
    "rastreabilidade"
  ],
  "evidence": [
    "../../sandbox/RES001-correcao-20261223-195806/resultado-e-proposta.md",
    "../../sandbox/RES001-correcao-20261223-195806/regressao-opening.json"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-OBS-0011"
  ],
  "relatedErrors": [
    "EBIM-ERR-0011"
  ],
  "relatedLessons": [],
  "relatedRegressions": [
    "EBIM-REG-0011"
  ]
}
```

## Registro e verificação

DB.Opening não deve ser tratado como FamilyInstance ou parede quanto aos parâmetros disponíveis. Conferir get_Parameter antes de Set. Quando não existe campo adequado, preservar o vínculo entre IDs de origem e novos IDs em uma entrada/saída externa da execução, em vez de pressupor Comments. Exigir simulação, documento ativo por caminho e confirmação das relações de hospedagem. A recomendação se limita ao cenário testado e permanece DRAFT.

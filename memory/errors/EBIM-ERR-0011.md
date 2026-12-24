# Erro | Parâmetro Comments ausente em Opening no script de correção

## Metadados para o índice

```json
{
  "id": "EBIM-ERR-0011",
  "type": "error",
  "path": "errors/EBIM-ERR-0011.md",
  "status": "INVESTIGATING",
  "title": "Parâmetro Comments ausente em Opening no script de correção",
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
  "relatedErrors": [],
  "relatedLessons": [
    "EBIM-LES-0011"
  ],
  "relatedRegressions": [
    "EBIM-REG-0011"
  ],
  "severity": "LOW",
  "nonObvious": true
}
```

## Registro e verificação

A chamada get_Parameter(ALL_MODEL_INSTANCE_COMMENTS).Set falhou com AttributeError na simulação 412b8c8acdf6 porque DB.Opening não oferece esse parâmetro no modelo testado. O dry run reverteu a transação e não alterou o modelo. Causa confirmada no cenário: pressupor parâmetro disponível para todo elemento. A correção usa um arquivo externo com sourceId, newId e hostId, sem criar parâmetros ou schema no RVT. A regressão 6e8c739ac78a confirmou ausência do parâmetro, rejeição da chamada sem proteção, vínculo dos seis recortes e serialização numérica. Encerramento do erro aguarda revisão/autorização; o estado permanece INVESTIGATING.

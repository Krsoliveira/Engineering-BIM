# Teste de regressão | Verificar ausência de Comments e mapeamento externo dos seis Opening

## Metadados para o índice

```json
{
  "id": "EBIM-REG-0011",
  "type": "regression",
  "path": "regressions/EBIM-REG-0011.md",
  "status": "PASSED",
  "title": "Verificar ausência de Comments e mapeamento externo dos seis Opening",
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
  "relatedLessons": [
    "EBIM-LES-0011"
  ],
  "relatedRegressions": [],
  "mode": "AUTOMATED",
  "testRef": "../../sandbox/RES001-correcao-20261223-195806/regressao-opening.py"
}
```

## Registro e verificação

Executar regressao-opening.py em modo query na cópia identificada pelo caminho. O protocolo consulta os seis IDs de resultado-divisorias-vaos.json, valida DB.Opening e hostId, confirma parâmetro Comments ausente, reproduz e captura o AttributeError da chamada sem proteção e serializa o mapeamento numérico. Critério: seis pares válidos, missingCommentsGuard=true e numericJsonSerializes=true, sem alterações no modelo. Passou no run 6e8c739ac78a em 23/12/2026, Revit 26.5.10.38 e IronPython 2.7.12. Evidência em regressao-opening.json. Não é teste de persistência geral de strings localizadas.

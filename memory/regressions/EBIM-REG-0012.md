# Teste de regressão | Protocolo de diagnóstico da serialização localizada no inventário

## Metadados para o índice

```json
{
  "id": "EBIM-REG-0012",
  "type": "regression",
  "path": "regressions/EBIM-REG-0012.md",
  "status": "PLANNED",
  "title": "Protocolo de diagnóstico da serialização localizada no inventário",
  "stage": "VIS-004 / correção do RES-001",
  "category": "diagnóstico de interoperabilidade",
  "context": "Revit 26.5.10.38, pyRevit IronPython 2.7.12, nova cópia no disco D",
  "createdOn": "2026-12-23",
  "updatedOn": "2026-12-23",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "ironpython",
    "serializacao",
    "codificacao"
  ],
  "evidence": [
    "../../sandbox/RES001-correcao-20261223-195806/falha-serializacao-inventario.json",
    "../../sandbox/RES001-correcao-20261223-195806/resultado-e-proposta.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-OBS-0011"
  ],
  "relatedErrors": [
    "EBIM-ERR-0012"
  ],
  "relatedLessons": [
    "EBIM-LES-0012"
  ],
  "relatedRegressions": [],
  "mode": "MANUAL",
  "testRef": "memory/regressions/EBIM-REG-0012.md"
}
```

## Registro e verificação

Protocolo proposto, ainda não executado. Em cópia autorizada e consulta sem mudanças, reproduzir o payload localizado do run 16c21ddd27ea, registrar os tipos Python/.NET de cada campo que falha e a codificação efetiva. Verificar que o inventário numérico continua serializável. Após corrigir a normalização com origem comprovada, exigir round-trip JSON preservando acentos e metadados. Critério futuro: reprodução anterior falha, versão corrigida passa e não modifica o modelo. O inventário numérico atual não substitui esse teste de textos localizados.

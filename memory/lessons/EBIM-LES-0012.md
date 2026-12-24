# Lição | Validar tipos e codificação antes de serializar dados localizados

## Metadados para o índice

```json
{
  "id": "EBIM-LES-0012",
  "type": "lesson",
  "path": "lessons/EBIM-LES-0012.md",
  "status": "DRAFT",
  "title": "Validar tipos e codificação antes de serializar dados localizados",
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
  "relatedLessons": [],
  "relatedRegressions": [
    "EBIM-REG-0012"
  ]
}
```

## Registro e verificação

Não presumir que todos os textos retornados por interop no IronPython já sejam unicode Python ou bytes UTF-8. Validar os tipos e a codificação antes de json.dump. Para diagnóstico geométrico, priorizar payload numérico e identificadores estáveis quando os nomes não são necessários. O contorno numérico não comprova correção da serialização geral de textos; não escolher cp1252 ou outro codec sem confirmar a origem.

# Erro | Falha de serialização de nomes localizados no inventário IronPython

## Metadados para o índice

```json
{
  "id": "EBIM-ERR-0012",
  "type": "error",
  "path": "errors/EBIM-ERR-0012.md",
  "status": "INVESTIGATING",
  "title": "Falha de serialização de nomes localizados no inventário IronPython",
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
  "relatedErrors": [],
  "relatedLessons": [
    "EBIM-LES-0012"
  ],
  "relatedRegressions": [
    "EBIM-REG-0012"
  ],
  "severity": "LOW",
  "nonObvious": true
}
```

## Registro e verificação

A consulta 16c21ddd27ea falhou com UnicodeDecodeError ao serializar dados localizados no json.dump. A normalização inicial não resolveu todos os valores retornados. Nenhum elemento foi alterado. O inventário numérico, sem nomes e parâmetros localizados, permitiu concluir o diagnóstico. A causa completa, incluindo tipos Python/.NET envolvidos e codec de origem, permanece em investigação. Não afirmar que a serialização geral de nomes foi corrigida.

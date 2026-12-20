# Erro | O esquema aceita encerrar um erro não óbvio com regressão pendente

## Metadados para o índice

```json
{
  "id": "EBIM-ERR-0003",
  "type": "error",
  "path": "errors/EBIM-ERR-0003.md",
  "status": "REPRODUCED",
  "title": "O esquema aceita encerrar um erro não óbvio com regressão pendente",
  "stage": "MEM-003.C.4",
  "category": "integridade documental",
  "context": "IA Memory do Engineering-BIM, índice 1.0, AUD-001",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "ia-memory",
    "integridade",
    "encerramento"
  ],
  "evidence": [
    "schemas/memory-index.schema.json",
    "../documentation/ROADMAP.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [
    "EBIM-LES-0003"
  ],
  "relatedRegressions": [
    "EBIM-REG-0003"
  ],
  "severity": "HIGH",
  "nonObvious": true
}
```

## Diagnóstico

Na auditoria MEM-003.C.4 (AUD-001), uma simulação em memória mostrou que o índice podia passar pela validação estrutural com um erro não óbvio marcado como CLOSED, uma lição em DRAFT e uma regressão em PLANNED. O planejamento MEM-003.C.5.A confirmou o resultado após simular os vínculos inversos. Nenhum erro real foi encerrado nessas simulações.

O [esquema do índice](../schemas/memory-index.schema.json) exige evidência no erro encerrado e pelo menos um ID em relatedLessons e relatedRegressions para o caso não óbvio. Essas condições verificam o preenchimento das listas. Falta consultar os registros de destino e avaliar a revisão da lição e o resultado da regressão. Assim, um protocolo planejado pode ser confundido com uma verificação concluída.

Para reproduzir sob autorização, usar o caso A do protocolo vinculado em dados isolados. Espera-se que a decisão de encerramento seja bloqueada. O resultado histórico foi a aceitação do conjunto pelo esquema. A evidência desta etapa é documental e não inclui um relatório de execução independente.

A correção proposta é complementar o esquema com validação entre registros antes de aceitar o encerramento. Até a implementação, conferir manualmente estados, evidências e vínculos. A severidade alta reflete o risco de declarar uma falha resolvida sem demonstrar a correção.

## Encerramento

- [x] Causa da lacuna e cenário histórico documentados.
- [ ] Implementar e revisar a validação complementar.
- [ ] Verificar a lição e demonstrar a correção com regressão aprovada e evidências.
- [ ] Conferir os vínculos e obter autorização antes de encerrar.

## Revisão

Em 18/12/2026, o assistente conferiu as referências documentais durante MEM-003.C.5.B.2. A falha histórica permanece sem correção validada. Ver a regra de prevenção no [roadmap](../../documentation/ROADMAP.md).

- [EBIM-LES-0003](../lessons/EBIM-LES-0003.md)
- [EBIM-REG-0003](../regressions/EBIM-REG-0003.md)

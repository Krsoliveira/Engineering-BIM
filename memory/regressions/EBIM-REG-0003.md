# Teste de regressão | Bloquear encerramento sem regressão aprovada e comprovada

## Metadados para o índice

```json
{
  "id": "EBIM-REG-0003",
  "type": "regression",
  "path": "regressions/EBIM-REG-0003.md",
  "status": "PLANNED",
  "title": "Bloquear encerramento sem regressão aprovada e comprovada",
  "stage": "MEM-003.C.5.B.2",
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
  "evidence": [],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0003"
  ],
  "relatedLessons": [
    "EBIM-LES-0003"
  ],
  "relatedRegressions": [],
  "mode": "MANUAL",
  "testRef": "EBIM-REG-0003 — casos A a E"
}
```

## Caso reproduzível

**Planejado. Execução sujeita a autorização específica.** O alvo é a decisão do futuro validador complementar do IA Memory. A referência histórica é a aceitação estrutural registrada em AUD-001, MEM-003.C.4 e MEM-003.C.5.A. A implementação da correção permanece pendente.

Em ambiente autorizado, preparar em memória um conjunto fictício compatível com a versão 1.0 do índice. Usar IDs de exemplo distintos dos registros reais. Incluir erro não óbvio com causa e correção documentadas, evidência do erro, lição e regressão com vínculos recíprocos. Simular uma proposta de fechamento sem persistir CLOSED. Não usar o estado deste próprio protocolo como entrada.

Partir em cada caso de uma cópia independente do controle E. Registrar separadamente a validação estrutural e a decisão de encerramento.

| Caso | Variação sobre o controle | Resultado esperado |
|---|---|---|
| A | Lição DRAFT e regressão PLANNED sem evidência de execução | Bloquear o cenário original |
| B | Apenas regressão PLANNED, sem evidência de execução | Bloquear pela regressão pendente |
| C | Apenas lição DRAFT | Bloquear pela lição sem revisão |
| D | Regressão PASSED com referência preenchida para evidência inexistente | Bloquear pela evidência indisponível |
| E | Lição VERIFIED, regressão PASSED e revisada, evidências acessíveis da falha e da correção, demais critérios atendidos | Indicar elegibilidade para revisão sem encerrar automaticamente |

Aprovar somente se os cinco resultados corresponderem ao esperado e os bloqueios identificarem a condição impeditiva. Se o validador estiver indisponível, registrar o impedimento em vez de inferir sucesso. Na futura execução, preservar data, ambiente, versões do esquema e do validador, entradas e resultados por caso. Descartar as cópias em memória ao terminar. Preservar o índice e os registros reais.

## Rastreabilidade

O modo manual permite revisar a pertinência das evidências e o motivo de cada decisão antes de existir uma suíte automatizada. A implementação futura poderá automatizar as comparações determinísticas. Nenhuma execução deste protocolo foi registrada.

## Revisão

Em 18/12/2026, o assistente conferiu as referências documentais durante MEM-003.C.5.B.2. A revisão do protocolo permanece separada da futura execução. Ver a regra de prevenção no [roadmap](../../documentation/ROADMAP.md).

- [EBIM-ERR-0003](../errors/EBIM-ERR-0003.md)
- [EBIM-LES-0003](../lessons/EBIM-LES-0003.md)

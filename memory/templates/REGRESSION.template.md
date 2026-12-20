# Teste de regressão | <título>

Copie o modelo somente quando autorizado. Substitua NNNN por um número único de 0001 a 9999. O nome do arquivo deve coincidir com o ID. Use caminhos relativos a `memory/` e ajuste os valores de exemplo. Não inclua credenciais, dados pessoais ou modelos BIM.

## Metadados para o índice

```json
{
  "id": "EBIM-REG-NNNN",
  "type": "regression",
  "path": "regressions/EBIM-REG-NNNN.md",
  "status": "PLANNED",
  "title": "<título>",
  "stage": "<etapa>",
  "category": "<categoria>",
  "context": "<componente, versão e condições>",
  "createdOn": "AAAA-MM-DD",
  "updatedOn": "AAAA-MM-DD",
  "validity": "DRAFT",
  "tags": [
    "<tema>"
  ],
  "evidence": [],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-NNNN"
  ],
  "relatedLessons": [],
  "relatedRegressions": [],
  "mode": "MANUAL",
  "testRef": "<teste ou protocolo>"
}
```

Estado (`status`): PLANNED, BLOCKED, FAILED, PASSED.
Validade (`validity`): DRAFT, VERIFIED, REVIEW_REQUIRED, SUPERSEDED, ARCHIVED.
Modo: MANUAL ou AUTOMATED.

## Caso reproduzível
- Erro de origem e risco de reincidência:
- Pré-condições, versões, dados de teste e autorização exigida:
- Passos determinísticos e critério de aprovação mensurável:
- Falha original e referência à evidência:
- Correção e resultado após nova execução, com data e ambiente:
- Limpeza prevista e restrições de segurança:

## Rastreabilidade
Use o mesmo ID de erro em relatedErrors, no teste e na lição. Em testRef indique o nome qualificado do teste ou o protocolo manual. Justifique o modo manual. Marque PASSED somente com evidência da verificação. Se a execução não foi autorizada, mantenha o teste pendente.

## Revisão
- Evidências verificáveis e referências relacionadas (IDs, ADRs ou testes):
- Data, papel do revisor e resultado da revisão:
- Pendências, condições para revisão futura e ID substituto, se houver:

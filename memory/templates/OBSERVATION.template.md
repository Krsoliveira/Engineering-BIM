# Observação | <título>

Copie o modelo somente quando autorizado. Substitua NNNN por um número único de 0001 a 9999. O nome do arquivo deve coincidir com o ID. Use caminhos relativos a `memory/` e ajuste os valores de exemplo. Não inclua credenciais, dados pessoais ou modelos BIM.

## Metadados para o índice

```json
{
  "id": "EBIM-OBS-NNNN",
  "type": "observation",
  "path": "observations/EBIM-OBS-NNNN.md",
  "status": "DRAFT",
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
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

Estado (`status`): DRAFT, VERIFIED, REVIEW_REQUIRED, SUPERSEDED, ARCHIVED.
Validade (`validity`): DRAFT, VERIFIED, REVIEW_REQUIRED, SUPERSEDED, ARCHIVED. Mantenha status e validade iguais.

## Fato observado
- O que ocorreu, em qual componente e com que frequência?
- Qual era o comportamento esperado?
- Que evidência sustenta a observação?

## Investigação
Separe hipótese e fato. Registre explicações alternativas, impacto possível, próximo teste, autorização necessária e critério para confirmar ou descartar. Se originar outro registro, vincule seu ID e preserve o histórico.

## Revisão
- Evidências verificáveis e referências relacionadas (IDs, ADRs ou testes):
- Data, papel do revisor e resultado da revisão:
- Pendências, condições para revisão futura e ID substituto, se houver:

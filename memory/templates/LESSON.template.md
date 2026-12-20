# Lição | <título>

Copie o modelo somente quando autorizado. Substitua NNNN por um número único de 0001 a 9999. O nome do arquivo deve coincidir com o ID. Use caminhos relativos a `memory/` e ajuste os valores de exemplo. Não inclua credenciais, dados pessoais ou modelos BIM.

## Metadados para o índice

```json
{
  "id": "EBIM-LES-NNNN",
  "type": "lesson",
  "path": "lessons/EBIM-LES-NNNN.md",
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

## Aprendizado
- Qual decisão ou suposição levou ao erro?
- Que sinal permitiria reconhecer o problema mais cedo?
- O que fazer na próxima ocorrência e em quais condições?
- Exceções, limites de validade e riscos de aplicar a recomendação fora do contexto:

## Prevenção
Indique a verificação que deve preceder a tarefa, o teste correspondente e o resultado da revisão. Inclua o ID do erro de origem em relatedErrors e faça o vínculo inverso. Consulte lições semelhantes antes de criar outra.

## Revisão
- Evidências verificáveis e referências relacionadas (IDs, ADRs ou testes):
- Data, papel do revisor e resultado da revisão:
- Pendências, condições para revisão futura e ID substituto, se houver:

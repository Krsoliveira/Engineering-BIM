# Conhecimento | <título>

Copie o modelo somente quando autorizado. Substitua NNNN por um número único de 0001 a 9999. O nome do arquivo deve coincidir com o ID. Use caminhos relativos a `memory/` e ajuste os valores de exemplo. Não inclua credenciais, dados pessoais ou modelos BIM.

## Metadados para o índice

```json
{
  "id": "EBIM-KNW-NNNN",
  "type": "knowledge",
  "path": "knowledge/EBIM-KNW-NNNN.md",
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

## Conceito e aplicação
- Pergunta técnica e explicação em linguagem clara:
- Exemplo aplicado ao Engineering-BIM e alternativa considerada:
- Premissas, unidades, limites e tolerâncias quando aplicáveis:
- Fonte, versão, data de consulta e seção efetivamente verificada:

## Verificação e aprendizado
Registre um exercício ou caso independente, resultado esperado, resultado obtido e dúvidas. Para engenharia, indique requisitos locais e situação da revisão profissional. Reavalie após mudanças de norma, build ou hipótese.

## Revisão
- Evidências verificáveis e referências relacionadas (IDs, ADRs ou testes):
- Data, papel do revisor e resultado da revisão:
- Pendências, condições para revisão futura e ID substituto, se houver:

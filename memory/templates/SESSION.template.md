# Etapa ou sessão | <título>

Copie o modelo somente quando autorizado. Substitua NNNN por um número único de 0001 a 9999. O nome do arquivo deve coincidir com o ID. Use caminhos relativos a `memory/` e ajuste os valores de exemplo. Não inclua credenciais, dados pessoais ou modelos BIM.

## Metadados para o índice

```json
{
  "id": "EBIM-SES-NNNN",
  "type": "session",
  "path": "sessions/EBIM-SES-NNNN.md",
  "status": "OPEN",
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

Estado (`status`): OPEN, BLOCKED, COMPLETED.
Validade (`validity`): DRAFT, VERIFIED, REVIEW_REQUIRED, SUPERSEDED, ARCHIVED.

## Trabalho realizado
- Objetivo, autorização recebida e limites:
- Papéis envolvidos e lições consultadas antes de iniciar:
- Ações efetivas, arquivos afetados e decisões com justificativa:
- Acertos, erros e observações com IDs. Registre também etapas sem falhas.
- Validações executadas, resultados e verificações pendentes:

## Retomada
Indique o ponto exato de parada, os riscos e a próxima decisão do usuário. Confira status, roadmap, changelog, visão geral e ADRs pertinentes. Liste lacunas, inclusive erros sem teste ou lição. Uma aprovação anterior não autoriza a etapa seguinte.

## Revisão
- Evidências verificáveis e referências relacionadas (IDs, ADRs ou testes):
- Data, papel do revisor e resultado da revisão:
- Pendências, condições para revisão futura e ID substituto, se houver:

# Erro | <título>

Copie o modelo somente quando autorizado. Substitua NNNN por um número único de 0001 a 9999. O nome do arquivo deve coincidir com o ID. Use caminhos relativos a `memory/` e ajuste os valores de exemplo. Não inclua credenciais, dados pessoais ou modelos BIM.

## Metadados para o índice

```json
{
  "id": "EBIM-ERR-NNNN",
  "type": "error",
  "path": "errors/EBIM-ERR-NNNN.md",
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
  "relatedRegressions": [],
  "severity": "HIGH",
  "nonObvious": true
}
```

Estado (`status`): OPEN, INVESTIGATING, REPRODUCED, FIXED, VALIDATED, CLOSED, REOPENED, BLOCKED.
Validade (`validity`): DRAFT, VERIFIED, REVIEW_REQUIRED, SUPERSEDED, ARCHIVED.
Severidade: LOW, MEDIUM, HIGH ou CRITICAL. Confirme a classificação de nonObvious.

## Diagnóstico
- Sintoma, impacto e componente afetado:
- Pré-condições e passos mínimos para reproduzir:
- Resultado esperado e observado:
- Causa confirmada e evidência, ou hipótese ainda em investigação:
- Tentativas, correção e risco residual:
- Prevenção e ocorrências anteriores (IDs):

## Encerramento
Todo erro não óbvio gera um teste de regressão e uma lição no IA Memory. Use o ID deste erro nos dois registros. Mantenha as pendências visíveis até obter autorização e evidência.

- [ ] Causa, reprodução e correção documentadas.
- [ ] Lição revisada e teste vinculado com falha original e aprovação após a correção.
- [ ] Vínculos recíprocos e evidências conferidos. Em reincidência, use REOPENED.

## Revisão
- Evidências verificáveis e referências relacionadas (IDs, ADRs ou testes):
- Data, papel do revisor e resultado da revisão:
- Pendências, condições para revisão futura e ID substituto, se houver:

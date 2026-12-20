# Lição | Verificar separadamente a descoberta das instruções e a leitura dos documentos

## Metadados para o índice

```json
{
  "id": "EBIM-LES-0002",
  "type": "lesson",
  "path": "lessons/EBIM-LES-0002.md",
  "status": "DRAFT",
  "title": "Verificar separadamente a descoberta das instruções e a leitura dos documentos",
  "stage": "FND-006.C.3",
  "category": "continuidade",
  "context": "Codex CLI em modo não interativo, AGT-VAL-007",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "codex-cli",
    "continuidade"
  ],
  "evidence": [
    "errors/EBIM-ERR-0002.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0002"
  ],
  "relatedLessons": [],
  "relatedRegressions": [
    "EBIM-REG-0002"
  ]
}
```

## Aprendizado

Em FND-006.C.2, o CLI descobriu o AGENTS.md. Em FND-006.C.3, as quatro tentativas de leitura retornaram `approval request failed` antes de o PowerShell iniciar. A descoberta das instruções, por si só, deixa a capacidade de retomar o projeto sem comprovação.

O momento da falha orienta o diagnóstico. Quando o comando nem chega a iniciar, registre a rejeição e mantenha a causa em investigação. Esse resultado não permite concluir que os arquivos estejam ausentes ou ilegíveis.

## Prevenção

Ao validar uma retomada autorizada, registre a modalidade de execução e a pasta inicial. Confira quais instruções chegaram antes da primeira leitura manual. Em seguida, avalie o AGT-VAL-007 separadamente.

1. Registre o resultado individual da leitura de PROJECT-OVERVIEW.md, PROJECT-STATUS.md, ROADMAP.md e CHANGELOG.md.
2. Cite um fato verificável de cada documento e identifique a última entrega, o bloqueio e a próxima decisão.
3. Se alguma leitura falhar, registre a etapa e a mensagem sem dados pessoais. Mantenha a validação pendente e preserve o sandbox.

Para verificar a correção do CLI, repita o cenário não interativo sob autorização específica. Registre resultados do Desktop separadamente.

## Revisão

Origem em [EBIM-ERR-0002](../errors/EBIM-ERR-0002.md). Critério AGT-VAL-007 no [roadmap](../../documentation/ROADMAP.md).

Em 18/12/2026, o assistente conferiu a lição com o registro de origem durante MEM-003.B.2. A causa da rejeição continua desconhecida. No MEM-003.C.5.B.1, foram conferidos os vínculos recíprocos com EBIM-ERR-0002 e com o protocolo [EBIM-REG-0002](../regressions/EBIM-REG-0002.md). A regressão continua planejada. Revisar a lição após a execução autorizada e a análise das evidências. A lição permanece em rascunho.

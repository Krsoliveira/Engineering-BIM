# Lição | Conferir o resultado da regressão antes de aceitar o encerramento

## Metadados para o índice

```json
{
  "id": "EBIM-LES-0003",
  "type": "lesson",
  "path": "lessons/EBIM-LES-0003.md",
  "status": "DRAFT",
  "title": "Conferir o resultado da regressão antes de aceitar o encerramento",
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
    "errors/EBIM-ERR-0003.md",
    "schemas/memory-index.schema.json"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0003"
  ],
  "relatedLessons": [],
  "relatedRegressions": [
    "EBIM-REG-0003"
  ]
}
```

## Aprendizado

Um identificador preenchido mostra qual registro consultar. Para saber se ele sustenta o encerramento, é preciso ler o conteúdo relacionado. O sinal de alerta na auditoria foi a aceitação de CLOSED com uma regressão ainda em PLANNED.

Separar a inclusão de um erro em investigação da decisão de encerrá-lo permite preservar descobertas mesmo quando falta autorização para executar testes. A ausência de evidência deve continuar visível.

## Prevenção

1. Conferir a estrutura dos metadados e localizar os registros pelos IDs. Verificar tipo, identidade, vínculo recíproco e pertinência ao erro.
2. Para um erro não óbvio, conferir a causa, a correção documentada e a revisão da lição. Exigir lição VERIFIED e regressão aplicável PASSED com evidência verificável da falha original e do resultado após a correção.
3. Se houver teste obrigatório pendente, evidência ausente ou incoerente, bloquear o encerramento e indicar o ID e o motivo. A aprovação da estrutura isoladamente é insuficiente.
4. Submeter o caso elegível à revisão e à autorização correspondente. Reavaliar se a versão ou o cenário da correção mudar.

O protocolo vinculado separa a falha de execução pendente da falta de revisão da lição para que uma condição não esconda a outra.

## Revisão

Em 18/12/2026, o assistente conferiu as referências documentais durante MEM-003.C.5.B.2. A lição permanece em rascunho até revisão das evidências da correção. Ver a regra de prevenção no [roadmap](../../documentation/ROADMAP.md).

- [EBIM-ERR-0003](../errors/EBIM-ERR-0003.md)
- [EBIM-REG-0003](../regressions/EBIM-REG-0003.md)

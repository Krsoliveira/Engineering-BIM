# Erro | Leitura dos documentos de continuidade rejeitada no Codex CLI

## Metadados para o índice

```json
{
  "id": "EBIM-ERR-0002",
  "type": "error",
  "path": "errors/EBIM-ERR-0002.md",
  "status": "INVESTIGATING",
  "title": "Leitura dos documentos de continuidade rejeitada no Codex CLI",
  "stage": "FND-006.C.3",
  "category": "continuidade",
  "context": "Codex CLI em sessão não interativa, AGT-VAL-007",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "codex-cli",
    "continuidade"
  ],
  "evidence": [
    "../documentation/CHANGELOG.md",
    "../documentation/PROJECT-STATUS.md",
    "../documentation/ROADMAP.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [
    "EBIM-LES-0002"
  ],
  "relatedRegressions": [
    "EBIM-REG-0002"
  ],
  "severity": "MEDIUM",
  "nonObvious": true
}
```

## Diagnóstico

Em FND-006.C.3, a sessão não interativa deveria ler PROJECT-OVERVIEW.md, PROJECT-STATUS.md, ROADMAP.md e CHANGELOG.md e citar um fato de cada documento. Os quatro comandos individuais foram rejeitados com `approval request failed` antes de o PowerShell iniciar. Isso impediu a retomada independente. A sessão principal conseguiu ler os arquivos.

A causa da rejeição permanece desconhecida. A descoberta do AGENTS.md em FND-006.C.2 comprova apenas a descoberta das instruções. Não há correção confirmada.

Para reproduzir sob autorização específica, repetir AGT-VAL-007 no CLI não interativo na raiz do workspace, em modo somente leitura e com sandbox ativo. Registrar o resultado de cada leitura e conferir última entrega, bloqueio e próxima decisão. Avaliar o Desktop separadamente, pois um sucesso nessa modalidade não comprova a correção no CLI.

Nenhuma ocorrência anterior com ID foi identificada no índice consultado.

## Encerramento

- [ ] Causa, reprodução e correção documentadas.
- [ ] Revisar a lição e vincular o teste com evidências da falha original e da aprovação após a correção.
- [ ] Conferir os vínculos recíprocos e as evidências antes de encerrar.

## Revisão

Fontes de FND-006.C.3 em [CHANGELOG.md](../../documentation/CHANGELOG.md), [PROJECT-STATUS.md](../../documentation/PROJECT-STATUS.md), [ROADMAP.md](../../documentation/ROADMAP.md). Critério de verificação AGT-VAL-007.

Em 2026-12-18, o assistente conferiu as fontes documentais sem repetir o experimento. As datas dos metadados indicam a criação e revisão do registro. Severidade proposta para revisão. A investigação da causa continua pendente. No MEM-003.C.5.B.1, foram conferidos os vínculos recíprocos com [EBIM-LES-0002](../lessons/EBIM-LES-0002.md) e [EBIM-REG-0002](../regressions/EBIM-REG-0002.md). A lição permanece em rascunho e a regressão aguarda execução autorizada.

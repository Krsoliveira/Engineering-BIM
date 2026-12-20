# Acerto | Descoberta automática do AGENTS.md na raiz do workspace pelo Codex CLI

## Metadados para o índice

```json
{
  "id": "EBIM-SUC-0008",
  "type": "success",
  "path": "successes/EBIM-SUC-0008.md",
  "status": "DRAFT",
  "title": "Descoberta automática do AGENTS.md na raiz do workspace pelo Codex CLI",
  "stage": "FND-006.C.2",
  "category": "continuidade",
  "context": "Codex CLI em sessão efêmera iniciada na raiz do workspace",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "codex-cli",
    "governanca"
  ],
  "evidence": [
    "../documentation/CHANGELOG.md",
    "../documentation/PROJECT-STATUS.md",
    "../documentation/ROADMAP.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0002"
  ],
  "relatedLessons": [
    "EBIM-LES-0002"
  ],
  "relatedRegressions": [
    "EBIM-REG-0002"
  ]
}
```

## Resultado reproduzível

O critério era identificar a origem e o conteúdo das instruções antes da primeira chamada de ferramenta. A primeira resposta reconheceu o AGENTS.md, a missão, o perfil, os cinco níveis de autonomia, o isolamento e a arquitetura. O histórico registra aprovação de AGT-VAL-001 a AGT-VAL-006.

O resultado vale para o CLI na raiz examinada. Em FND-006.C.3, as quatro leituras documentais foram rejeitadas. O AGT-VAL-007 permanece pendente, conforme [EBIM-ERR-0002](../errors/EBIM-ERR-0002.md).

## Reutilização

Somente após autorização para nova sessão, iniciar o CLI na raiz do workspace e registrar as instruções reconhecidas antes de qualquer consulta manual. Comparar a resposta com os seis critérios do roadmap. Se a origem for incerta, manter o resultado inconclusivo. Avaliar o acesso documental separadamente conforme [EBIM-LES-0002](../lessons/EBIM-LES-0002.md) e [EBIM-REG-0002](../regressions/EBIM-REG-0002.md).

## Revisão

- [CHANGELOG.md](../../documentation/CHANGELOG.md)
- [PROJECT-STATUS.md](../../documentation/PROJECT-STATUS.md)
- [ROADMAP.md](../../documentation/ROADMAP.md)

Em 18/12/2026, o assistente conferiu a documentação de FND-006.C.2 durante MEM-003.C.2.B. A data de criação corresponde ao rascunho. O resultado é histórico e aguarda revisão antes de nova aplicação.

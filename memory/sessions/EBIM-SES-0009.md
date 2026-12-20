# Etapa ou sessão | Planejamento e criação do AGENTS.md principal

## Metadados para o índice

```json
{
  "id": "EBIM-SES-0009",
  "type": "session",
  "path": "sessions/EBIM-SES-0009.md",
  "status": "COMPLETED",
  "title": "Planejamento e criação do AGENTS.md principal",
  "stage": "FND-006.A e FND-006.B",
  "category": "governança e continuidade",
  "context": "Instruções do workspace Engineering-BIM",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "governanca",
    "agentes"
  ],
  "evidence": [
    "../AGENTS.md",
    "../documentation/CHANGELOG.md",
    "../documentation/ROADMAP.md",
    "../documentation/PROJECT-STATUS.md",
    "../documentation/PROJECT-OVERVIEW.md",
    "../governance/decisions/ADR-001-015.md",
    "knowledge/EBIM-KNW-0012.md"
  ],
  "relatedDecisions": [
    "ADR-010",
    "ADR-013"
  ],
  "relatedRecords": [
    "EBIM-KNW-0012"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Trabalho realizado

Após a primeira validação do Model Inspector, o usuário aprovou a reorganização do roteiro. Em FND-006.A, autorizou o planejamento em modo somente leitura e solicitou consulta à documentação oficial do Codex. Em FND-006.B, autorizou a criação do AGENTS.md principal no workspace do disco D.

A entrega reuniu em 16 seções a missão do projeto, o perfil de aprendizado, os limites de autonomia, o ambiente dedicado, a arquitetura e os procedimentos de continuidade. As orientações sobre isolamento e idioma correspondem às decisões ADR-010 e ADR-013. O objetivo era permitir que o agente identificasse o escopo e as ações que exigem aprovação ao retomar o projeto.

O changelog registra a criação e a revisão atual confirma as 16 seções. A conferência de integridade ocorreu em FND-006.C.1. A documentação disponível não individualiza todas as fontes consultadas no planejamento original. Nenhum erro específico de A ou B foi identificado.

## Retomada

Ao fim de B, faltava autorizar o diagnóstico de integridade e descoberta. A existência do arquivo deixava em aberto quais instruções seriam recebidas ao iniciar o Codex em diretórios diferentes. EBIM-KNW-0012 consolida o aprendizado posterior.

## Revisão

Em 18/12/2026, o assistente reconstituiu este marco durante MEM-003.D.3.C. As datas dos metadados referem-se ao relato. COMPLETED descreve a entrega do arquivo de instruções. A validade permanece DRAFT.

O usuário definiu o escopo nas mensagens de aprovação. O assistente comparou o histórico da conversa com os documentos locais, sem repetir as operações. Os horários exatos e as lições consultadas na época não foram comprovados. Os vínculos com o IA Memory são retrospectivos. Revisar se surgirem novas evidências. Nenhuma autorização histórica se estende a novas ações.

- [AGENTS.md](../../AGENTS.md)
- [CHANGELOG.md](../../documentation/CHANGELOG.md)
- [ROADMAP.md](../../documentation/ROADMAP.md)
- [PROJECT-STATUS.md](../../documentation/PROJECT-STATUS.md)
- [PROJECT-OVERVIEW.md](../../documentation/PROJECT-OVERVIEW.md)
- [ADR-001-015.md](../../governance/decisions/ADR-001-015.md)
- [EBIM-KNW-0012.md](../knowledge/EBIM-KNW-0012.md)

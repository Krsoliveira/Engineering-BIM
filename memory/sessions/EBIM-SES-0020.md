# Etapa | Validação visual de V01 e V02 em cópia do piloto

## Metadados para o índice

```json
{
  "stage": "VIS-003",
  "category": "visualização BIM",
  "context": "Validação em cópia do piloto com configuração de teste",
  "createdOn": "2026-12-17",
  "updatedOn": "2026-12-24",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "vis-003",
    "visualizacao"
  ],
  "evidence": [
    "../documentation/Visualizacao-3D.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-SUC-0012",
    "EBIM-OBS-0012",
    "EBIM-SES-0019"
  ],
  "relatedErrors": [
    "EBIM-ERR-0017"
  ],
  "relatedLessons": [
    "EBIM-LES-0017"
  ],
  "relatedRegressions": [
    "EBIM-REG-0017"
  ],
  "id": "EBIM-SES-0020",
  "type": "session",
  "path": "sessions/EBIM-SES-0020.md",
  "status": "COMPLETED",
  "title": "Validação visual de V01 e V02 em cópia do piloto"
}
```

## Execução

Foi usada uma distribuição isolada com nomes exclusivos de teste. O manifesto foi apontado temporariamente para essa distribuição e restaurado ao final. A cópia do piloto foi aberta no Revit 2026.5.

A primeira execução informou duas vistas criadas. A segunda informou zero criadas, zero atualizadas e duas sem alteração. A V01 e a V02 foram abertas e conferidas na interface.

## Evidências e limites

A V01 apresentou a axonométrica com cobertura. A V02 apresentou a vista superior com o mobiliário visível e a cobertura oculta. As vistas manuais permaneceram no Navegador. A aparência gráfica das novas vistas usou linhas brancas.

O comando padrão havia bloqueado o nome manual da V01 no teste anterior. Os nomes exclusivos evitaram o conflito durante esta validação. O teste não verificou a atualização de uma vista modificada nem a reabertura de vistas salvas.

As alterações da cópia foram descartadas sem salvar. Os hashes SHA-256 do original e da cópia permaneceram iguais aos anteriores. O manifesto restaurado conferiu com o backup.

## Retomada

Decidir como tratar nomes ocupados em projetos reais e se o estilo gráfico deve seguir uma configuração específica. A distribuição de teste permanece no disco D para inspeção.

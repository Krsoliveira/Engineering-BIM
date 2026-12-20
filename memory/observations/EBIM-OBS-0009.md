# Observação | Premissas visuais e seleção do documento no piloto

## Metadados para o índice

```json
{
  "stage": "VIS-001 / VIS-002 / RES-001",
  "category": "visualização BIM",
  "context": "Piloto residencial em cópia de trabalho no Revit 2026",
  "createdOn": "2026-12-20",
  "updatedOn": "2026-12-20",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "visualizacao",
    "res-001"
  ],
  "evidence": [
    "../documentation/Visualizacao-3D.md",
    "../documentation/PROJECT-STATUS.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-SES-0017",
    "EBIM-SUC-0009"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": [],
  "id": "EBIM-OBS-0009",
  "type": "observation",
  "path": "observations/EBIM-OBS-0009.md",
  "status": "DRAFT",
  "title": "Premissas visuais e seleção do documento no piloto"
}
```

## Fato observado

Durante a navegação do Revit havia outro projeto aberto. A identificação do documento ativo foi conferida antes das alterações no RVT de trabalho. A geometria visual também usou premissas autorizadas para medidas sem definição suficiente.

## Investigação

A troca de janela pode direcionar comandos ao documento incorreto. Conferir a identidade do documento antes de editar e salvar. Não há evidência de edição indevida do outro projeto nesse relato. As dimensões do mobiliário e o avanço lateral simétrico precisam de revisão se o piloto evoluir para uso técnico.

## Revisão

Observação da execução anterior. Confirmar as condições em nova atividade autorizada.

- [Diretrizes do piloto](../../documentation/Visualizacao-3D.md)
- [Estado do projeto](../../documentation/PROJECT-STATUS.md)

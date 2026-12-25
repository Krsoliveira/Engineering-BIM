# Lição | Conferir referências relativas antes de abrir uma cópia

## Metadados para o índice

```json
{
  "id": "EBIM-LES-0007",
  "type": "lesson",
  "path": "lessons/EBIM-LES-0007.md",
  "status": "DRAFT",
  "title": "Conferir referências relativas antes de abrir uma cópia",
  "stage": "VIS-003",
  "category": "visualização BIM",
  "context": "Revit 2026.5, cópia descartável do piloto e compilação local",
  "createdOn": "2026-12-17",
  "updatedOn": "2026-12-17",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "vis-003",
    "visualizacao"
  ],
  "evidence": [
    "errors/EBIM-ERR-0007.md",
    "sessions/EBIM-SES-0022.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-SES-0021",
    "EBIM-SES-0022"
  ],
  "relatedErrors": [
    "EBIM-ERR-0007"
  ],
  "relatedLessons": [],
  "relatedRegressions": [
    "EBIM-REG-0007"
  ]
}
```

## Aprendizado

Uma cópia de RVT em outra pasta pode perder a resolução de referências CAD relativas. Um teste de propriedades pode passar mesmo com o aviso de referência ausente.

## Prevenção

Antes de abrir a cópia, conferir as referências e preparar os arquivos nos caminhos relativos esperados. Preservar os originais e verificar no Revit se as referências foram resolvidas antes de concluir uma inspeção visual.

O protocolo EBIM-REG-0007 descreve a verificação manual. A sessão EBIM-SES-0022 confirmou o DWG carregado em outra cópia e a inspeção visual das vistas. A verificação prévia da ausência do arquivo ainda aguarda teste específico.

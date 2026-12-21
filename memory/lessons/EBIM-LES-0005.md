# Lição | Conferir o enquadramento do PNG após exportar

## Metadados para o índice

```json
{
  "id": "EBIM-LES-0005",
  "type": "lesson",
  "path": "lessons/EBIM-LES-0005.md",
  "status": "DRAFT",
  "title": "Conferir o enquadramento do PNG após exportar",
  "stage": "VIS-004.C",
  "category": "exportação visual",
  "context": "Revit 2026.5, exportação PNG de vistas 3D gerenciadas",
  "createdOn": "2026-12-21",
  "updatedOn": "2026-12-21",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "png",
    "enquadramento",
    "exportação"
  ],
  "evidence": [
    "../documentation/Visualizacao-3D.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0005"
  ],
  "relatedLessons": [],
  "relatedRegressions": [
    "EBIM-REG-0005"
  ]
}
```

## Aprendizado

Dimensões e hashes válidos não comprovam o enquadramento. Conferir a distribuição do conteúdo na imagem e preservar a inspeção visual, especialmente para vistas superiores.

## Prevenção

Usar a inspeção de pixels quando o fundo for uniforme. Centralizar o conteúdo deslocado com margem, preservando a proporção. Conferir visualmente fundos não uniformes. A normalização não recupera conteúdo já cortado na origem.

## Revisão

Em 21/12/2026, a exportação completa pelo plugin foi validada no piloto em cópia descartável no Revit 2026.5. A V02 foi conferida visualmente e os hashes dos arquivos conferiram. Reavaliar a lição em outros modelos e fundos.

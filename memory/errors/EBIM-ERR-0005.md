# Erro | PNG da V02 deslocado para o canto superior esquerdo

## Metadados para o índice

```json
{
  "id": "EBIM-ERR-0005",
  "type": "error",
  "path": "errors/EBIM-ERR-0005.md",
  "status": "INVESTIGATING",
  "title": "PNG da V02 deslocado para o canto superior esquerdo",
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
  "relatedErrors": [],
  "relatedLessons": [
    "EBIM-LES-0005"
  ],
  "relatedRegressions": [
    "EBIM-REG-0005"
  ],
  "severity": "MEDIUM",
  "nonObvious": true
}
```

## Diagnóstico

Na exportação inicial R01 de VIS-004.C, o conteúdo da V02 ficou no canto superior esquerdo, com grande área vazia à direita e abaixo. O PNG tinha 1920 × 2051 pixels. A V01 apresentou enquadramento visual aceitável.

O cabeçalho PNG e os hashes estavam válidos. A causa específica do deslocamento permanece em investigação. A correção local centraliza o conteúdo dos PNGs deslocados quando o fundo é uniforme, preservando proporção e dimensões.

## Encerramento

Em 21/12/2026, a exportação completa pelo plugin no Revit 2026.5 foi executada em cópia descartável. A V02 ficou centralizada e foi conferida visualmente. Os hashes conferiram e os originais foram preservados. Manter a causa em investigação até sua comprovação. Conteúdo cortado na origem não pode ser recuperado pela normalização. Manter a lição e a regressão vinculadas.

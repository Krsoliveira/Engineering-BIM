# Teste de regressão | Detectar conteúdo deslocado na imagem exportada

## Metadados para o índice

```json
{
  "id": "EBIM-REG-0005",
  "type": "regression",
  "path": "regressions/EBIM-REG-0005.md",
  "status": "PASSED",
  "title": "Detectar conteúdo deslocado na imagem exportada",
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
    "../documentation/Visualizacao-3D.md",
    "../tests/EngineeringBim.Application.Tests/RasterFramingTests.cs"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0005"
  ],
  "relatedLessons": [
    "EBIM-LES-0005"
  ],
  "relatedRegressions": [],
  "mode": "AUTOMATED",
  "testRef": "EngineeringBim.Application.Tests.RasterFramingTests.ContentAtUpperLeftLikePilotIsRejected"
}
```

## Caso reproduzível

O teste ContentAtUpperLeftLikePilotIsRejected cria uma imagem sintética com conteúdo junto às bordas superior e esquerda. O resultado esperado é OffCenter. Os casos adjacentes cobrem imagem centralizada, vazia e fundo não uniforme. VisualFrameTests cobre o cálculo de centralização e a preservação da proporção.

## Evidência e limites

A suíte local passou com 86 testes. O inspetor compilado classificou os PNGs históricos V01 como Centered e V02 como OffCenter. Após a normalização local, ambos foram classificados como Centered.

Em 21/12/2026, a exportação completa pelo plugin no Revit 2026.5 gerou V01 e V02 na cópia descartável. A V02 centralizada foi conferida visualmente. Os arquivos conferiram com os hashes do manifesto. A inspeção em visualizador IFC independente permanece pendente.

## Revisão

Resultado automatizado PASSED para a detecção. A exportação pelo Revit foi conferida manualmente neste piloto. A causa original do deslocamento permanece em investigação.

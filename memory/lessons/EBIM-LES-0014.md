# Preparar fixtures por marcadores estáveis e verificar a inserção

## Metadados para o índice

```json
{
  "id": "EBIM-LES-0014",
  "type": "lesson",
  "path": "lessons/EBIM-LES-0014.md",
  "status": "DRAFT",
  "title": "Preparar fixtures por marcadores estáveis e verificar a inserção",
  "stage": "VIS-004 / publicação da correção IFC",
  "category": "portabilidade dos testes",
  "context": "GitHub Actions Windows, checkout CRLF; teste local anteriormente em LF",
  "createdOn": "2026-12-24",
  "updatedOn": "2026-12-24",
  "validity": "DRAFT",
  "tags": [
    "ci",
    "xunit",
    "crlf",
    "lf",
    "regressao"
  ],
  "evidence": [
    "../../sandbox/IFC-publicacao-20261224-064631/ci-falha-line-endings.json",
    "../../sandbox/IFC-publicacao-20261224-064631/Application-tests-LF-CRLF.xml",
    "../tests/EngineeringBim.Application.Tests/IfcRoofQuantityCorrectionTests.cs"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-OBS-0011"
  ],
  "relatedErrors": [
    "EBIM-ERR-0014"
  ],
  "relatedLessons": [],
  "relatedRegressions": [
    "EBIM-REG-0014"
  ]
}
```

## Registro e verificação

Evitar usar quebras de linha como localizador de conteúdo em fixtures. Inserir por marcador estável e conferir que a preparação realmente ocorreu antes da asserção de comportamento. Cobrir LF e CRLF explicitamente, pois Git pode alterar terminadores no checkout. Não mascarar falha de teste com skips ou mudança de expectativa.

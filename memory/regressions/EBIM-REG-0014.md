# Cobrir LF e CRLF na inserção da abertura IFC de regressão

## Metadados para o índice

```json
{
  "id": "EBIM-REG-0014",
  "type": "regression",
  "path": "regressions/EBIM-REG-0014.md",
  "status": "PASSED",
  "title": "Cobrir LF e CRLF na inserção da abertura IFC de regressão",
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
  "relatedLessons": [
    "EBIM-LES-0014"
  ],
  "relatedRegressions": [],
  "mode": "AUTOMATED",
  "testRef": "tests/EngineeringBim.Application.Tests/IfcRoofQuantityCorrectionTests.cs::RejectsOpeningsAndSharedQuantities"
}
```

## Registro e verificação

A teoria RejectsOpeningsAndSharedQuantities executa LF e CRLF, exige que a relação de abertura tenha sido inserida e verifica a rejeição de aberturas e de quantitativos compartilhados. Antes: falha no job 159349142073. Depois: suíte local Application com 115 casos aprovados, nenhum ignorado quando os IFCs locais são informados. O resultado de CI após a correção será anexado na validação de instalação. TestRef aponta o teste efetivo, sem modelos no repositório.

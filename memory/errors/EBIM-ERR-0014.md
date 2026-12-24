# Teste de abertura IFC depende de quebra de linha LF

## Metadados para o índice

```json
{
  "id": "EBIM-ERR-0014",
  "type": "error",
  "path": "errors/EBIM-ERR-0014.md",
  "status": "FIXED",
  "title": "Teste de abertura IFC depende de quebra de linha LF",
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
  "relatedErrors": [],
  "relatedLessons": [
    "EBIM-LES-0014"
  ],
  "relatedRegressions": [
    "EBIM-REG-0014"
  ],
  "severity": "LOW",
  "nonObvious": true
}
```

## Registro e verificação

O CI do PR #41 falhou em Assert.Throws: a preparação do cenário procurava ENDSEC seguido de LF. No checkout CRLF, String.Replace manteve o fixture sem a abertura e o guard não precisava lançar exceção. Causa no teste, não no cálculo IFC. Corrigido para inserção por marcador de entidade, com Assert.Contains e teoria LF/CRLF. Suíte local atual passou; confirmação no CI segue em acompanhamento. Não foi desativado controle ou teste.

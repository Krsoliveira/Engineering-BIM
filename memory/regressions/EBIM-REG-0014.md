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
    "../tests/EngineeringBim.Application.Tests/IfcRoofQuantityCorrectionTests.cs",
    "../../sandbox/IFC-publicacao-20261224-064631/resultado-instalacao.md",
    "../../sandbox/IFC-publicacao-20261224-064631/validacao-final.json",
    "../../sandbox/IFC-publicacao-20261224-064631/installation-receipt.json"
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


## Publicação e instalação padrão validadas em 24/12/2026

Publicação e instalação confirmadas pelo PR #41, commit de código 92b8ad4. A versão padrão foi revalidada em nova cópia/sessão no Revit; caminho, hashes e versão informativa das DLLs conferiram. A regressão de quantitativos passou novamente. O CI de PR e main passou, incluindo SBOM. A teoria LF/CRLF também passou no CI. Estados VALIDATED/PASSED limitados aos cenários documentados; validade DRAFT mantida.

Testes locais finais: 139 passaram sem ignorados. CI: 137 passaram e dois testes com IFCs privados foram ignorados; ambos passaram localmente. IA Memory com 87 registros e validador pausado. Evidências: [resultado-instalacao.md](../../../sandbox/IFC-publicacao-20261224-064631/resultado-instalacao.md). A pendência de instalar a correção descrita nas seções históricas anteriores está resolvida.

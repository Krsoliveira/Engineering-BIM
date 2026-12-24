# Teste de abertura IFC depende de quebra de linha LF

## Metadados para o índice

```json
{
  "id": "EBIM-ERR-0014",
  "type": "error",
  "path": "errors/EBIM-ERR-0014.md",
  "status": "VALIDATED",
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
    "../tests/EngineeringBim.Application.Tests/IfcRoofQuantityCorrectionTests.cs",
    "../../sandbox/IFC-publicacao-20261224-064631/resultado-instalacao.md",
    "../../sandbox/IFC-publicacao-20261224-064631/validacao-final.json",
    "../../sandbox/IFC-publicacao-20261224-064631/installation-receipt.json"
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


## Publicação e instalação padrão validadas em 24/12/2026

Publicação e instalação confirmadas pelo PR #41, commit de código 92b8ad4. A versão padrão foi revalidada em nova cópia/sessão no Revit; caminho, hashes e versão informativa das DLLs conferiram. A regressão de quantitativos passou novamente. O CI de PR e main passou, incluindo SBOM. A teoria LF/CRLF também passou no CI. Estados VALIDATED/PASSED limitados aos cenários documentados; validade DRAFT mantida.

Testes locais finais: 139 passaram sem ignorados. CI: 137 passaram e dois testes com IFCs privados foram ignorados; ambos passaram localmente. IA Memory com 87 registros e validador pausado. Evidências: [resultado-instalacao.md](../../../sandbox/IFC-publicacao-20261224-064631/resultado-instalacao.md). A pendência de instalar a correção descrita nas seções históricas anteriores está resolvida.

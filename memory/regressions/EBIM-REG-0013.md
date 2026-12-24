# Comparar volume geométrico das águas com NetVolume e GrossVolume IFC

## Metadados para o índice

```json
{
  "id": "EBIM-REG-0013",
  "type": "regression",
  "path": "regressions/EBIM-REG-0013.md",
  "status": "PASSED",
  "title": "Comparar volume geométrico das águas com NetVolume e GrossVolume IFC",
  "stage": "VIS-004 / composição vertical RES-001",
  "category": "quantitativos IFC de cobertura",
  "context": "Revit 26.5.10.38; IFC4RV do plugin instalado; composição visual em cópia no D",
  "createdOn": "2026-12-24",
  "updatedOn": "2026-12-24",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "ifc",
    "cobertura",
    "quantitativos",
    "geometria"
  ],
  "evidence": [
    "../../sandbox/RES001-alturas-20261224-055931/resultado-validacao.md",
    "../../sandbox/RES001-alturas-20261224-055931/auditoria-geometrica.json",
    "../../sandbox/RES001-alturas-20261224-055931/regressao-quantitativos-cobertura.json",
    "../../sandbox/IFC-cobertura-20261224-062417/resultado-validacao.md",
    "../../sandbox/IFC-cobertura-20261224-062417/validacao-final.json",
    "../../sandbox/IFC-cobertura-20261224-062417/regressao-quantitativos-cobertura.json",
    "../../sandbox/IFC-publicacao-20261224-064631/resultado-instalacao.md",
    "../../sandbox/IFC-publicacao-20261224-064631/validacao-final.json",
    "../../sandbox/IFC-publicacao-20261224-064631/installation-receipt.json"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-OBS-0011"
  ],
  "relatedErrors": [
    "EBIM-ERR-0013"
  ],
  "relatedLessons": [
    "EBIM-LES-0013"
  ],
  "relatedRegressions": [],
  "mode": "AUTOMATED",
  "testRef": "tests/EngineeringBim.Application.Tests/IfcRoofQuantityCorrectionTests.cs"
}
```

## Registro e verificação

Pré-condição: auditoria-geometrica.json gerada por auditar-geometria.cjs e consulta-final.json desta execução. Executar com o Node já instalado: node verificar-quantitativos-cobertura.cjs. O teste compara os volumes de cada água com NetVolume e GrossVolume, tolerância 0,000001 m³; persiste regressao-quantitativos-cobertura.json antes de retornar código 1 em divergência. Execução em 24/12/2026: FAILED; duas partes divergentes. A V02 oculta intencionalmente a cobertura e não é caso positivo para este teste. Resultado esperado após correção autorizada: cada parte e total coerentes com geometria e volume nativo, com novo relatório e sem alterar o RVT original. A falha reproduzida não é PASSED da correção.


## Execução após a correção — PASSED

Preservada a reprodução anterior FAILED. Testes portáteis em tests/EngineeringBim.Application.Tests/IfcRoofQuantityCorrectionTests.cs verificam o IFC real falho, extrusão oblíqua, mm/m, perfil assimétrico, preservação, repetição e recusas. Suíte Application: 114 testes passaram, nenhum ignorado; Domain 2 e Architecture 22 também passaram.

Integração real: candidato carregado uma vez e plugin exportando as duas vistas da cópia no Revit 26.5.10.38. Executar sandbox/IFC-cobertura-20261224-062417/auditar-geometria.cjs e verificar-quantitativos-cobertura.cjs: PASSED. verificar-preservacao.cjs confirma seis alterações exclusivamente em Qto na V01, V02 sem correção, geometria/GUIDs e RVTs preservados. Os JSONs e XMLs constam nas evidências. O resultado valida o candidato e o cenário documentado; não indica instalação permanente ou cobertura de geometrias não suportadas.


## Publicação e instalação padrão validadas em 24/12/2026

Publicação e instalação confirmadas pelo PR #41, commit de código 92b8ad4. A versão padrão foi revalidada em nova cópia/sessão no Revit; caminho, hashes e versão informativa das DLLs conferiram. A regressão de quantitativos passou novamente. O CI de PR e main passou, incluindo SBOM. A teoria LF/CRLF também passou no CI. Estados VALIDATED/PASSED limitados aos cenários documentados; validade DRAFT mantida.

Testes locais finais: 139 passaram sem ignorados. CI: 137 passaram e dois testes com IFCs privados foram ignorados; ambos passaram localmente. IA Memory com 87 registros e validador pausado. Evidências: [resultado-instalacao.md](../../../sandbox/IFC-publicacao-20261224-064631/resultado-instalacao.md). A pendência de instalar a correção descrita nas seções históricas anteriores está resolvida.

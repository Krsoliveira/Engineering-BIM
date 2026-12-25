# Gravar REAL do STEP com ponto decimal em qualquer grandeza e cultura

## Metadados para o índice

```json
{
  "id": "EBIM-REG-0015",
  "type": "regression",
  "path": "regressions/EBIM-REG-0015.md",
  "status": "PASSED",
  "title": "Gravar REAL do STEP com ponto decimal em qualquer grandeza e cultura",
  "stage": "VIS-004 / correção do IFC exportado",
  "category": "formato IFC",
  "context": "IfcRoofQuantityCorrection na main 7b14799; .NET 10; independente da versão do Revit",
  "createdOn": "2026-12-24",
  "updatedOn": "2026-12-24",
  "validity": "DRAFT",
  "tags": [
    "ifc",
    "step",
    "real",
    "ponto-decimal",
    "quantitativos",
    "regressao"
  ],
  "evidence": [
    "../src/EngineeringBim.Application/Features/VisualExports/IfcRoofQuantityCorrection.cs",
    "../tests/EngineeringBim.Application.Tests/IfcRoofQuantityCorrectionTests.cs"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0015"
  ],
  "relatedLessons": [
    "EBIM-LES-0015"
  ],
  "relatedRegressions": [],
  "mode": "AUTOMATED",
  "testRef": "tests/EngineeringBim.Application.Tests/IfcRoofQuantityCorrectionTests.cs::WritesCorrectedQuantitiesAsStepReals"
}
```

## Registro e verificação

**Pré-condição:** amostra STEP fictícia do próprio teste. Não depende do Revit nem de IFC privado.

**Critério:** os quantitativos regravados têm ponto decimal e o valor esperado. Três testes cobrem o caso:

- `WritesCorrectedQuantitiesAsStepReals`: valor inteiro e os dois volumes gravados.
- `WritesExponentialQuantitiesWithDecimalPoint`: valor em notação exponencial.
- `WritesStepRealsRegardlessOfCurrentCulture`: execução com cultura pt-BR.

**Falha original, em 24/12/2026:** os três falharam antes da correção, com `6` e `6E-05`.

**Resultado depois:** no commit 42925bb, 142 testes locais passaram, nenhum ignorado, incluindo os dois com IFC privado. Build Release com 0 avisos. PASSED vale para esses cenários; a leitura por um validador IFC rigoroso não foi executada.

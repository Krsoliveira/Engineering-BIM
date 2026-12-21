# Teste de regressão | Verificar propriedades e quantitativos associados a paredes

## Metadados para o índice

```json
{
  "id": "EBIM-REG-0006",
  "type": "regression",
  "path": "regressions/EBIM-REG-0006.md",
  "status": "PASSED",
  "title": "Verificar propriedades e quantitativos associados a paredes no IFC do piloto",
  "stage": "VIS-004",
  "category": "exportação IFC",
  "context": "Revit 2026.5.10.38, exportação IFC4RV das vistas gerenciadas do piloto",
  "createdOn": "2026-12-21",
  "updatedOn": "2026-12-21",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "ifc",
    "property-sets",
    "quantitativos",
    "exportação"
  ],
  "evidence": [
    "../src/EngineeringBim.Revit/VisualExports/RevitVisualExportService.cs",
    "../tests/EngineeringBim.Application.Tests/IfcExportRegressionTests.cs"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-OBS-0011"
  ],
  "relatedErrors": [
    "EBIM-ERR-0006"
  ],
  "relatedLessons": [
    "EBIM-LES-0006"
  ],
  "relatedRegressions": [],
  "mode": "AUTOMATED",
  "testRef": "EngineeringBim.Application.Tests.IfcExportRegressionTests.PilotIfcContainsLinkedWallPropertiesAndQuantities"
}
```

## Caso reproduzível

Use um IFC exportado do piloto RES-001 R01 com paredes elegíveis. Configure ENGINEERING_BIM_IFC_REGRESSION_FILE com o caminho do arquivo e execute o projeto EngineeringBim.Application.Tests em Release.

O teste exige Pset_WallCommon e Qto_WallBaseQuantities com membros presentes e relações associadas à mesma parede. Sem a variável, o teste é ignorado.

## Evidência

Em 21/12/2026, o IFC anterior do plugin falhou como esperado. Os IFCs manuais e os dois novos IFCs do plugin passaram. Os hashes e as contagens da nova execução estão em EBIM-OBS-0011.

## Limites

O teste verifica as entidades e relações usadas pelo piloto. Não valida todo o esquema IFC, a geometria ou a exatidão dos quantitativos. A execução com arquivos reais depende de exportação autorizada no Revit.

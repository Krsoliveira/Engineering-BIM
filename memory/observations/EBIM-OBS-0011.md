# Observação | Evidências da validação IFC do piloto RES-001 R01

## Metadados para o índice

```json
{
  "id": "EBIM-OBS-0011",
  "type": "observation",
  "path": "observations/EBIM-OBS-0011.md",
  "status": "DRAFT",
  "title": "Evidências da validação IFC do piloto RES-001 R01",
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
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0006"
  ],
  "relatedLessons": [
    "EBIM-LES-0006"
  ],
  "relatedRegressions": [
    "EBIM-REG-0006"
  ]
}
```

## Execução

Em 21/12/2026, o plugin candidato exportou V01 e V02 no Revit 2026.5.10.38, usando uma cópia descartável. O Revit foi fechado sem salvar. O hash da cópia e do modelo de origem permaneceu igual. O manifesto original do plugin foi restaurado com hash conferido.

| Vista | IfcPropertySet | IfcElementQuantity | IfcRelDefinesByProperties | IfcWall | IfcFurniture |
|---|---:|---:|---:|---:|---:|
| V01 | 58 | 16 | 74 | 6 | 7 |
| V02 | 50 | 13 | 63 | 6 | 7 |

## Arquivos de evidência

A execução local foi IFC-candidato-20261221T134411Z-fcc96e92. Os IFCs exportados apresentaram os seguintes hashes SHA-256.

- V01 81006b589e795cd853d372a2bdd5e81eff4cb1ea143809163ebc55a0fa896b60
- V02 34d99e6b9e8519bc7ad4fb67ac769fd879ad56bb9fd1efceceee719aba881ac5

## Verificação

A suíte de aplicação passou com 78 testes e nenhum ignorado em cada IFC. O teste de regressão detectou a ausência dos conjuntos no IFC anterior do plugin. A inspeção de geometria e a conferência de valores para orçamento permanecem pendentes. Os modelos e IFCs não foram incluídos no repositório.

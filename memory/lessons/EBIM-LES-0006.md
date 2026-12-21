# Lição | Validar os conjuntos IFC efetivamente exportados

## Metadados para o índice

```json
{
  "id": "EBIM-LES-0006",
  "type": "lesson",
  "path": "lessons/EBIM-LES-0006.md",
  "status": "DRAFT",
  "title": "Validar os conjuntos IFC efetivamente exportados",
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
  "relatedLessons": [],
  "relatedRegressions": [
    "EBIM-REG-0006"
  ]
}
```

## Aprendizado

Um arquivo IFC com cabeçalho válido e elementos presentes pode estar sem propriedades e quantitativos. Na versão testada, a configuração do template de sessão foi necessária para obter os conjuntos esperados.

## Prevenção

Em exportações com elementos elegíveis, confira os conjuntos e as relações IFC com esses elementos. Preserve as configurações anteriores do template e reverta a transação. Teste novamente quando a versão do Revit ou do exportador mudar.

## Revisão

Em 21/12/2026, o piloto RES-001 R01 passou na verificação de V01 e V02. A lição permanece em DRAFT para revisão de aplicabilidade em outros projetos.

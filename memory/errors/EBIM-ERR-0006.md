# Erro | IFC exportado sem propriedades e quantitativos

## Metadados para o índice

```json
{
  "id": "EBIM-ERR-0006",
  "type": "error",
  "path": "errors/EBIM-ERR-0006.md",
  "status": "VALIDATED",
  "title": "IFC exportado sem propriedades e quantitativos",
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
  "relatedErrors": [],
  "relatedLessons": [
    "EBIM-LES-0006"
  ],
  "relatedRegressions": [
    "EBIM-REG-0006"
  ],
  "severity": "MEDIUM",
  "nonObvious": true
}
```

## Diagnóstico

O plugin produziu IFC4 com seis paredes e sete móveis por vista, sem conjuntos de propriedades ou quantitativos. A exportação manual de controle incluiu esses dados.

As opções em IFCExportOptions não foram suficientes no ambiente observado. A inspeção do exportador instalado indicou a leitura das opções no IFCParameterTemplate da sessão. A correção habilitou as duas propriedades desse template durante a exportação e restaurou os valores originais com reversão da transação.

## Encerramento

Em 21/12/2026, a nova exportação pelo plugin passou na regressão para V01 e V02. Os resultados e hashes estão em EBIM-OBS-0011. A conclusão se limita à versão e ao piloto testados. A causa interna completa e a validade dos valores para orçamento continuam sem auditoria independente.

## Revisão

Manter a lição e a regressão vinculadas. Reavaliar a configuração após mudanças do exportador IFC.

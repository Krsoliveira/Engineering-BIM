# Quantitativo corrigido gravado no IFC sem ponto decimal

## Metadados para o índice

```json
{
  "id": "EBIM-ERR-0015",
  "type": "error",
  "path": "errors/EBIM-ERR-0015.md",
  "status": "FIXED",
  "title": "Quantitativo corrigido gravado no IFC sem ponto decimal",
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
  "relatedErrors": [],
  "relatedLessons": [
    "EBIM-LES-0015"
  ],
  "relatedRegressions": [
    "EBIM-REG-0015"
  ],
  "severity": "LOW",
  "nonObvious": true
}
```

## Registro e verificação

**Observado:** a correção dos quantitativos de cobertura gravava `6` e `6E-05`. No formato STEP (ISO 10303-21), todo número REAL exige ponto decimal: `6.` e `6.E-05`.

**Causa confirmada:** `double.ToString("R")` do .NET omite o ponto quando não há casas decimais, também antes do expoente. Os testes anteriores conferiam o valor em memória e mascaravam as três instruções alteradas ao comparar o texto.

**Impacto:** um leitor rigoroso pode recusar o arquivo. Nenhuma recusa foi observada. As áreas e os volumes de cobertura do piloto têm casas decimais, portanto não devem ser afetados. Gravidade LOW por esse motivo.

**Correção:** a função `StepReal` acrescenta o ponto quando ele falta. O cálculo de [EBIM-ERR-0013](EBIM-ERR-0013.md) não mudou.

**Estado:** FIXED na issue #43 e no PR #44, commit 42925bb. Em 24/12/2026 faltavam o merge, a validação no Revit, a leitura por um validador IFC rigoroso e uma nova distribuição. O plugin instalado ainda não tem a correção.

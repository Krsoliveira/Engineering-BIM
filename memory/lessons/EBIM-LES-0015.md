# Conferir o texto gravado e não só o valor em memória

## Metadados para o índice

```json
{
  "id": "EBIM-LES-0015",
  "type": "lesson",
  "path": "lessons/EBIM-LES-0015.md",
  "status": "DRAFT",
  "title": "Conferir o texto gravado e não só o valor em memória",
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
  "relatedLessons": [],
  "relatedRegressions": [
    "EBIM-REG-0015"
  ]
}
```

## Registro e verificação

**Suposição que falhou:** um número correto em memória seria gravado corretamente. O formato numérico do .NET não segue a gramática do STEP.

**Sinal disponível antes:** a amostra do teste já resultava em área exatamente igual a 6, mas a comparação de texto trocava as instruções corrigidas por um marcador e escondia o que foi gravado.

**O que fazer:** ao escrever em um formato com gramática própria, usar uma única função de formatação e testar o texto produzido com valor inteiro, valor muito pequeno e cultura pt-BR. Se o teste ocultar um trecho para comparar o restante, conferir esse trecho separadamente.

**Onde não vale:** campos INTEGER do STEP não levam ponto. JSON aceita `6`, então o manifesto e o relatório de alterações não precisam dessa regra.

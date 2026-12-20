# Conhecimento | Clean Architecture e separação de responsabilidades

## Metadados para o índice

```json
{
  "id": "EBIM-KNW-0001",
  "type": "knowledge",
  "path": "knowledge/EBIM-KNW-0001.md",
  "status": "DRAFT",
  "title": "Clean Architecture e separação de responsabilidades",
  "stage": "MEM-003.C.3.A",
  "category": "arquitetura",
  "context": "Engineering-BIM, Model Inspector, C# 14 e .NET 10",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "csharp",
    "arquitetura",
    "clean-architecture"
  ],
  "evidence": [
    "https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures",
    "../src/EngineeringBim.Application/Features/ModelInspection/GetModelInfoHandler.cs",
    "../src/EngineeringBim.Revit/Readers/RevitModelInfoReader.cs",
    "../src/EngineeringBim.Revit.Host/Commands/InspectModelCommand.cs",
    "../tests/EngineeringBim.Application.Tests/GetModelInfoHandlerTests.cs",
    "../governance/decisions/ADR-001-015.md"
  ],
  "relatedDecisions": [
    "ADR-001",
    "ADR-006"
  ],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Conceito e aplicação

**Onde tratar um título em branco?** A direção das dependências permite decidir onde uma mudança deve ocorrer. Domain reúne regras de engenharia. Application coordena o caso de uso e define os dados de que precisa. O adaptador conhece a API do Revit. O Host inicia o comando e apresenta a resposta.

No Model Inspector, RevitModelInfoReader consulta o documento. GetModelInfoHandler.Execute usa o leitor e devolve uma cópia de ModelInfo com “Sem título” quando o título contém apenas espaços. Essa escolha pertence ao caso de uso atual. Não é uma regra de engenharia. O comando recebe o resultado sem repassar um Document ao núcleo.

Colocar o tratamento em cada caixa de diálogo permitiria textos específicos por interface, mas duplicaria o comportamento entre consumidores. Se houver tradução por idioma, reavaliar se o texto deve ficar na apresentação. Evitar referências a Autodesk em Domain e Application.

## Verificação e aprendizado

Preveja a saída para um ModelInfo com título composto por três espaços. Espera-se “Sem título” com os demais campos preservados. A leitura de BlankTitleGetsDisplayFallback confirma essa expectativa no código do teste. Qual camada precisaria mudar se apenas a janela devesse traduzir o texto?

## Revisão

Em 18/12/2026, o assistente comparou a documentação da Microsoft com ADR-001 e ADR-006 e o código local em C# 14 e .NET 10. A verificação foi documental. O exercício permanece sem execução. Revisar quando mudarem os contratos ou a organização do complemento.

- Microsoft Learn, [Common web application architectures](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures), versão online consultada em 18/12/2026. Seções consultadas — Clean architecture.
- [GetModelInfoHandler.cs](../../src/EngineeringBim.Application/Features/ModelInspection/GetModelInfoHandler.cs)
- [RevitModelInfoReader.cs](../../src/EngineeringBim.Revit/Readers/RevitModelInfoReader.cs)
- [InspectModelCommand.cs](../../src/EngineeringBim.Revit.Host/Commands/InspectModelCommand.cs)
- [GetModelInfoHandlerTests.cs](../../tests/EngineeringBim.Application.Tests/GetModelInfoHandlerTests.cs)
- [ADR-001-015.md](../../governance/decisions/ADR-001-015.md)

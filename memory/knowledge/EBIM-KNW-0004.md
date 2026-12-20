# Conhecimento | Injeção por construtor e composição manual no Host

## Metadados para o índice

```json
{
  "id": "EBIM-KNW-0004",
  "type": "knowledge",
  "path": "knowledge/EBIM-KNW-0004.md",
  "status": "DRAFT",
  "title": "Injeção por construtor e composição manual no Host",
  "stage": "MEM-003.C.3.A",
  "category": "arquitetura",
  "context": "Engineering-BIM, Model Inspector, C# 14 e .NET 10",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "csharp",
    "arquitetura",
    "injecao-de-dependencias"
  ],
  "evidence": [
    "https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview",
    "../src/EngineeringBim.Revit.Host/Bootstrap/CompositionRoot.cs",
    "../src/EngineeringBim.Revit.Host/Commands/InspectModelCommand.cs",
    "../src/EngineeringBim.Application/Features/ModelInspection/GetModelInfoHandler.cs",
    "../tests/EngineeringBim.Application.Tests/GetModelInfoHandlerTests.cs",
    "../governance/decisions/ADR-001-015.md",
    "../governance/decisions/ADR-016-025.md"
  ],
  "relatedDecisions": [
    "ADR-007",
    "ADR-021"
  ],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Conceito e aplicação

**Quem escolhe a implementação de IModelInfoReader?** O construtor de GetModelInfoHandler recebe um leitor e rejeita uma referência nula. O Host escolhe a implementação em CompositionRoot.CreateInspector. O comando fornece a UIApplication da execução atual.

Trecho de CompositionRoot.cs

```csharp
internal static GetModelInfoHandler CreateInspector(UIApplication app) =>
    new(new RevitModelInfoReader(app));
```

O primeiro new cria o handler indicado pelo tipo de retorno. O segundo cria seu leitor. Nos testes, um leitor controlado pode ocupar o mesmo parâmetro. Um leitor nulo viola o contrato de construção. Um leitor válido pode devolver null ao consultar um documento ausente.

A Microsoft descreve o contêiner integrado do .NET. A ADR-007 reserva sua adoção para quando o volume de serviços justificar a complexidade. A ADR-021 descreve a composição manual como planejada e o código consultado já mostra essa implementação para o inspetor. Evitar guardar um documento global que possa ser fechado.

## Verificação e aprendizado

Considere duas chamadas de Execute com o mesmo leitor controlado. Na primeira, ele fornece dados. Na segunda, retorna null. Esperam-se duas leituras e nenhum reaproveitamento do primeiro resultado. A inspeção de ReadsOncePerExecutionAndNeverReturnsStaleData confirma essas asserções. Qual risco surgiria se o handler mantivesse o primeiro resultado em cache?

## Revisão

Em 18/12/2026, o assistente comparou a documentação da Microsoft com ADR-007 e ADR-021 e o código local em C# 14 e .NET 10. A verificação foi documental. O exercício permanece sem execução. Revisar quando mudarem os contratos ou a organização do complemento.

- Microsoft Learn, [Dependency injection in .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview), versão online consultada em 18/12/2026. Seções consultadas — The concept e Constructor injection behavior.
- [CompositionRoot.cs](../../src/EngineeringBim.Revit.Host/Bootstrap/CompositionRoot.cs)
- [InspectModelCommand.cs](../../src/EngineeringBim.Revit.Host/Commands/InspectModelCommand.cs)
- [GetModelInfoHandler.cs](../../src/EngineeringBim.Application/Features/ModelInspection/GetModelInfoHandler.cs)
- [GetModelInfoHandlerTests.cs](../../tests/EngineeringBim.Application.Tests/GetModelInfoHandlerTests.cs)
- [ADR-001-015.md](../../governance/decisions/ADR-001-015.md)
- [ADR-016-025.md](../../governance/decisions/ADR-016-025.md)

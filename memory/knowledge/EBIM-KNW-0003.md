# Conhecimento | Ports and Adapters e independência do domínio

## Metadados para o índice

```json
{
  "id": "EBIM-KNW-0003",
  "type": "knowledge",
  "path": "knowledge/EBIM-KNW-0003.md",
  "status": "DRAFT",
  "title": "Ports and Adapters e independência do domínio",
  "stage": "MEM-003.C.3.A",
  "category": "arquitetura",
  "context": "Engineering-BIM, Model Inspector, C# 14 e .NET 10",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "csharp",
    "arquitetura",
    "ports-and-adapters"
  ],
  "evidence": [
    "https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures",
    "../src/EngineeringBim.Application/Features/ModelInspection/IModelInfoReader.cs",
    "../src/EngineeringBim.Application/Features/ModelInspection/ModelInfo.cs",
    "../src/EngineeringBim.Revit/Readers/RevitModelInfoReader.cs",
    "../src/EngineeringBim.Application/Features/ModelInspection/GetModelInfoHandler.cs",
    "../tests/EngineeringBim.Application.Tests/GetModelInfoHandlerTests.cs",
    "../governance/decisions/ADR-001-015.md"
  ],
  "relatedDecisions": [
    "ADR-003",
    "ADR-006"
  ],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Conceito e aplicação

**Como testar a consulta sem abrir o Revit?** A porta de saída é o contrato que Application precisa para obter informações. O adaptador traduz os recursos do ambiente para esse contrato. A chamada em execução chega ao leitor concreto, enquanto a referência de compilação do adaptador aponta para o contrato em Application.

```csharp
public interface IModelInfoReader
{
    ModelInfo? Read();
}
```

RevitModelInfoReader implementa a porta. Se o documento estiver ausente ou inválido, retorna null. Em caso válido, mapeia título, versão, build e indicadores de família e compartilhamento para ModelInfo. Uma exceção de leitura tem significado diferente de um documento ausente.

Retornar Document diretamente exigiria que o consumidor conhecesse a API da Autodesk. O contrato atual mantém esses tipos fora do núcleo. Adicionar dados ao contrato só se o caso de uso precisar deles.

## Verificação e aprendizado

Substitua mentalmente o adaptador por um leitor que retorna null e depois por outro que lança InvalidOperationException. Espera-se que Execute devolva null no primeiro cenário e propague a falha no segundo. A inspeção do handler e de ReadFailureIsDistinctFromNoDocument confirma a distinção. Como o Host deve comunicar cada situação ao usuário?

## Revisão

Em 18/12/2026, o assistente comparou a documentação da Microsoft com ADR-003 e ADR-006 e o código local em C# 14 e .NET 10. A verificação foi documental. O exercício permanece sem execução. Revisar quando mudarem os contratos ou a organização do complemento.

- Microsoft Learn, [Common web application architectures](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures), versão online consultada em 18/12/2026. Seções consultadas — Clean architecture e Application Core.
- [IModelInfoReader.cs](../../src/EngineeringBim.Application/Features/ModelInspection/IModelInfoReader.cs)
- [ModelInfo.cs](../../src/EngineeringBim.Application/Features/ModelInspection/ModelInfo.cs)
- [RevitModelInfoReader.cs](../../src/EngineeringBim.Revit/Readers/RevitModelInfoReader.cs)
- [GetModelInfoHandler.cs](../../src/EngineeringBim.Application/Features/ModelInspection/GetModelInfoHandler.cs)
- [GetModelInfoHandlerTests.cs](../../tests/EngineeringBim.Application.Tests/GetModelInfoHandlerTests.cs)
- [ADR-001-015.md](../../governance/decisions/ADR-001-015.md)

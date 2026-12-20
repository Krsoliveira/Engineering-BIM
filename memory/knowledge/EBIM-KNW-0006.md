# Conhecimento | Separação entre o adaptador do Revit e o Host

## Metadados para o índice

```json
{
  "id": "EBIM-KNW-0006",
  "type": "knowledge",
  "path": "knowledge/EBIM-KNW-0006.md",
  "status": "DRAFT",
  "title": "Separação entre o adaptador do Revit e o Host",
  "stage": "MEM-003.C.3.B",
  "category": "integração Revit",
  "context": "Engineering-BIM, Revit 2026.5.1, build 26.5.10.38, .NET 10",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "dotnet",
    "arquitetura"
  ],
  "evidence": [
    "https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API/files/Revit_API_Developers_Guide/Introduction/Add_In_Integration/Revit_API_Revit_API_Developers_Guide_Introduction_Add_In_Integration_External_Commands_html.html",
    "https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures",
    "../governance/decisions/ADR-016-025.md",
    "../src/EngineeringBim.Revit.Host/Commands/InspectModelCommand.cs",
    "../src/EngineeringBim.Revit/Readers/RevitModelInfoReader.cs",
    "../src/EngineeringBim.Revit.Host/Bootstrap/CompositionRoot.cs",
    "../src/EngineeringBim.Application/Features/ModelInspection/IModelInfoReader.cs"
  ],
  "relatedDecisions": [
    "ADR-003",
    "ADR-016",
    "ADR-021"
  ],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Conceito e aplicação

**Quem recebe o comando e quem lê os dados?** O Revit chama Execute em uma implementação de IExternalCommand. A divisão em dois projetos é uma decisão do Engineering-BIM. Ela aplica o princípio de manter os contratos no núcleo e as implementações externas na periferia.

1. No Host, InspectModelCommand recebe o contexto e chama CompositionRoot.CreateInspector.
2. O Host instancia o leitor concreto e o entrega ao GetModelInfoHandler por meio de IModelInfoReader.
3. No adaptador EngineeringBim.Revit, RevitModelInfoReader traduz dados da API para ModelInfo. Application coordena o caso de uso.
4. O Host apresenta o resultado e devolve o estado do comando ao Revit.

Concentrar a leitura e o diálogo em Execute reduziria o número de classes, mas dificultaria substituir a origem dos dados em testes. O adaptador referencia Application. O Host referencia ambos. Evite fazer Application depender do Host ou de objetos Autodesk.

## Verificação e aprendizado

Onde alterar somente o texto do diálogo? No Host. E se a origem de uma propriedade mudar sem mudar o contrato? No leitor. A inspeção do fluxo confirmou essas fronteiras. Se uma informação nova precisar chegar ao usuário, quais mudanças seriam necessárias no contrato, no mapeamento e na apresentação?

## Revisão

Em 18/12/2026, o assistente comparou as fontes oficiais com as referências locais e as decisões ADR-003, ADR-016, ADR-021. Revisão documental, sem execução do exercício. Reavaliar ao mudar a build do Revit, o runtime ou a implementação.

- [Autodesk Revit 2026 — External Commands, Execute](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API/files/Revit_API_Developers_Guide/Introduction/Add_In_Integration/Revit_API_Revit_API_Developers_Guide_Introduction_Add_In_Integration_External_Commands_html.html)
- [Microsoft Learn — Common web application architectures, Clean architecture](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures)
- [ADR-016-025.md](../../governance/decisions/ADR-016-025.md)
- [InspectModelCommand.cs](../../src/EngineeringBim.Revit.Host/Commands/InspectModelCommand.cs)
- [RevitModelInfoReader.cs](../../src/EngineeringBim.Revit/Readers/RevitModelInfoReader.cs)
- [CompositionRoot.cs](../../src/EngineeringBim.Revit.Host/Bootstrap/CompositionRoot.cs)
- [IModelInfoReader.cs](../../src/EngineeringBim.Application/Features/ModelInspection/IModelInfoReader.cs)

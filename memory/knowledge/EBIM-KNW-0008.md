# Conhecimento | Documento ativo, contexto da API e comandos somente leitura

## Metadados para o índice

```json
{
  "id": "EBIM-KNW-0008",
  "type": "knowledge",
  "path": "knowledge/EBIM-KNW-0008.md",
  "status": "DRAFT",
  "title": "Documento ativo, contexto da API e comandos somente leitura",
  "stage": "MEM-003.C.3.B",
  "category": "integração Revit",
  "context": "Engineering-BIM, Revit 2026.5.1, build 26.5.10.38, .NET 10",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "dotnet",
    "documento-ativo"
  ],
  "evidence": [
    "https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API/files/Revit_API_Developers_Guide/Introduction/Add_In_Integration/Revit_API_Revit_API_Developers_Guide_Introduction_Add_In_Integration_External_Commands_html.html",
    "https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API-MainReference/files/html/84254a1f-7bba-885a-ce65-e68fc238fddb.htm",
    "../governance/decisions/ADR-016-025.md",
    "../src/EngineeringBim.Revit.Host/Commands/InspectModelCommand.cs",
    "../src/EngineeringBim.Revit/Readers/RevitModelInfoReader.cs"
  ],
  "relatedDecisions": [
    "ADR-012",
    "ADR-020",
    "ADR-022"
  ],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Conceito e aplicação

**Quando obter o documento?** A cada execução, dentro do contexto fornecido pelo Revit. A ADR-022 orienta manter chamadas da API na thread principal, em contexto válido. Para processamento independente, extrair dados próprios antes de delegar trabalho. Guardar um Document estático pode manter uma referência a um modelo fechado ou ao projeto anterior.

Trecho de RevitModelInfoReader.Read

```csharp
var document = application.ActiveUIDocument?.Document;
if (document is null || !document.IsValidObject) return null;
```

O leitor cria ModelInfo com dados do documento válido. O Host trata a ausência de informações com Result.Cancelled. Uma falha inesperada segue o tratamento de erro do comando. A verificação de validade não autoriza uso em outra thread.

InspectModelCommand usa [Transaction(TransactionMode.ReadOnly)]. Nesse modo, o comando não pode iniciar transação durante sua execução. Uma futura edição do modelo exigirá outro fluxo, com autorização e tratamento de transações próprios.

## Verificação e aprendizado

Imagine duas execuções sucessivas. Na primeira há um projeto válido. Na segunda não há documento ativo. Espera-se exibir os dados do primeiro projeto apenas na primeira execução e cancelar a segunda. A leitura do código confirma a consulta por execução e o tratamento de ausência. Como garantir que uma futura janela sem modo não reutilize um documento fechado?

## Revisão

Em 18/12/2026, o assistente comparou as fontes oficiais com as referências locais e as decisões ADR-012, ADR-020, ADR-022. Revisão documental, sem execução do exercício. Reavaliar ao mudar a build do Revit, o runtime ou a implementação.

- [Autodesk Revit 2026 — External Commands, Execute e ExternalCommandData](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API/files/Revit_API_Developers_Guide/Introduction/Add_In_Integration/Revit_API_Revit_API_Developers_Guide_Introduction_Add_In_Integration_External_Commands_html.html)
- [Autodesk Revit API 2026 — TransactionMode Enumeration, ReadOnly](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API-MainReference/files/html/84254a1f-7bba-885a-ce65-e68fc238fddb.htm)
- [ADR-016-025.md](../../governance/decisions/ADR-016-025.md)
- [InspectModelCommand.cs](../../src/EngineeringBim.Revit.Host/Commands/InspectModelCommand.cs)
- [RevitModelInfoReader.cs](../../src/EngineeringBim.Revit/Readers/RevitModelInfoReader.cs)

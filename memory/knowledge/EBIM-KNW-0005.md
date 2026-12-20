# Conhecimento | Compatibilidade entre a build do Revit, as DLLs da API e o .NET

## Metadados para o índice

```json
{
  "id": "EBIM-KNW-0005",
  "type": "knowledge",
  "path": "knowledge/EBIM-KNW-0005.md",
  "status": "DRAFT",
  "title": "Compatibilidade entre a build do Revit, as DLLs da API e o .NET",
  "stage": "MEM-003.C.3.B",
  "category": "integração Revit",
  "context": "Engineering-BIM, Revit 2026.5.1, build 26.5.10.38, .NET 10",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "dotnet",
    "compatibilidade"
  ],
  "evidence": [
    "https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API/files/Revit_API_Developers_Guide/Introduction/Getting_Started/Welcome_to_the_Revit_Platform_API/Revit_API_Revit_API_Developers_Guide_Introduction_Getting_Started_Welcome_to_the_Revit_Platform_API_Development_Requirements_html.html",
    "https://help.autodesk.com/view/RVT/2026/ENU/?guid=RevitReleaseNotes_2026updates_2026_5_1_html",
    "https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-messages/cs1705",
    "../documentation/Matriz-Compatibilidade.md",
    "../src/Revit.Build.props",
    "../governance/decisions/ADR-001-015.md"
  ],
  "relatedDecisions": [
    "ADR-004",
    "ADR-011"
  ],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0001"
  ],
  "relatedLessons": [
    "EBIM-LES-0001"
  ],
  "relatedRegressions": [
    "EBIM-REG-0001"
  ]
}
```

## Conceito e aplicação

**Como escolher o alvo de compilação?** Identifique a build instalada e confira a versão de System.Runtime referenciada por RevitAPI.dll e RevitAPIUI.dll. O ano comercial sozinho pode induzir a erro. O guia geral de 2026 cita .NET 8. As notas da atualização 2026.5.1 listam o Windows Desktop Runtime 10.0.10 x64. A lista de componentes instalados, por si só, não determina o alvo do plugin.

Na matriz local, a build 26.5.10.38 tem assemblies da API 26.5.10.0 que referenciam System.Runtime 10.0.0.0. O experimento com net8.0-windows gerou CS1705 porque uma dependência exigia versão superior à referenciada. A compilação histórica passou com net10.0-windows, x64 e C# 14. O arquivo Revit.Build.props centraliza o alvo da integração e mantém Private="false" nas referências Autodesk.

Reavaliar as duas DLLs ao mudar a build. Compilar, carregar o complemento e validar o comando são verificações distintas.

## Verificação e aprendizado

Um computador informa apenas “Revit 2026”. Já é possível reutilizar o alvo local? Ainda faltam a build e as referências das duas DLLs. A comparação documental explica a falha histórica do [EBIM-ERR-0001](../errors/EBIM-ERR-0001.md). A confirmação experimental segue no [protocolo planejado](../regressions/EBIM-REG-0001.md).

## Revisão

Em 18/12/2026, o assistente comparou as fontes oficiais com as referências locais e as decisões ADR-004, ADR-011. Revisão documental, sem execução do exercício. Reavaliar ao mudar a build do Revit, o runtime ou a implementação.

- [Autodesk Revit 2026 — Development Requirements](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API/files/Revit_API_Developers_Guide/Introduction/Getting_Started/Welcome_to_the_Revit_Platform_API/Revit_API_Revit_API_Developers_Guide_Introduction_Getting_Started_Welcome_to_the_Revit_Platform_API_Development_Requirements_html.html)
- [Autodesk — 2026.5.1 Update, componentes de runtime](https://help.autodesk.com/view/RVT/2026/ENU/?guid=RevitReleaseNotes_2026updates_2026_5_1_html)
- [Microsoft Learn — Compiler Error CS1705](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-messages/cs1705)
- [Matriz-Compatibilidade.md](../../documentation/Matriz-Compatibilidade.md)
- [Revit.Build.props](../../src/Revit.Build.props)
- [ADR-001-015.md](../../governance/decisions/ADR-001-015.md)

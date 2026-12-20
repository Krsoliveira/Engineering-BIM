# Conhecimento | Isolamento de dependências entre complementos do Revit

## Metadados para o índice

```json
{
  "id": "EBIM-KNW-0007",
  "type": "knowledge",
  "path": "knowledge/EBIM-KNW-0007.md",
  "status": "DRAFT",
  "title": "Isolamento de dependências entre complementos do Revit",
  "stage": "MEM-003.C.3.B",
  "category": "integração Revit",
  "context": "Engineering-BIM, Revit 2026.5.1, build 26.5.10.38, .NET 10",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "dotnet",
    "dependencias"
  ],
  "evidence": [
    "https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API/files/Revit_API_Developers_Guide/Introduction/Add_In_Integration/Revit_API_Revit_API_Developers_Guide_Introduction_Add_In_Integration_Add_in_Dependency_Isolation_html.html",
    "https://learn.microsoft.com/en-us/dotnet/core/dependency-loading/understanding-assemblyloadcontext",
    "../governance/decisions/ADR-016-025.md",
    "../documentation/PROJECT-STATUS.md",
    "../src/Revit.Build.props"
  ],
  "relatedDecisions": [
    "ADR-017",
    "ADR-019",
    "ADR-024"
  ],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Conceito e aplicação

**Por que dois complementos podem disputar uma DLL mesmo em pastas diferentes?** Uma pasta organiza arquivos. O AssemblyLoadContext determina como o .NET resolve assemblies. Um contexto aceita uma versão por nome simples de assembly. Contextos separados permitem resolver versões diferentes, mas tipos de cópias distintas de uma biblioteca podem ter identidades incompatíveis.

Para Revit 2026, a Autodesk documenta UseRevitContext com valor padrão true. A opção False solicita isolamento para os complementos do mesmo manifesto. Avaliar o conjunto de entradas antes de propor essa configuração. A separação de dependências não restringe permissões do processo. Manter as DLLs da API fornecidas pelo Revit fora do pacote local.

A ADR-017 propõe avaliar a opção. O histórico FND-005.B.3.C.4.A registra o contexto EngineeringBim.Revit2026 e a inicialização do pyRevit. Essa observação é limitada àquela combinação. O manifesto instalado não foi reinspecionado nesta etapa.

## Verificação e aprendizado

Dois plugins precisam de versões incompatíveis de uma biblioteca. Que evidência procurar? Comparar nomes, versões, caminhos e contextos efetivos de carregamento, depois verificar as funções afetadas em ambiente autorizado. A revisão encontrou evidência de inicialização. A compatibilidade funcional entre todas as versões permanece em aberto.

## Revisão

Em 18/12/2026, o assistente comparou as fontes oficiais com as referências locais e as decisões ADR-017, ADR-019, ADR-024. Revisão documental, sem execução do exercício. Reavaliar ao mudar a build do Revit, o runtime ou a implementação.

- [Autodesk Revit 2026 — Add-in Dependency Isolation, UseRevitContext](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API/files/Revit_API_Developers_Guide/Introduction/Add_In_Integration/Revit_API_Revit_API_Developers_Guide_Introduction_Add_In_Integration_Add_in_Dependency_Isolation_html.html)
- [Microsoft Learn — About AssemblyLoadContext, Versioning rules e múltiplos contextos](https://learn.microsoft.com/en-us/dotnet/core/dependency-loading/understanding-assemblyloadcontext)
- [ADR-016-025.md](../../governance/decisions/ADR-016-025.md)
- [PROJECT-STATUS.md](../../documentation/PROJECT-STATUS.md)
- [Revit.Build.props](../../src/Revit.Build.props)

# Acerto | SDK e cache NuGet dedicados ao Engineering-BIM no disco D

## Metadados para o índice

```json
{
  "id": "EBIM-SUC-0001",
  "type": "success",
  "path": "successes/EBIM-SUC-0001.md",
  "status": "DRAFT",
  "title": "SDK e cache NuGet dedicados ao Engineering-BIM no disco D",
  "stage": "FND-004",
  "category": "ambiente",
  "context": "PowerShell dedicado, SDK 10.0.405 e NuGet",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "dotnet",
    "nuget"
  ],
  "evidence": [
    "../scripts/Activate-EngineeringBIM.ps1",
    "../governance/decisions/ADR-001-015.md"
  ],
  "relatedDecisions": [
    "ADR-010"
  ],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Resultado reproduzível

O objetivo era usar ferramentas do projeto sem mudar a configuração global dos demais ambientes. O script de ativação define DOTNET_ROOT na pasta .tools/dotnet e NUGET_PACKAGES em .cache/nuget/packages, ambas sob D:\Engineering-BIM. A ADR-010 registra o SDK 10.0.405. A leitura do script confirma os destinos configurados. A resolução efetiva depende do processo em execução.

Os processos filhos herdam as variáveis temporárias, inclusive APPDATA e LOCALAPPDATA. Outros processos do mesmo usuário ainda podem acessar as pastas.

## Reutilização

Em uma validação autorizada, ativar o ambiente em PowerShell dedicado e conferir o executável resolvido, a versão do SDK e o caminho do cache. Interromper a compilação se os destinos divergirem. Abrir o Revit apenas sob autorização, pelo perfil real do Windows. Rever os caminhos ao mudar a raiz ou o SDK.

## Revisão

Fontes consultadas em MEM-003.C.2.A

- [Activate-EngineeringBIM.ps1](../../scripts/Activate-EngineeringBIM.ps1)
- [ADR-001-015.md](../../governance/decisions/ADR-001-015.md)

Em 18/12/2026, o assistente conferiu as referências documentais relacionadas a ADR-010. O registro descreve a etapa FND-004. A data de criação é a do rascunho. A confirmação em execução atual permanece pendente.

# Acerto | Compilação do experimento com as DLLs do Revit 2026.5.1

## Metadados para o índice

```json
{
  "id": "EBIM-SUC-0002",
  "type": "success",
  "path": "successes/EBIM-SUC-0002.md",
  "status": "DRAFT",
  "title": "Compilação do experimento com as DLLs do Revit 2026.5.1",
  "stage": "FND-004.C.1",
  "category": "compatibilidade",
  "context": "RevitApiProbe, build 26.5.10.38, x64",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "dotnet",
    "CS1705"
  ],
  "evidence": [
    "../documentation/Matriz-Compatibilidade.md",
    "../documentation/CHANGELOG.md"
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

## Resultado reproduzível

O critério era compilar o experimento com as duas DLLs locais da API. O alvo net8.0-windows produziu CS1705. RevitAPI.dll e RevitAPIUI.dll referenciavam System.Runtime 10.0.0.0. A revisão adotou net10.0-windows, C# 14 e x64. A matriz também registra que habilitar o suporte a Windows Forms resolveu conflitos de referências observados com WPF sozinho.

O histórico confirma a compilação bem-sucedida. O resultado se limita ao experimento e à build indicada. Carregamento e funcionamento no Revit exigem evidências próprias.

## Reutilização

Conferir a build e as referências de ambas as DLLs antes de escolher o alvo. Em execução autorizada, seguir [EBIM-REG-0001](../regressions/EBIM-REG-0001.md). O protocolo continua planejado. Consultar [EBIM-ERR-0001](../errors/EBIM-ERR-0001.md) e [EBIM-LES-0001](../lessons/EBIM-LES-0001.md) ao mudar de build.

## Revisão

Fontes consultadas em MEM-003.C.2.A

- [Matriz-Compatibilidade.md](../../documentation/Matriz-Compatibilidade.md)
- [CHANGELOG.md](../../documentation/CHANGELOG.md)

Em 18/12/2026, o assistente conferiu as referências documentais relacionadas a ADR-004, ADR-011. O registro descreve a etapa FND-004.C.1. A data de criação é a do rascunho. A confirmação em execução atual permanece pendente.

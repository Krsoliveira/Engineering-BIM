# Acerto | Separação inicial entre Domain e Application

## Metadados para o índice

```json
{
  "id": "EBIM-SUC-0003",
  "type": "success",
  "path": "successes/EBIM-SUC-0003.md",
  "status": "DRAFT",
  "title": "Separação inicial entre Domain e Application",
  "stage": "FND-005.B.1",
  "category": "arquitetura",
  "context": "Núcleo portátil em net10.0",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "csharp",
    "arquitetura"
  ],
  "evidence": [
    "../documentation/CHANGELOG.md",
    "../src/EngineeringBim.Domain/EngineeringBim.Domain.csproj",
    "../src/EngineeringBim.Application/EngineeringBim.Application.csproj"
  ],
  "relatedDecisions": [
    "ADR-001",
    "ADR-002",
    "ADR-003",
    "ADR-006"
  ],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Resultado reproduzível

O objetivo era manter as regras do domínio independentes da API da Autodesk. A solução começou com dois projetos de núcleo. A inspeção dos arquivos atuais confirma que ambos usam net10.0 e que a referência entre projetos segue de Application para Domain. Domain não declara referência de projeto para Application.

Essa divisão permite testar o núcleo separadamente. Os arquivos de projeto, isoladamente, não comprovam todas as dependências transitivas nem o comportamento dentro do Revit.

## Reutilização

Ao adicionar um caso de uso, manter a coordenação em Application e as regras de negócio em Domain. Conferir o sentido das referências e reservar os tipos Autodesk à integração. Quando autorizado, verificar as fronteiras com a suíte de arquitetura. Revisar a decisão se surgir dependência de plataforma no núcleo.

## Revisão

Fontes consultadas em MEM-003.C.2.A

- [CHANGELOG.md](../../documentation/CHANGELOG.md)
- [EngineeringBim.Domain.csproj](../../src/EngineeringBim.Domain/EngineeringBim.Domain.csproj)
- [EngineeringBim.Application.csproj](../../src/EngineeringBim.Application/EngineeringBim.Application.csproj)

Em 18/12/2026, o assistente conferiu as referências documentais relacionadas a ADR-001, ADR-002, ADR-003, ADR-006. O registro descreve a etapa FND-005.B.1. A data de criação é a do rascunho. A confirmação em execução atual permanece pendente.

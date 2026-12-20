# Acerto | Testes portáteis aprovados em Release no ambiente local

## Metadados para o índice

```json
{
  "stage": "FND-007 / FND-009 / FND-010 / MEM-003",
  "category": "governança",
  "context": "Documentação local, GitHub privado e testes portáteis",
  "createdOn": "2026-12-20",
  "updatedOn": "2026-12-20",
  "validity": "DRAFT",
  "tags": [
    "governanca",
    "ia-memory"
  ],
  "evidence": [
    "../documentation/GitHub-Governanca.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-SES-0018"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": [],
  "id": "EBIM-SUC-0010",
  "type": "success",
  "path": "successes/EBIM-SUC-0010.md",
  "status": "DRAFT",
  "title": "Testes portáteis aprovados em Release no ambiente local"
}
```

## Resultado reproduzível

Na raiz do workspace, ativar o ambiente isolado com scripts/Activate-EngineeringBIM.ps1. Restaurar cada projeto de teste portátil com --locked-mode e executar dotnet test --project com configuração Release e --no-restore.

A execução local aprovou 26 testes. Domínio teve 2, aplicação teve 9 e arquitetura teve 15. Todos tiveram zero falhas e zero ignorados.

## Reutilização

O resultado se limita ao SDK 10.0.405 e aos projetos portáteis nesta máquina. A integração com o Revit e o workflow remoto precisam de validações próprias.

## Revisão

Resultado observado nesta etapa. O workflow do GitHub ainda não foi executado.

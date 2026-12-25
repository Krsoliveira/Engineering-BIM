# Lição | Conferir o arquivo do projeto antes de executar dotnet test

## Metadados para o índice

```json
{
  "stage": "VIS-003",
  "category": "ferramentas de teste",
  "context": "Execução de dotnet test com caminho de projeto inexistente",
  "createdOn": "2026-12-17",
  "updatedOn": "2026-12-24",
  "validity": "DRAFT",
  "tags": [
    "dotnet",
    "mtp",
    "testes"
  ],
  "evidence": [
    "errors/EBIM-ERR-0016.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0016"
  ],
  "relatedLessons": [],
  "relatedRegressions": [
    "EBIM-REG-0016"
  ],
  "id": "EBIM-LES-0016",
  "type": "lesson",
  "path": "lessons/EBIM-LES-0016.md",
  "status": "DRAFT",
  "title": "Conferir o arquivo do projeto antes de executar dotnet test"
}
```

## Aprendizado

Uma pasta de testes pode existir sem conter um projeto executável. Validar o arquivo .csproj com Test-Path -PathType Leaf antes de chamar dotnet test e selecionar o projeto explicitamente.

## Prevenção

Usar o protocolo EBIM-REG-0016 para verificar a interrupção antecipada diante de um caminho ausente.

## Revisão

Lição em rascunho ligada a EBIM-ERR-0016.

## Numeração

Criado em uma cópia local como EBIM-LES-0005, número que a main já usava para outro assunto. Renumerado para EBIM-LES-0016 em 24/12/2026, sem mudança de conteúdo técnico.

# Erro | Caminho de projeto inexistente produziu execução de testes da solução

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
    "sessions/EBIM-SES-0019.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [
    "EBIM-LES-0016"
  ],
  "relatedRegressions": [
    "EBIM-REG-0016"
  ],
  "id": "EBIM-ERR-0016",
  "type": "error",
  "path": "errors/EBIM-ERR-0016.md",
  "status": "INVESTIGATING",
  "title": "Caminho de projeto inexistente produziu execução de testes da solução",
  "severity": "LOW",
  "nonObvious": true
}
```

## Sintoma

Uma chamada de dotnet test recebeu um caminho de .csproj inexistente, formado a partir de uma pasta vazia. A saída mostrou tentativas nos três projetos da solução, zero testes executados e código 5.

## Causa e correção

A pasta de testes do validador existia sem arquivo de projeto. O comportamento interno da interpretação pelo CLI não foi confirmado. A chamada seguinte verificou a existência de cada .csproj e executou explicitamente os três projetos válidos.

## Impacto e prevenção

A tentativa gerou uma falha de execução sem falhas de teste do produto. Conferir os arquivos antes de chamar o CLI. O protocolo EBIM-REG-0016 permanece planejado.

## Revisão

Causa do caminho inválido confirmada. A regressão ainda aguarda verificação.

## Numeração

Criado em uma cópia local como EBIM-ERR-0005, número que a main já usava para outro assunto. Renumerado para EBIM-ERR-0016 em 24/12/2026, sem mudança de conteúdo técnico.

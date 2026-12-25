# Teste de regressão | Interromper a execução quando o projeto de teste não existe

## Metadados para o índice

```json
{
  "stage": "VIS-003",
  "category": "ferramentas de teste",
  "context": "Protocolo de verificação do caminho de projeto de teste",
  "createdOn": "2026-12-17",
  "updatedOn": "2026-12-24",
  "validity": "DRAFT",
  "tags": [
    "dotnet",
    "mtp",
    "regressao"
  ],
  "evidence": [],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0016"
  ],
  "relatedLessons": [
    "EBIM-LES-0016"
  ],
  "relatedRegressions": [],
  "id": "EBIM-REG-0016",
  "type": "regression",
  "path": "regressions/EBIM-REG-0016.md",
  "status": "PLANNED",
  "title": "Interromper a execução quando o projeto de teste não existe",
  "mode": "MANUAL",
  "testRef": "Protocolo EBIM-REG-0016"
}
```

## Caso reproduzível

Preparar um caminho sintético para um .csproj inexistente. Aplicar a verificação Test-Path -LiteralPath com -PathType Leaf antes de executar dotnet test. Confirmar que a rotina informa a ausência e interrompe a chamada ao CLI.

Repetir com um caminho de projeto existente. Confirmar que a rotina permite a execução do projeto selecionado.

## Evidência e limites

O incidente original e a correção do comando foram observados em EBIM-SES-0019. O protocolo de regressão ainda não foi executado de forma controlada.

## Revisão

PLANNED. Registrar a evidência da execução autorizada antes de encerrar o erro.

## Numeração

Criado em uma cópia local como EBIM-REG-0005, número que a main já usava para outro assunto. Renumerado para EBIM-REG-0016 em 24/12/2026, sem mudança de conteúdo técnico.

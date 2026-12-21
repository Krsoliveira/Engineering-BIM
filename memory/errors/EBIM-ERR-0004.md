# Erro | Leitura do hash do RVT bloqueada enquanto o arquivo estava em uso

## Metadados para o índice

```json
{
  "stage": "FND-007 / FND-009 / FND-010 / MEM-003",
  "category": "acesso a arquivos",
  "context": "RVT de trabalho aberto durante a consolidação documental",
  "createdOn": "2026-12-20",
  "updatedOn": "2026-12-21",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "arquivo",
    "sha256"
  ],
  "evidence": [
    "sessions/EBIM-SES-0018.md",
    "../scripts/Test-FileSharing.ps1"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [
    "EBIM-LES-0004"
  ],
  "relatedRegressions": [
    "EBIM-REG-0004"
  ],
  "id": "EBIM-ERR-0004",
  "type": "error",
  "path": "errors/EBIM-ERR-0004.md",
  "status": "INVESTIGATING",
  "title": "Leitura do hash do RVT bloqueada enquanto o arquivo estava em uso",
  "severity": "LOW",
  "nonObvious": true
}
```

## Diagnóstico

A leitura para SHA-256 do RVT de trabalho retornou uma mensagem de arquivo em uso por outro processo durante a consolidação documental. O DWG e o template puderam ser lidos. A identidade do processo que manteve o bloqueio não foi comprovada.

## Verificação controlada

Em 21/12/2026, o [protocolo sintético](../../scripts/Test-FileSharing.ps1) reproduziu a violação de compartilhamento no Windows. A leitura após liberar o handle produziu o hash esperado. Nenhum modelo foi alterado e nenhum processo foi encerrado.

## Encerramento

A regressão EBIM-REG-0004 passou para o cenário sintético. O erro histórico permanece em investigação porque o processo responsável pelo bloqueio original não foi identificado. A lição EBIM-LES-0004 permanece em revisão.

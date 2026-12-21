# Lição | Verificar disponibilidade do arquivo antes de calcular o hash

## Metadados para o índice

```json
{
  "stage": "FND-007 / FND-009 / FND-010 / MEM-003",
  "category": "acesso a arquivos",
  "context": "Arquivos BIM em uso por outro processo",
  "createdOn": "2026-12-20",
  "updatedOn": "2026-12-21",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "arquivo",
    "sha256"
  ],
  "evidence": [
    "errors/EBIM-ERR-0004.md",
    "../scripts/Test-FileSharing.ps1"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0004"
  ],
  "relatedLessons": [],
  "relatedRegressions": [
    "EBIM-REG-0004"
  ],
  "id": "EBIM-LES-0004",
  "type": "lesson",
  "path": "lessons/EBIM-LES-0004.md",
  "status": "DRAFT",
  "title": "Verificar disponibilidade do arquivo antes de calcular o hash"
}
```

## Aprendizado

Um arquivo BIM aberto pode impedir a leitura necessária ao cálculo do hash. A existência do arquivo não garante que todos os leitores consigam abri-lo.

## Prevenção

Antes de calcular o hash, tentar abrir o arquivo para leitura. Informar conflitos de compartilhamento e preservar o arquivo. Solicitar uma cópia ou fechamento autorizado quando o hash for indispensável.

## Revisão

Em 21/12/2026, a regressão EBIM-REG-0004 reproduziu o bloqueio com arquivo sintético e confirmou o hash após a liberação. A origem do bloqueio do RVT histórico permanece desconhecida. A lição segue em DRAFT.

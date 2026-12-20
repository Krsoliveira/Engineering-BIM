# Lição | Verificar disponibilidade do arquivo antes de calcular o hash

## Metadados para o índice

```json
{
  "stage": "FND-007 / FND-009 / FND-010 / MEM-003",
  "category": "acesso a arquivos",
  "context": "Arquivos BIM em uso por outro processo",
  "createdOn": "2026-12-20",
  "updatedOn": "2026-12-20",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "arquivo",
    "sha256"
  ],
  "evidence": [
    "errors/EBIM-ERR-0004.md"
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

Antes de solicitar hash, conferir a disponibilidade de leitura. Se houver bloqueio, informar a limitação e preservar o arquivo. Solicitar uma cópia ou fechamento autorizado quando o hash for indispensável.

## Prevenção

O protocolo EBIM-REG-0004 cobre a comunicação do bloqueio com um arquivo sintético. Evitar encerrar processos ou alterar permissões para contornar o conflito.

## Revisão

Lição em rascunho ligada a EBIM-ERR-0004. A regressão permanece planejada.

# Erro | Leitura do hash do RVT bloqueada enquanto o arquivo estava em uso

## Metadados para o índice

```json
{
  "stage": "FND-007 / FND-009 / FND-010 / MEM-003",
  "category": "acesso a arquivos",
  "context": "RVT de trabalho aberto durante a consolidação documental",
  "createdOn": "2026-12-20",
  "updatedOn": "2026-12-20",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "arquivo",
    "sha256"
  ],
  "evidence": [
    "sessions/EBIM-SES-0018.md"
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

A leitura para SHA-256 do RVT de trabalho retornou uma mensagem de arquivo em uso por outro processo. O DWG e o template puderam ser lidos. O hash do RVT não foi obtido.

A tentativa ocorreu durante a consolidação documental com o RVT aberto. A mensagem confirma conflito de compartilhamento. A identidade do processo que manteve o bloqueio não foi comprovada.

A consolidação preservou o arquivo e registrou sua existência e tamanho. Nenhum processo foi encerrado para liberar o acesso. A limitação permanece em investigação.

## Encerramento

A causa específica, a reprodução controlada e a verificação da prevenção ainda precisam de evidência. Manter a lição e a regressão vinculadas.

## Revisão

Evidência na etapa registrada em EBIM-SES-0018. Reavaliar em arquivo sintético autorizado.

# Teste de regressão | Relatar bloqueio de leitura sem forçar o acesso ao arquivo

## Metadados para o índice

```json
{
  "stage": "FND-007 / FND-009 / FND-010 / MEM-003",
  "category": "acesso a arquivos",
  "context": "Protocolo Windows com arquivo sintético bloqueado",
  "createdOn": "2026-12-20",
  "updatedOn": "2026-12-21",
  "validity": "DRAFT",
  "tags": [
    "arquivo",
    "sha256",
    "regressao"
  ],
  "evidence": [
    "../scripts/Test-FileSharing.ps1"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0004"
  ],
  "relatedLessons": [
    "EBIM-LES-0004"
  ],
  "relatedRegressions": [],
  "id": "EBIM-REG-0004",
  "type": "regression",
  "path": "regressions/EBIM-REG-0004.md",
  "status": "PASSED",
  "title": "Relatar bloqueio de leitura sem forçar o acesso ao arquivo",
  "mode": "AUTOMATED",
  "testRef": "scripts/Test-FileSharing.ps1"
}
```

## Caso reproduzível

Execute [Test-FileSharing.ps1](../../scripts/Test-FileSharing.ps1) em PowerShell 7 no Windows, com um diretório temporário existente no disco D. O script cria um arquivo sintético exclusivo, tenta lê-lo durante o bloqueio e calcula o SHA-256 após liberar o handle.

O teste exige uma violação de compartilhamento e o hash esperado após a liberação. O arquivo sintético é removido ao terminar. O protocolo não altera modelos ou encerra processos.

## Evidência

Em 21/12/2026, a execução retornou PASSED, erro de compartilhamento 80070020 e SHA-256 725122652B5B514767149513F34E24126BEEDB052DE4E727A3980F7844D74ADA após a liberação.

## Limites

O teste confirma o comportamento de compartilhamento no Windows usado nesta execução. O processo que bloqueou o RVT histórico continua sem identificação.

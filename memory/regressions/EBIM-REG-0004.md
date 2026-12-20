# Teste de regressão | Relatar bloqueio de leitura sem forçar o acesso ao arquivo

## Metadados para o índice

```json
{
  "stage": "FND-007 / FND-009 / FND-010 / MEM-003",
  "category": "acesso a arquivos",
  "context": "Protocolo manual com arquivo sintético bloqueado",
  "createdOn": "2026-12-20",
  "updatedOn": "2026-12-20",
  "validity": "DRAFT",
  "tags": [
    "arquivo",
    "sha256",
    "regressao"
  ],
  "evidence": [],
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
  "status": "PLANNED",
  "title": "Relatar bloqueio de leitura sem forçar o acesso ao arquivo",
  "mode": "MANUAL",
  "testRef": "Protocolo EBIM-REG-0004"
}
```

## Caso reproduzível

Usar um arquivo sintético descartável em diretório autorizado. Manter um handle exclusivo de escrita aberto. Tentar calcular SHA-256 em uma segunda abertura e registrar a falha de compartilhamento.

Depois, fechar o handle do arquivo sintético e repetir a leitura. A segunda tentativa deve produzir o hash esperado. A rotina que relata evidências deve informar a primeira limitação sem encerrar processos ou alterar o arquivo original.

## Evidência e limites

A falha observada no RVT não foi reproduzida de forma controlada. O protocolo é manual porque o comportamento depende do compartilhamento do sistema de arquivos. A execução depende de autorização. Limpar apenas o arquivo sintético criado para o teste.

## Revisão

PLANNED. Registrar ambiente, resultado e vínculo com EBIM-ERR-0004 e EBIM-LES-0004 após execução autorizada.

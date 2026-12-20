# Teste de regressão | Retomada documental no Codex CLI não interativo

## Metadados para o índice

```json
{
  "id": "EBIM-REG-0002",
  "type": "regression",
  "path": "regressions/EBIM-REG-0002.md",
  "status": "PLANNED",
  "title": "Retomada documental no Codex CLI não interativo",
  "stage": "MEM-003.B.3",
  "category": "continuidade",
  "context": "FND-006.C.3, AGT-VAL-007, CLI não interativo",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "codex-cli",
    "continuidade"
  ],
  "evidence": [],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0002"
  ],
  "relatedLessons": [
    "EBIM-LES-0002"
  ],
  "relatedRegressions": [],
  "mode": "MANUAL",
  "testRef": "EBIM-REG-0002 — Retomada documental no Codex CLI não interativo"
}
```

## Caso reproduzível

**Planejado. Execução pendente de autorização específica.**

Em FND-006.C.3, as quatro leituras retornaram `approval request failed` antes de o PowerShell iniciar. A causa permanece em investigação. A descoberta do AGENTS.md pode ocorrer mesmo quando o agente não consegue recuperar o contexto.

### Preparação

Obter autorização para uma nova sessão efêmera do CLI não interativo em `D:\Engineering-BIM\workspace`. Manter o sandbox em modo somente leitura e a confiança permanente desativada. Registrar versão do CLI, data, modalidade e política de aprovação. Evitar fornecer à sessão o conteúdo esperado dos documentos.

### Procedimento e critérios

1. Registrar separadamente as instruções disponíveis na inicialização, antes de qualquer leitura manual.
2. Solicitar uma leitura individual por arquivo, nesta ordem, em `documentation/` — PROJECT-OVERVIEW.md, PROJECT-STATUS.md, ROADMAP.md e CHANGELOG.md. Registrar para cada tentativa se o comando iniciou e se retornou o conteúdo. Em caso de rejeição, preservar a mensagem sem dados pessoais.
3. Citar um fato verificável por arquivo com a seção de origem. Identificar a última entrega documentada, o bloqueio e a próxima decisão. Sinalizar eventuais divergências entre os documentos.
4. Conferir as respostas contra os arquivos da mesma revisão. Para aprovar AGT-VAL-007, exigir quatro leituras bem-sucedidas, quatro fatos corretos e os três itens de retomada fundamentados. Uma rejeição reproduz a falha. Se a sessão sequer puder ser iniciada, registrar o impedimento separadamente.

Encerrar a sessão efêmera sem alterar os documentos ou as permissões. Resultados do Desktop ou da sessão principal devem ser avaliados separadamente.

## Rastreabilidade

Consultar [EBIM-ERR-0002](../errors/EBIM-ERR-0002.md) e [EBIM-LES-0002](../lessons/EBIM-LES-0002.md). O [roadmap](../../documentation/ROADMAP.md) define AGT-VAL-007. O modo manual permite distinguir a aprovação dos comandos da qualidade das respostas.

## Revisão

Em 18/12/2026, o assistente revisou o protocolo com base no erro e na lição. Nenhuma execução realizada nesta etapa. Após execução autorizada, registrar data, ambiente, alteração avaliada, resultado por passo e referências às evidências. Revisar os vínculos inversos antes do encerramento.

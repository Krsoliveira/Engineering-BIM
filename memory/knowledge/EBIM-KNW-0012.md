# Conhecimento | Governança de agentes e retomada documental no Codex

## Metadados para o índice

```json
{
  "id": "EBIM-KNW-0012",
  "type": "knowledge",
  "path": "knowledge/EBIM-KNW-0012.md",
  "status": "DRAFT",
  "title": "Governança de agentes e retomada documental no Codex",
  "stage": "MEM-003.C.3.D",
  "category": "governança",
  "context": "Codex CLI e continuidade do Engineering-BIM no Windows",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "codex",
    "agentes",
    "continuidade"
  ],
  "evidence": [
    "https://developers.openai.com/codex/guides/agents-md/",
    "https://developers.openai.com/codex/agent-approvals-security/",
    "../AGENTS.md",
    "../documentation/PROJECT-OVERVIEW.md",
    "../documentation/PROJECT-STATUS.md",
    "../documentation/ROADMAP.md",
    "../documentation/CHANGELOG.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-SUC-0008"
  ],
  "relatedErrors": [
    "EBIM-ERR-0002"
  ],
  "relatedLessons": [
    "EBIM-LES-0002"
  ],
  "relatedRegressions": [
    "EBIM-REG-0002"
  ]
}
```

## Conceito e aplicação

**Como distinguir uma sessão que recebeu instruções de uma sessão que recuperou o estado do projeto?** A primeira pode explicar como trabalhar. Para demonstrar continuidade, a segunda precisa localizar evidências da última entrega, do bloqueio e da próxima decisão.

O Codex reúne instruções no início da execução. No escopo do projeto, percorre a raiz identificada até a pasta de trabalho. Sem uma raiz identificada, verifica apenas a pasta atual nesse escopo. Orientações mais próximas da pasta atual podem substituir as anteriores. Registre o diretório inicial e a modalidade de execução ao comparar resultados.

O sandbox delimita as ações tecnicamente disponíveis. A política de aprovação determina quando o Codex pede permissão. No Engineering-BIM, a autorização do usuário delimita a etapa. Uma tarefa prevista no roadmap não autoriza sua execução. Solicitar aprovação antes de outra alteração ou nova sessão, conforme combinado para o projeto.

**Roteiro de retomada para uma sessão autorizada**

1. Se a descoberta automática estiver em avaliação, identificar as instruções recebidas antes de consultar manualmente AGENTS.md.
2. Obter um fato verificável de cada documento. PROJECT-OVERVIEW descreve o objetivo, PROJECT-STATUS registra o ponto de parada, ROADMAP organiza as decisões e CHANGELOG reúne as entregas.
3. Comparar os documentos com os arquivos disponíveis e a aprovação mais recente. Por exemplo, o roteiro ainda apresenta o IA Memory como planejado, embora já existam registros locais. Sinalizar a defasagem sem editar os documentos automaticamente.
4. Informar o que foi confirmado, o que permanece pendente e a próxima decisão. Se uma leitura for rejeitada, registrar a modalidade e a etapa da falha sem expor dados pessoais nem ampliar permissões por conta própria.

## Verificação e aprendizado

Uma sessão reconhece o AGENTS.md, mas as quatro leituras são rejeitadas antes de iniciar o PowerShell. É possível aprovar AGT-VAL-007? A continuidade independente permanece pendente. Em FND-006.C.2 a descoberta foi confirmada no CLI na raiz do workspace. Em FND-006.C.3 ocorreu a rejeição no CLI não interativo. A causa permanece desconhecida.

A revisão confirmou a distinção nos documentos locais. Uma leitura bem-sucedida no Desktop, por si só, deixa o comportamento do CLI não interativo por verificar. Uma nova tentativa depende de autorização específica.

## Revisão

Em 18/12/2026, o assistente comparou a documentação oficial online com os arquivos locais. Revisão documental, sem execução do exercício. Reavaliar ao mudar a versão do Codex, o diretório inicial, as instruções ou a política de aprovação. A versão do CLI histórico não foi determinada nesta revisão.

- [OpenAI — Custom instructions with AGENTS.md, How Codex discovers guidance](https://developers.openai.com/codex/guides/agents-md/)
- [OpenAI — Agent approvals & security, Sandbox and approvals](https://developers.openai.com/codex/agent-approvals-security/)
- [AGENTS.md](../../AGENTS.md)
- [PROJECT-OVERVIEW.md](../../documentation/PROJECT-OVERVIEW.md)
- [PROJECT-STATUS.md](../../documentation/PROJECT-STATUS.md)
- [ROADMAP.md](../../documentation/ROADMAP.md)
- [CHANGELOG.md](../../documentation/CHANGELOG.md)
- [EBIM-SUC-0008](../successes/EBIM-SUC-0008.md)
- [EBIM-ERR-0002](../errors/EBIM-ERR-0002.md)
- [EBIM-LES-0002](../lessons/EBIM-LES-0002.md)
- [EBIM-REG-0002](../regressions/EBIM-REG-0002.md)

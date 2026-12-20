# Etapa ou sessão | Arquitetura inicial e criação do núcleo

## Metadados para o índice

```json
{
  "id": "EBIM-SES-0004",
  "type": "session",
  "path": "sessions/EBIM-SES-0004.md",
  "status": "COMPLETED",
  "title": "Arquitetura inicial e criação do núcleo",
  "stage": "FND-005.A e FND-005.B.1",
  "category": "arquitetura e desenvolvimento",
  "context": "Núcleo portátil de Domain e Application",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "arquitetura",
    "csharp"
  ],
  "evidence": [
    "../documentation/CHANGELOG.md",
    "../documentation/ROADMAP.md",
    "../governance/decisions/ADR-001-015.md",
    "../EngineeringBim.slnx",
    "../src/EngineeringBim.Domain/EngineeringBim.Domain.csproj",
    "../src/EngineeringBim.Application/EngineeringBim.Application.csproj",
    "successes/EBIM-SUC-0003.md",
    "knowledge/EBIM-KNW-0001.md",
    "knowledge/EBIM-KNW-0002.md"
  ],
  "relatedDecisions": [
    "ADR-001",
    "ADR-002",
    "ADR-006"
  ],
  "relatedRecords": [
    "EBIM-SUC-0003",
    "EBIM-KNW-0001",
    "EBIM-KNW-0002"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Trabalho realizado

O usuário autorizou a análise de FND-005.A em modo somente leitura e depois a criação da estrutura em FND-005.B.1 no ambiente dedicado do disco D. O objetivo era permitir que as regras de engenharia pudessem evoluir sem abrir o Revit.

O histórico registra que a solução começou com Domain e Application. Domain reúne as regras e Application coordena os casos de uso. A referência atual de Application para Domain confirma a direção escolhida. A divisão evitou introduzir tipos Autodesk no núcleo. EBIM-SUC-0003 documenta o resultado.

A solução atual inclui projetos de etapas posteriores. Sua composição de sete projetos não corresponde ao inventário inicial. As fontes consultadas não individualizam uma contagem de testes em B.1.

## Retomada

Com o núcleo separado, a próxima decisão era autorizar o planejamento dos testes em FND-005.B.2.A. O risco a acompanhar era uma referência futura do núcleo a componentes específicos do Revit.

## Revisão

Em 18/12/2026, o assistente reconstituiu o marco no MEM-003.D.3.B. As datas indicam a elaboração do relato. COMPLETED descreve a entrega histórica e DRAFT indica que a reconstrução aguarda revisão. O usuário definiu o escopo na conversa. Os resultados foram recuperados dos documentos locais, sem repetir as operações.

As fontes não individualizam os horários, as sessões ou as lições consultadas na época. Nenhum erro específico deste marco foi identificado entre os registros de erro disponíveis. As referências a ADR-001, ADR-002, ADR-006 e ao IA Memory são retrospectivas. Revisar se surgirem evidências originais adicionais. O histórico não concede novas autorizações.

- [CHANGELOG.md](../../documentation/CHANGELOG.md)
- [ROADMAP.md](../../documentation/ROADMAP.md)
- [ADR-001-015.md](../../governance/decisions/ADR-001-015.md)
- [EngineeringBim.slnx](../../EngineeringBim.slnx)
- [EngineeringBim.Domain.csproj](../../src/EngineeringBim.Domain/EngineeringBim.Domain.csproj)
- [EngineeringBim.Application.csproj](../../src/EngineeringBim.Application/EngineeringBim.Application.csproj)
- [EBIM-SUC-0003.md](../successes/EBIM-SUC-0003.md)
- [EBIM-KNW-0001.md](../knowledge/EBIM-KNW-0001.md)
- [EBIM-KNW-0002.md](../knowledge/EBIM-KNW-0002.md)

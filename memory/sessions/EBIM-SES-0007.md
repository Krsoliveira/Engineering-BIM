# Etapa ou sessão | Distribuição, conferência de integridade e registro do complemento

## Metadados para o índice

```json
{
  "id": "EBIM-SES-0007",
  "type": "session",
  "path": "sessions/EBIM-SES-0007.md",
  "status": "COMPLETED",
  "title": "Distribuição, conferência de integridade e registro do complemento",
  "stage": "FND-005.B.3.C.1 a FND-005.B.3.C.3",
  "category": "arquitetura e desenvolvimento",
  "context": "Entrega Release para Revit 2026 e manifesto por usuário",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "distribuicao",
    "manifesto"
  ],
  "evidence": [
    "../documentation/CHANGELOG.md",
    "../documentation/ROADMAP.md",
    "../governance/decisions/ADR-016-025.md",
    "../documentation/PROJECT-STATUS.md",
    "../src/EngineeringBim.Revit.Host/App.cs",
    "successes/EBIM-SUC-0004.md",
    "successes/EBIM-SUC-0005.md",
    "successes/EBIM-SUC-0006.md",
    "knowledge/EBIM-KNW-0010.md",
    "observations/EBIM-OBS-0002.md",
    "observations/EBIM-OBS-0006.md"
  ],
  "relatedDecisions": [
    "ADR-018",
    "ADR-019",
    "ADR-024"
  ],
  "relatedRecords": [
    "EBIM-SUC-0004",
    "EBIM-SUC-0005",
    "EBIM-SUC-0006",
    "EBIM-KNW-0010",
    "EBIM-OBS-0002",
    "EBIM-OBS-0006"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Trabalho realizado

O histórico agrupa o inventário e a recompilação em C.1 e C.2. A conversa confirma a aprovação de C.2 e a autorização específica para registrar o manifesto em C.3, sem abrir o Revit nem alterar os demais plugins. O trecho disponível não detalha separadamente todos os limites originais de C.1.

A compilação Release de C.2 teve zero erros e zero avisos. Os 26 testes passaram, sem testes ignorados. A cópia de quatro DLLs, quatro PDBs e um arquivo de dependências foi conferida por SHA-256. O pacote excluiu as DLLs Autodesk. EBIM-SUC-0005 registra essa distribuição.

Em C.3, o manifesto EngineeringBim.addin foi registrado no perfil real do usuário, apontando para os binários no D. A comparação histórica confirmou a preservação dos sete manifestos anteriores. EBIM-OBS-0002 e EBIM-OBS-0006 documentam cuidados com o perfil e a pasta de registro. Não houve reinspeção do manifesto nesta reconstrução.

## Retomada

Ao final de C.3, faltava autorizar a abertura do Revit em C.4.A para verificar o carregamento, sem abrir projetos nem conceder confiança permanente. A conferência dos arquivos não comprovava a inicialização do Host.

## Revisão

Em 18/12/2026, o assistente reconstituiu o marco no MEM-003.D.3.B. As datas indicam a elaboração do relato. COMPLETED descreve a entrega histórica e DRAFT indica que a reconstrução aguarda revisão. O usuário definiu o escopo na conversa. Os resultados foram recuperados dos documentos locais, sem repetir as operações.

As fontes não individualizam os horários, as sessões ou as lições consultadas na época. Nenhum erro específico deste marco foi identificado entre os registros de erro disponíveis. As referências a ADR-018, ADR-019, ADR-024 e ao IA Memory são retrospectivas. Revisar se surgirem evidências originais adicionais. O histórico não concede novas autorizações.

- [CHANGELOG.md](../../documentation/CHANGELOG.md)
- [ROADMAP.md](../../documentation/ROADMAP.md)
- [ADR-016-025.md](../../governance/decisions/ADR-016-025.md)
- [PROJECT-STATUS.md](../../documentation/PROJECT-STATUS.md)
- [App.cs](../../src/EngineeringBim.Revit.Host/App.cs)
- [EBIM-SUC-0004.md](../successes/EBIM-SUC-0004.md)
- [EBIM-SUC-0005.md](../successes/EBIM-SUC-0005.md)
- [EBIM-SUC-0006.md](../successes/EBIM-SUC-0006.md)
- [EBIM-KNW-0010.md](../knowledge/EBIM-KNW-0010.md)
- [EBIM-OBS-0002.md](../observations/EBIM-OBS-0002.md)
- [EBIM-OBS-0006.md](../observations/EBIM-OBS-0006.md)

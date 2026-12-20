# Etapa ou sessão | Estruturação dos testes automatizados

## Metadados para o índice

```json
{
  "id": "EBIM-SES-0005",
  "type": "session",
  "path": "sessions/EBIM-SES-0005.md",
  "status": "COMPLETED",
  "title": "Estruturação dos testes automatizados",
  "stage": "FND-005.B.2.A e FND-005.B.2.B",
  "category": "arquitetura e desenvolvimento",
  "context": "Testes de Domain, Application e arquitetura",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "testes",
    "xunit"
  ],
  "evidence": [
    "../documentation/CHANGELOG.md",
    "../documentation/ROADMAP.md",
    "../governance/decisions/ADR-001-015.md",
    "../governance/decisions/ADR-016-025.md",
    "../EngineeringBim.slnx",
    "../global.json",
    "../Directory.Packages.props",
    "successes/EBIM-SUC-0004.md",
    "knowledge/EBIM-KNW-0009.md",
    "observations/EBIM-OBS-0005.md"
  ],
  "relatedDecisions": [
    "ADR-008",
    "ADR-025"
  ],
  "relatedRecords": [
    "EBIM-SUC-0004",
    "EBIM-KNW-0009",
    "EBIM-OBS-0005"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Trabalho realizado

O usuário autorizou primeiro o planejamento com consulta à documentação e depois a implementação dos testes com as dependências isoladas no disco D. O objetivo era verificar o comportamento do núcleo e detectar dependências indevidas.

O changelog registra três projetos de testes, gerenciamento central de pacotes, arquivos de bloqueio de dependências, xUnit v3, Microsoft Testing Platform e ArchUnitNET. A primeira execução teve 11 aprovações. EBIM-SUC-0004 acompanha a evolução posterior da suíte.

A ADR-025 distingue a compilação individual dos testes da compilação completa com DLLs Autodesk. Conforme EBIM-OBS-0005, a execução em uma segunda máquina sem Revit ainda carece de evidência.

## Retomada

Ao fim de B.2.B, a próxima decisão era autorizar o estudo da integração em FND-005.B.3.A. Manter os testes do núcleo independentes do Host e verificar a descoberta de testes ao ampliar a solução.

## Revisão

Em 18/12/2026, o assistente reconstituiu o marco no MEM-003.D.3.B. As datas indicam a elaboração do relato. COMPLETED descreve a entrega histórica e DRAFT indica que a reconstrução aguarda revisão. O usuário definiu o escopo na conversa. Os resultados foram recuperados dos documentos locais, sem repetir as operações.

As fontes não individualizam os horários, as sessões ou as lições consultadas na época. Nenhum erro específico deste marco foi identificado entre os registros de erro disponíveis. As referências a ADR-008, ADR-025 e ao IA Memory são retrospectivas. Revisar se surgirem evidências originais adicionais. O histórico não concede novas autorizações.

- [CHANGELOG.md](../../documentation/CHANGELOG.md)
- [ROADMAP.md](../../documentation/ROADMAP.md)
- [ADR-001-015.md](../../governance/decisions/ADR-001-015.md)
- [ADR-016-025.md](../../governance/decisions/ADR-016-025.md)
- [EngineeringBim.slnx](../../EngineeringBim.slnx)
- [global.json](../../global.json)
- [Directory.Packages.props](../../Directory.Packages.props)
- [EBIM-SUC-0004.md](../successes/EBIM-SUC-0004.md)
- [EBIM-KNW-0009.md](../knowledge/EBIM-KNW-0009.md)
- [EBIM-OBS-0005.md](../observations/EBIM-OBS-0005.md)

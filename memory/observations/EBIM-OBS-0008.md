# Observação | Decisões marcadas como planejadas com evidências posteriores de implementação

## Metadados para o índice

```json
{
  "id": "EBIM-OBS-0008",
  "type": "observation",
  "path": "observations/EBIM-OBS-0008.md",
  "status": "DRAFT",
  "title": "Decisões marcadas como planejadas com evidências posteriores de implementação",
  "stage": "MEM-003.D.2.B",
  "category": "arquitetura",
  "context": "ADR-018, ADR-020 e ADR-021 no Model Inspector",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "arquitetura",
    "decisoes"
  ],
  "evidence": [
    "../governance/decisions/ADR-016-025.md",
    "../documentation/PROJECT-STATUS.md",
    "../src/EngineeringBim.Revit/Readers/RevitModelInfoReader.cs",
    "../src/EngineeringBim.Revit.Host/Commands/InspectModelCommand.cs",
    "../src/EngineeringBim.Revit.Host/Bootstrap/CompositionRoot.cs",
    "knowledge/EBIM-KNW-0004.md",
    "knowledge/EBIM-KNW-0008.md",
    "successes/EBIM-SUC-0006.md"
  ],
  "relatedDecisions": [
    "ADR-018",
    "ADR-020",
    "ADR-021"
  ],
  "relatedRecords": [
    "EBIM-KNW-0004",
    "EBIM-KNW-0008",
    "EBIM-SUC-0006"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Fato observado

Três decisões consultadas mantêm a indicação “Planejado”. Para a ADR-018, o histórico documenta o registro por usuário em FND-005.B.3.C.3. Para a ADR-020, RevitModelInfoReader.Read consulta o documento ativo e verifica sua validade. Para a ADR-021, InspectModelCommand chama CompositionRoot.CreateInspector, que instancia o leitor e o handler. Espera-se conseguir distinguir a decisão original, sua aplicação e o alcance da validação.

## Investigação

O texto pode retratar a aprovação inicial ou uma implementação ainda parcial. A presença do código do inspetor não comprova que todos os comandos futuros seguirão a mesma prática. Uma leitura descontextualizada pode levar à repetição da implementação.

Em revisão autorizada, confrontar cada decisão com seus critérios, o código e os resultados disponíveis. Identificar separadamente o que foi implementado, o que foi executado e o que falta validar. Preservar a data e a justificativa originais. Só considerar cada situação esclarecida quando houver evidência para seu escopo específico ou uma pendência explícita.

## Revisão

Em 18/12/2026, o assistente comparou as referências locais durante MEM-003.D.2.B. A revisão foi documental. Reavaliar quando as decisões ou o escopo do inspetor forem revistos.

- [ADR-016-025.md](../../governance/decisions/ADR-016-025.md)
- [PROJECT-STATUS.md](../../documentation/PROJECT-STATUS.md)
- [RevitModelInfoReader.cs](../../src/EngineeringBim.Revit/Readers/RevitModelInfoReader.cs)
- [InspectModelCommand.cs](../../src/EngineeringBim.Revit.Host/Commands/InspectModelCommand.cs)
- [CompositionRoot.cs](../../src/EngineeringBim.Revit.Host/Bootstrap/CompositionRoot.cs)
- [EBIM-KNW-0004.md](../knowledge/EBIM-KNW-0004.md)
- [EBIM-KNW-0008.md](../knowledge/EBIM-KNW-0008.md)
- [EBIM-SUC-0006.md](../successes/EBIM-SUC-0006.md)

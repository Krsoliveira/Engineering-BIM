# Observação | Alcance da validação funcional do Model Inspector

## Metadados para o índice

```json
{
  "id": "EBIM-OBS-0004",
  "type": "observation",
  "path": "observations/EBIM-OBS-0004.md",
  "status": "DRAFT",
  "title": "Alcance da validação funcional do Model Inspector",
  "stage": "MEM-003.D.2.A",
  "category": "validação funcional",
  "context": "Revit 2026.5.1, projeto temporário métrico",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "model-inspector"
  ],
  "evidence": [
    "../documentation/PROJECT-STATUS.md",
    "../src/EngineeringBim.Revit/Readers/RevitModelInfoReader.cs",
    "knowledge/EBIM-KNW-0008.md",
    "successes/EBIM-SUC-0007.md"
  ],
  "relatedDecisions": [
    "ADR-012",
    "ADR-015",
    "ADR-020"
  ],
  "relatedRecords": [
    "EBIM-KNW-0008",
    "EBIM-SUC-0007"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Fato observado

Em FND-005.B.3.C.4.B, o Model Inspector exibiu dados do Projeto1 vazio, métrico e sem compartilhamento. O documento foi fechado sem salvar. A evidência funcional cobre esse cenário. O leitor consulta o documento ativo e retorna null se estiver ausente ou inválido. Espera-se que cada execução reflita o documento atual.

## Investigação

Uma família, um projeto compartilhado ou a troca de documento podem revelar diferenças ainda não avaliadas. Sem documento ativo, o próprio Revit pode impedir a execução do comando. Distinguir essa situação do cancelamento pelo Host. Em futura validação autorizada, usar apenas cenários descartáveis aprovados e comparar título, tipo e compartilhamento com valores conhecidos. Verificar se uma troca de documento elimina dados anteriores. Registrar separadamente casos indisponíveis, sem inferir falha ou aprovação. Não usar projetos existentes sem autorização.

## Revisão

Em 18/12/2026, o assistente conferiu os documentos locais relacionados a ADR-012, ADR-015, ADR-020. A revisão foi documental. A investigação proposta depende de autorização. Reavaliar quando mudar o leitor ou a cobertura dos cenários funcionais.

- [PROJECT-STATUS.md](../../documentation/PROJECT-STATUS.md)
- [RevitModelInfoReader.cs](../../src/EngineeringBim.Revit/Readers/RevitModelInfoReader.cs)
- [EBIM-KNW-0008.md](../knowledge/EBIM-KNW-0008.md)
- [EBIM-SUC-0007.md](../successes/EBIM-SUC-0007.md)

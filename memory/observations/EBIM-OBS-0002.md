# Observação | Redirecionamento de APPDATA e LOCALAPPDATA no ambiente dedicado

## Metadados para o índice

```json
{
  "id": "EBIM-OBS-0002",
  "type": "observation",
  "path": "observations/EBIM-OBS-0002.md",
  "status": "DRAFT",
  "title": "Redirecionamento de APPDATA e LOCALAPPDATA no ambiente dedicado",
  "stage": "MEM-003.D.2.A",
  "category": "ambiente",
  "context": "PowerShell dedicado no disco D e perfil Windows do Revit",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "powershell",
    "perfil"
  ],
  "evidence": [
    "../scripts/Activate-EngineeringBIM.ps1",
    "../AGENTS.md",
    "knowledge/EBIM-KNW-0011.md",
    "successes/EBIM-SUC-0001.md"
  ],
  "relatedDecisions": [
    "ADR-010",
    "ADR-018"
  ],
  "relatedRecords": [
    "EBIM-KNW-0011",
    "EBIM-SUC-0001"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Fato observado

O script de ativação atribui APPDATA e LOCALAPPDATA às pastas roaming e local do cache dotnet do projeto. O redirecionamento é previsto a cada ativação e pode alcançar processos filhos. O projeto prevê iniciar o Revit pelo perfil real do Windows. Não há ocorrência documentada de perda de manifesto causada por essas variáveis.

## Investigação

Um processo iniciado pelo terminal dedicado pode procurar configurações em outro diretório. Um manifesto ausente ou registrado em versão diferente também pode explicar um complemento indisponível. Em verificação autorizada, comparar os destinos das duas variáveis nos contextos já disponíveis, sem divulgar caminhos pessoais. Uma diferença confirma o redirecionamento. Para atribuir uma falha ao perfil seria preciso comprovar qual diretório o processo consultou. Manter o Revit fora do terminal dedicado.

## Revisão

Em 18/12/2026, o assistente conferiu os documentos locais relacionados a ADR-010, ADR-018. A revisão foi documental. A investigação proposta depende de autorização. Reavaliar quando mudar o script de ativação ou o perfil de execução.

- [Activate-EngineeringBIM.ps1](../../scripts/Activate-EngineeringBIM.ps1)
- [AGENTS.md](../../AGENTS.md)
- [EBIM-KNW-0011.md](../knowledge/EBIM-KNW-0011.md)
- [EBIM-SUC-0001.md](../successes/EBIM-SUC-0001.md)

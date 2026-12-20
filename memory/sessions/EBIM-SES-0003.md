# Etapa ou sessão | Configuração do ambiente e correção da incompatibilidade com o Revit

## Metadados para o índice

```json
{
  "id": "EBIM-SES-0003",
  "type": "session",
  "path": "sessions/EBIM-SES-0003.md",
  "status": "COMPLETED",
  "title": "Configuração do ambiente e correção da incompatibilidade com o Revit",
  "stage": "FND-004.C e FND-004.C.1",
  "category": "fundação",
  "context": "RevitApiProbe, Revit 2026.5.1, build 26.5.10.38",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "dotnet",
    "CS1705"
  ],
  "evidence": [
    "../documentation/Matriz-Compatibilidade.md",
    "../documentation/CHANGELOG.md",
    "../documentation/PROJECT-STATUS.md",
    "../governance/decisions/ADR-001-015.md",
    "../scripts/Activate-EngineeringBIM.ps1",
    "successes/EBIM-SUC-0002.md",
    "observations/EBIM-OBS-0001.md",
    "knowledge/EBIM-KNW-0005.md",
    "errors/EBIM-ERR-0001.md",
    "lessons/EBIM-LES-0001.md",
    "regressions/EBIM-REG-0001.md"
  ],
  "relatedDecisions": [
    "ADR-004",
    "ADR-010",
    "ADR-011"
  ],
  "relatedRecords": [
    "EBIM-SUC-0002",
    "EBIM-OBS-0001",
    "EBIM-KNW-0005"
  ],
  "relatedErrors": [
    "EBIM-ERR-0001"
  ],
  "relatedLessons": [
    "EBIM-LES-0001"
  ],
  "relatedRegressions": [
    "EBIM-REG-0001"
  ]
}
```

## Trabalho realizado

**Escopo e autorização.** O usuário autorizou as configurações e dependências no disco D em FND-004.C. A correção recebeu aprovação própria em FND-004.C.1. O objetivo era compilar o experimento RevitApiProbe contra as DLLs locais.

**Falha e decisão.** A tentativa com net8.0-windows gerou CS1705. RevitAPI.dll e RevitAPIUI.dll na versão 26.5.10.0 referenciavam System.Runtime 10.0.0.0. A revisão adotou net10.0-windows, C# 14 e x64. A matriz registra WPF e Windows Forms habilitados para resolver os conflitos de referências encontrados com WPF sozinho.

**Resultado documentado.** A matriz revisada registra compilação Release com zero erros e zero avisos usando o SDK 10.0.405. O experimento, o script de ativação e a matriz são os artefatos identificáveis. Não há inventário completo das alterações originais. EBIM-SUC-0002 e EBIM-OBS-0001 delimitam o resultado à build estudada.

EBIM-ERR-0001 permanece FIXED. A lição EBIM-LES-0001 e o protocolo EBIM-REG-0001 foram formalizados posteriormente. A regressão específica continua planejada.

## Retomada

Ao final de FND-004.C.1, a compilação experimental estava concluída. O próximo passo era a análise de arquitetura em FND-005.A, mediante aprovação. A matriz deixou o carregamento pendente naquele marco. PROJECT-STATUS documenta o carregamento posterior em FND-005.B.3.C.4.A. Revalidar as referências ao mudar a build.

## Revisão

Em 18/12/2026, o assistente reconstituiu este marco no MEM-003.D.3.A. COMPLETED descreve a entrega histórica. A validade do relato permanece DRAFT. As datas dos metadados são do registro. A conversa sustenta a sequência de aprovações e os documentos locais sustentam os resultados indicados.

O usuário definiu os limites e o assistente consolidou as evidências. Não foi possível determinar os horários, a divisão em sessões individuais ou quais lições foram consultadas antes do trabalho original. Os vínculos com ADR-004, ADR-010, ADR-011 e o IA Memory são retrospectivos. Revisar se surgirem evidências originais adicionais. A sequência histórica não concede autorização para novas ações.

- [Matriz-Compatibilidade.md](../../documentation/Matriz-Compatibilidade.md)
- [CHANGELOG.md](../../documentation/CHANGELOG.md)
- [PROJECT-STATUS.md](../../documentation/PROJECT-STATUS.md)
- [ADR-001-015.md](../../governance/decisions/ADR-001-015.md)
- [Activate-EngineeringBIM.ps1](../../scripts/Activate-EngineeringBIM.ps1)
- [EBIM-SUC-0002.md](../successes/EBIM-SUC-0002.md)
- [EBIM-OBS-0001.md](../observations/EBIM-OBS-0001.md)
- [EBIM-KNW-0005.md](../knowledge/EBIM-KNW-0005.md)
- [EBIM-ERR-0001.md](../errors/EBIM-ERR-0001.md)
- [EBIM-LES-0001.md](../lessons/EBIM-LES-0001.md)
- [EBIM-REG-0001.md](../regressions/EBIM-REG-0001.md)

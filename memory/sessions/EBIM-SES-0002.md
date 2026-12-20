# Etapa ou sessão | Estrutura de diretórios e instalação local do SDK

## Metadados para o índice

```json
{
  "id": "EBIM-SES-0002",
  "type": "session",
  "path": "sessions/EBIM-SES-0002.md",
  "status": "COMPLETED",
  "title": "Estrutura de diretórios e instalação local do SDK",
  "stage": "FND-004.A e FND-004.B",
  "category": "fundação",
  "context": "Ambiente dedicado em D:\\Engineering-BIM, SDK .NET local",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "dotnet",
    "ambiente"
  ],
  "evidence": [
    "../documentation/ROADMAP.md",
    "../documentation/CHANGELOG.md",
    "../documentation/PROJECT-STATUS.md",
    "../governance/decisions/ADR-001-015.md",
    "../global.json",
    "../scripts/Activate-EngineeringBIM.ps1",
    "successes/EBIM-SUC-0001.md",
    "knowledge/EBIM-KNW-0011.md",
    "observations/EBIM-OBS-0002.md"
  ],
  "relatedDecisions": [
    "ADR-010"
  ],
  "relatedRecords": [
    "EBIM-SUC-0001",
    "EBIM-KNW-0011",
    "EBIM-OBS-0002"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Trabalho realizado

**Escopo e autorização.** O usuário autorizou primeiro a criação da estrutura de diretórios no disco D em FND-004.A. Após aprovar essa entrega, autorizou a instalação isolada do SDK em FND-004.B. A intenção era limitar o impacto sobre os demais ambientes de desenvolvimento.

**Resultado documentado.** O roadmap registra a base concluída e o SDK isolado no D. A ADR-010 e os arquivos atuais corroboram a configuração resultante. O script aponta para `D:\Engineering-BIM\.tools\dotnet` e o global.json fixa a versão 10.0.405. Esses arquivos são evidências posteriores. A relação completa de pastas criadas em A, a versão do instalador usado em B e a saída original da instalação não constam das fontes consultadas.

O acerto EBIM-SUC-0001 engloba também a configuração posterior dos caches. EBIM-OBS-0002 registra o efeito do redirecionamento de perfil nos processos filhos. Não foi identificado erro específico atribuído a A ou B.

## Retomada

Ao concluir B, faltava aprovar a configuração e as dependências locais em FND-004.C. Em uma retomada operacional autorizada, conferir o executável resolvido, a versão efetiva e o cache NuGet antes de compilar. A inspeção atual dos arquivos não executou o SDK.

## Revisão

Em 18/12/2026, o assistente reconstituiu este marco no MEM-003.D.3.A. COMPLETED descreve a entrega histórica. A validade do relato permanece DRAFT. As datas dos metadados são do registro. A conversa sustenta a sequência de aprovações e os documentos locais sustentam os resultados indicados.

O usuário definiu os limites e o assistente consolidou as evidências. Não foi possível determinar os horários, a divisão em sessões individuais ou quais lições foram consultadas antes do trabalho original. Os vínculos com ADR-010 e o IA Memory são retrospectivos. Revisar se surgirem evidências originais adicionais. A sequência histórica não concede autorização para novas ações.

- [ROADMAP.md](../../documentation/ROADMAP.md)
- [CHANGELOG.md](../../documentation/CHANGELOG.md)
- [PROJECT-STATUS.md](../../documentation/PROJECT-STATUS.md)
- [ADR-001-015.md](../../governance/decisions/ADR-001-015.md)
- [global.json](../../global.json)
- [Activate-EngineeringBIM.ps1](../../scripts/Activate-EngineeringBIM.ps1)
- [EBIM-SUC-0001.md](../successes/EBIM-SUC-0001.md)
- [EBIM-KNW-0011.md](../knowledge/EBIM-KNW-0011.md)
- [EBIM-OBS-0002.md](../observations/EBIM-OBS-0002.md)

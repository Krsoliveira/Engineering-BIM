# Observação | Diferença entre a pasta ilustrada no guia e o registro local do manifesto

## Metadados para o índice

```json
{
  "id": "EBIM-OBS-0006",
  "type": "observation",
  "path": "observations/EBIM-OBS-0006.md",
  "status": "DRAFT",
  "title": "Diferença entre a pasta ilustrada no guia e o registro local do manifesto",
  "stage": "MEM-003.D.2.B",
  "category": "distribuição",
  "context": "Revit 2026.5.1, manifesto por usuário no perfil real",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "manifesto"
  ],
  "evidence": [
    "../documentation/PROJECT-STATUS.md",
    "../documentation/CHANGELOG.md",
    "../governance/decisions/ADR-016-025.md",
    "observations/EBIM-OBS-0002.md",
    "knowledge/EBIM-KNW-0010.md",
    "successes/EBIM-SUC-0006.md"
  ],
  "relatedDecisions": [
    "ADR-018",
    "ADR-024"
  ],
  "relatedRecords": [
    "EBIM-KNW-0010",
    "EBIM-SUC-0006",
    "EBIM-OBS-0002"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Fato observado

O levantamento EBIM-KNW-0010 registra “Revit 2026” como pasta final no exemplo do guia Autodesk. Em FND-005.B.3.C.3, o projeto registrou `%APPDATA%\Autodesk\Revit\Addins\2026\EngineeringBim.addin`. O histórico de C.4.A confirma o carregamento do Host nessa instalação. Espera-se que uma única entrada aponte para o Host correto no perfil pretendido. A diferença de grafia, por si só, não comprova falha.

## Investigação

O exemplo pode seguir uma convenção de apresentação. O perfil consultado também pode mudar a raiz da busca quando APPDATA é redirecionado, questão distinta da grafia da pasta final.

Antes de outro registro, solicitar autorização para conferir o perfil real, a versão instalada, o manifesto e as evidências de carregamento disponíveis. Comparar caminho, Assembly, FullClassName e AddInId com a entrada esperada. Considerar a origem confirmada somente se a evidência identificar o manifesto efetivamente usado. Se persistir dúvida, mantê-la registrada sem criar cópias em pastas alternativas.

## Revisão

Em 18/12/2026, o assistente comparou as referências locais durante MEM-003.D.2.B. A revisão foi documental. Reavaliar quando mudar a instalação ou o perfil de registro.

- [PROJECT-STATUS.md](../../documentation/PROJECT-STATUS.md)
- [CHANGELOG.md](../../documentation/CHANGELOG.md)
- [ADR-016-025.md](../../governance/decisions/ADR-016-025.md)
- [EBIM-OBS-0002.md](../observations/EBIM-OBS-0002.md)
- [EBIM-KNW-0010.md](../knowledge/EBIM-KNW-0010.md)
- [EBIM-SUC-0006.md](../successes/EBIM-SUC-0006.md)

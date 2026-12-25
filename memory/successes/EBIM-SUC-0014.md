# Acerto | V01 e V02 conferidas visualmente com o DWG carregado

## Metadados para o índice

```json
{
  "id": "EBIM-SUC-0014",
  "type": "success",
  "path": "successes/EBIM-SUC-0014.md",
  "status": "DRAFT",
  "title": "V01 e V02 conferidas visualmente com o DWG carregado",
  "stage": "VIS-003",
  "category": "visualização BIM",
  "context": "Inspeção visual no Revit 2026.5 com DWG na cópia descartável",
  "createdOn": "2026-12-17",
  "updatedOn": "2026-12-24",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "vis-003",
    "visualizacao"
  ],
  "evidence": [
    "../../sandbox/VIS-003-validacao-visual-20261217-02/inspecao-visual.md",
    "../../sandbox/VIS-003-validacao-visual-20261217-02/resultado-visual.json",
    "sessions/EBIM-SES-0022.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-SES-0022",
    "EBIM-OBS-0013"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Resultado reproduzível

Na cópia descartável com o DWG no caminho relativo esperado, a API informou Loaded. A janela do Revit mostrou a V01 com cobertura verde e a V02 superior com mobiliário e sem cobertura. As duas vistas estavam em Sombreado com arestas.

## Reutilização

Preparar os arquivos relativos, confirmar o estado do DWG na API e abrir as duas vistas gerenciadas. Conferir orientação, cobertura e mobiliário na janela.

## Limites e revisão

A cópia foi fechada sem salvar. A consulta também retornou duas entradas sem caminho, descritas em EBIM-OBS-0013. A persistência após reabrir não foi testada. Registro em DRAFT.

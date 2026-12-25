# Etapa ou sessão | Inspeção visual de V01 e V02 com DWG carregado

## Metadados para o índice

```json
{
  "id": "EBIM-SES-0022",
  "type": "session",
  "path": "sessions/EBIM-SES-0022.md",
  "status": "COMPLETED",
  "title": "Inspeção visual de V01 e V02 com DWG carregado",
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
    "../../sandbox/VIS-003-validacao-visual-20261217-02/resultado-visual.json"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-SUC-0014",
    "EBIM-OBS-0013",
    "EBIM-SES-0021"
  ],
  "relatedErrors": [
    "EBIM-ERR-0007"
  ],
  "relatedLessons": [
    "EBIM-LES-0007"
  ],
  "relatedRegressions": [
    "EBIM-REG-0007"
  ]
}
```

## Trabalho realizado

O Revit 2026.5 abriu uma cópia descartável do RVT com o DWG ao lado. A API informou Loaded para o DWG no caminho esperado. O comando criou V01 e V02 com nomes alternativos, preservando as vistas manuais.

Na janela do Revit, a V01 apresentou a axonométrica com cobertura verde. A V02 mostrou a vista superior sem cobertura e com mobiliário visível. A API confirmou Sombreado com arestas e a visibilidade da categoria de coberturas.

O RVT foi fechado sem salvar. Os hashes do RVT, do DWG e do manifesto restaurado conferiram.

## Limites e retomada

A consulta retornou duas entradas NotFound sem caminho. Sua identidade e seu efeito permanecem desconhecidos. A persistência após salvar e reabrir segue sem teste.

Acerto EBIM-SUC-0014 e observação EBIM-OBS-0013. O caso da referência relativa permanece ligado a EBIM-ERR-0007, EBIM-LES-0007 e ao protocolo planejado EBIM-REG-0007.

## Revisão

Evidências locais nos metadados. Registro em DRAFT para revisão.

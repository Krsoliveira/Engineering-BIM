# Observação | Duas referências sem caminho na consulta do Revit

## Metadados para o índice

```json
{
  "id": "EBIM-OBS-0013",
  "type": "observation",
  "path": "observations/EBIM-OBS-0013.md",
  "status": "DRAFT",
  "title": "Duas referências sem caminho na consulta do Revit",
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
    "../../sandbox/VIS-003-validacao-visual-20261217-02/resultado-visual.json",
    "sessions/EBIM-SES-0022.md",
    "../../sandbox/VIS-003-diagnostico-referencias-20261217-03/referencias-v3.json",
    "../../sandbox/VIS-003-diagnostico-referencias-20261217-03/uso-tabelas.txt"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-SES-0022",
    "EBIM-SUC-0014"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Observação

A consulta de referências externas retornou três entradas. O DWG esperado constou como Loaded com o caminho da cópia. As outras duas entradas constaram como NotFound e apresentaram caminho vazio.

## Limites

A investigação posterior identificou a entrada 8 como KeynoteTable e a entrada 2375 como AssemblyCodeTable. Ambas retornaram NotFound com caminho salvo e absoluto vazios. A referência CAD 2818 constou como Loaded e não houve vínculo RVT no inventário consultado. A cópia apresentou zero etiquetas de nota-chave, zero valores de nota-chave e zero códigos de montagem preenchidos. Não foi identificada necessidade de configurar essas tabelas para V01 e V02. A conclusão se limita à cópia consultada.

## Revisão

Consultar o [diagnóstico de referências](../../../sandbox/VIS-003-diagnostico-referencias-20261217-03/referencias-v3.json) e as [contagens de uso](../../../sandbox/VIS-003-diagnostico-referencias-20261217-03/uso-tabelas.txt). A sessão foi encerrada sem salvar e os hashes do RVT, do DWG e do manifesto conferiram. A validade permanece DRAFT. Consulte os [tipos da API](https://help.autodesk.com/view/RVT/2026/ENU/?guid=4ccfe92f-71d9-e9d6-c308-5a178186837b) e as [restrições de status](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API-MainReference/files/html/69a596e8-72a8-52d6-a807-c443b5891dba.htm).

## Numeração

Criado em uma cópia local como EBIM-OBS-0011, número que a main já usava para outro assunto. Renumerado para EBIM-OBS-0013 em 24/12/2026, sem mudança de conteúdo técnico.

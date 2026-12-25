# Teste de regressão | Verificar a resolução de referências CAD na cópia

## Metadados para o índice

```json
{
  "id": "EBIM-REG-0007",
  "type": "regression",
  "path": "regressions/EBIM-REG-0007.md",
  "status": "PLANNED",
  "title": "Verificar a resolução de referências CAD na cópia",
  "stage": "VIS-003",
  "category": "visualização BIM",
  "context": "Revit 2026.5, cópia descartável do piloto e compilação local",
  "createdOn": "2026-12-17",
  "updatedOn": "2026-12-17",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "vis-003",
    "visualizacao"
  ],
  "evidence": [
    "sessions/EBIM-SES-0022.md",
    "../../sandbox/VIS-003-validacao-visual-20261217-02/resultado-visual.json"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-SES-0021",
    "EBIM-SES-0022"
  ],
  "relatedErrors": [
    "EBIM-ERR-0007"
  ],
  "relatedLessons": [
    "EBIM-LES-0007"
  ],
  "relatedRegressions": [],
  "mode": "MANUAL",
  "testRef": "Protocolo EBIM-REG-0007"
}
```

## Caso reproduzível

Com autorização para abrir o Revit, preparar uma cópia descartável de um RVT com referência CAD relativa. Registrar os hashes dos originais. Abrir a cópia sem o DWG no caminho relativo e registrar o aviso de referência não solucionada.

Fechar sem salvar. Disponibilizar uma cópia do DWG no caminho esperado e reabrir o RVT de teste. Conferir se o aviso desapareceu e se a referência está resolvida.

## Critério

A verificação prévia identifica o arquivo ausente. Na segunda abertura, o Revit resolve a referência e os hashes dos originais permanecem iguais.

## Limite

Protocolo manual planejado. A sessão EBIM-SES-0021 registrou o aviso sem o DWG e a sessão EBIM-SES-0022 confirmou Loaded em outra cópia com o DWG disponível. A identificação prévia do arquivo ausente ainda não foi testada como parte do protocolo. Manter PLANNED até verificar todos os critérios e registrar a evidência.

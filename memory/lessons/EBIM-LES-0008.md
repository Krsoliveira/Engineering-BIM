# Lição | Validar a codificação de textos antes de gerar JSON no IronPython

## Metadados para o índice

```json
{
  "id": "EBIM-LES-0008",
  "type": "lesson",
  "path": "lessons/EBIM-LES-0008.md",
  "status": "DRAFT",
  "title": "Validar a codificação de textos antes de gerar JSON no IronPython",
  "stage": "VIS-003",
  "category": "diagnóstico Revit",
  "context": "pyRevit, IronPython 2.7.12 e .NET 10 na sessão de diagnóstico do Revit 2026.5",
  "createdOn": "2026-12-17",
  "updatedOn": "2026-12-17",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "vis-003",
    "pyrevit",
    "ironpython",
    "json",
    "serializacao"
  ],
  "evidence": [
    "errors/EBIM-ERR-0008.md",
    "../../sandbox/VIS-003-diagnostico-referencias-20261217-03/diagnostico-v3.py",
    "../../sandbox/VIS-003-diagnostico-referencias-20261217-03/referencias-v3.json"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0008"
  ],
  "relatedLessons": [],
  "relatedRegressions": [
    "EBIM-REG-0008"
  ]
}
```

## Aprendizado

A serialização de textos retornados pela API em IronPython pode falhar durante a conversão de codificação. Abrir o destino antes de serializar pode deixar um arquivo parcial. No diagnóstico VIS-003, a tentativa de normalização não eliminou a falha.

## Prevenção

Definir como tratar texto Unicode e bytes antes da serialização. Gerar o conteúdo em memória e validar o JSON antes de gravar o destino. Testar caracteres acentuados, aspas, barras e quebras de linha no mesmo runtime usado pelo pyRevit.

A versão 3 gerou um relatório válido para o caso observado. O tratamento de outras codificações ainda requer teste. A ocorrência EBIM-ERR-0008 e o protocolo EBIM-REG-0008 preservam a rastreabilidade.

## Revisão

Lição em DRAFT. Revisar após a reprodução com dados sintéticos e a execução autorizada do protocolo.

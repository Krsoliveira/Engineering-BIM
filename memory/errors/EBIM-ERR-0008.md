# Erro | Falha de decodificação ao serializar o diagnóstico no IronPython

## Metadados para o índice

```json
{
  "id": "EBIM-ERR-0008",
  "type": "error",
  "path": "errors/EBIM-ERR-0008.md",
  "status": "INVESTIGATING",
  "title": "Falha de decodificação ao serializar o diagnóstico no IronPython",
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
    "../../sandbox/VIS-003-diagnostico-referencias-20261217-03/diagnostico.py",
    "../../sandbox/VIS-003-diagnostico-referencias-20261217-03/referencias.json",
    "../../sandbox/VIS-003-diagnostico-referencias-20261217-03/diagnostico-v2.py",
    "../../sandbox/VIS-003-diagnostico-referencias-20261217-03/diagnostico-v3.py",
    "../../sandbox/VIS-003-diagnostico-referencias-20261217-03/referencias-v3.json"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [
    "EBIM-LES-0008"
  ],
  "relatedRegressions": [
    "EBIM-REG-0008"
  ],
  "severity": "LOW",
  "nonObvious": true
}
```

## Diagnóstico

Na consulta VIS-003, `json.dump` gerou `UnicodeDecodeError` ao codificar texto com o byte `0xe3`. O arquivo `referencias.json` ficou incompleto. A tentativa com `json.dumps` e normalização também falhou no codificador do IronPython. O modelo foi apenas consultado.

## Investigação

O console mostrou a falha em `py_encode_basestring_ascii`. A origem exata da representação do texto ainda precisa ser confirmada com dados sintéticos. A versão 3 escapou os caracteres e produziu um JSON válido para os dados observados. Essa solução ainda não foi verificada com outras codificações.

## Prevenção

Definir a codificação dos dados de entrada, validar a serialização antes de abrir o arquivo de destino e conferir a leitura do JSON gerado. A lição EBIM-LES-0008 e o protocolo EBIM-REG-0008 acompanham esta ocorrência.

## Encerramento

A correção foi demonstrada para o relatório observado. A reprodução controlada e a regressão continuam pendentes. Manter INVESTIGATING até revisar a causa e obter a evidência do teste. O relatório parcial e os scripts estão indicados nos metadados.

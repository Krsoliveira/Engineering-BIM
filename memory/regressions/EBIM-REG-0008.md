# Teste de regressão | Preservar caracteres no JSON de diagnóstico do IronPython

## Metadados para o índice

```json
{
  "id": "EBIM-REG-0008",
  "type": "regression",
  "path": "regressions/EBIM-REG-0008.md",
  "status": "PLANNED",
  "title": "Preservar caracteres no JSON de diagnóstico do IronPython",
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
    "../../sandbox/VIS-003-diagnostico-referencias-20261217-03/diagnostico.py",
    "../../sandbox/VIS-003-diagnostico-referencias-20261217-03/diagnostico-v3.py",
    "../../sandbox/VIS-003-diagnostico-referencias-20261217-03/referencias-v3.json"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0008"
  ],
  "relatedLessons": [
    "EBIM-LES-0008"
  ],
  "relatedRegressions": [],
  "mode": "MANUAL",
  "testRef": "Protocolo EBIM-REG-0008"
}
```

## Caso reproduzível

O erro EBIM-ERR-0008 ocorreu na geração de um relatório por pyRevit com IronPython 2.7.12. O teste manual foi planejado para verificar o comportamento no runtime afetado. Uma execução em outro Python não substitui essa verificação.

## Procedimento

1. Em ambiente autorizado com o mesmo runtime, preparar em memória textos sintéticos com caracteres acentuados, aspas, barras e quebras de linha. Incluir Unicode e bytes com codificação declarada.
2. Reproduzir a serialização original com `json.dump` e registrar o resultado ou a exceção. Se a falha não ocorrer, registrar a diferença de ambiente e manter a investigação aberta.
3. Aplicar a rotina corrigida aos mesmos dados. Decodificar bytes com a codificação declarada e verificar que entradas inválidas são rejeitadas de forma explícita.
4. Ler o JSON resultante e comparar cada valor com o texto original. Verificar também que uma falha de serialização não substitui um arquivo de destino existente.

## Critério de aprovação

Todos os casos válidos retornam os textos esperados após a leitura. Entradas inválidas produzem erro claro e preservam o destino. A evidência identifica o runtime, os casos e os resultados.

## Estado

PLANNED. O relatório da versão 3 foi lido com sucesso no diagnóstico original. A suíte descrita aqui ainda não foi executada. A execução e qualquer alteração de arquivos de teste exigem autorização.

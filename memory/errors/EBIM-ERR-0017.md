# Erro | Invoke no Navegador selecionou a vista sem abri-la

## Metadados para o índice

```json
{
  "stage": "VIS-003",
  "category": "automação da interface",
  "context": "Navegador de projeto do Revit 2026 com WebView2",
  "createdOn": "2026-12-17",
  "updatedOn": "2026-12-24",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "uia",
    "navegador"
  ],
  "evidence": [
    "sessions/EBIM-SES-0020.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [],
  "relatedLessons": [
    "EBIM-LES-0017"
  ],
  "relatedRegressions": [
    "EBIM-REG-0017"
  ],
  "id": "EBIM-ERR-0017",
  "type": "error",
  "path": "errors/EBIM-ERR-0017.md",
  "status": "INVESTIGATING",
  "title": "Invoke no Navegador selecionou a vista sem abri-la",
  "severity": "LOW",
  "nonObvious": true
}
```

## Sintoma

A ação Invoke sobre a entrada de vista no Navegador selecionou o item sem abrir a vista. SetFocus também informou que o elemento não podia receber foco.

## Investigação

O Navegador utilizava um controle WebView2 com processo de janela distinto do processo principal. O duplo clique na entrada visível abriu a vista. A causa interna do comportamento de Invoke não foi comprovada.

## Prevenção

Conferir o título da vista ativa após a ação. Validar a janela proprietária do controle e o foco antes de enviar entrada. O protocolo EBIM-REG-0017 permanece planejado.

## Numeração

Criado em uma cópia local como EBIM-ERR-0006, número que a main já usava para outro assunto. Renumerado para EBIM-ERR-0017 em 24/12/2026, sem mudança de conteúdo técnico.

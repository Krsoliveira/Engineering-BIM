# Teste de regressão | Verificar a abertura da vista pelo título do documento

## Metadados para o índice

```json
{
  "stage": "VIS-003",
  "category": "automação da interface",
  "context": "Protocolo de abertura de vista em modelo descartável",
  "createdOn": "2026-12-17",
  "updatedOn": "2026-12-24",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "uia",
    "regressao"
  ],
  "evidence": [],
  "relatedDecisions": [],
  "relatedRecords": [],
  "relatedErrors": [
    "EBIM-ERR-0017"
  ],
  "relatedLessons": [
    "EBIM-LES-0017"
  ],
  "relatedRegressions": [],
  "id": "EBIM-REG-0017",
  "type": "regression",
  "path": "regressions/EBIM-REG-0017.md",
  "status": "PLANNED",
  "title": "Verificar a abertura da vista pelo título do documento",
  "mode": "MANUAL",
  "testRef": "Protocolo EBIM-REG-0017"
}
```

## Caso reproduzível

Em uma sessão autorizada do Revit 2026 com projeto descartável e duas vistas 3D, selecionar uma vista pelo Navegador usando a ação acessível Invoke. Conferir se o título da janela mudou para essa vista.

Abrir a mesma entrada com duplo clique e verificar o título. Registrar o comportamento de ambas as ações, a versão e o foco da janela.

## Critério

A rotina de navegação deve confirmar a vista ativa antes de declarar sucesso. Encerrar o projeto descartável sem salvar.

## Limite

Protocolo manual planejado para reproduzir o comportamento de interface. A execução controlada ainda depende de autorização.

## Numeração

Criado em uma cópia local como EBIM-REG-0006, número que a main já usava para outro assunto. Renumerado para EBIM-REG-0017 em 24/12/2026, sem mudança de conteúdo técnico.

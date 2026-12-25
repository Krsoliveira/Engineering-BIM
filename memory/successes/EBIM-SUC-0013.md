# Acerto | Nomes alternativos e estilo das vistas validados no Revit

## Metadados para o índice

```json
{
  "id": "EBIM-SUC-0013",
  "type": "success",
  "path": "successes/EBIM-SUC-0013.md",
  "status": "DRAFT",
  "title": "Nomes alternativos e estilo das vistas validados no Revit",
  "stage": "VIS-003",
  "category": "visualização BIM",
  "context": "Revit 2026.5, cópia descartável do piloto e compilação local",
  "createdOn": "2026-12-17",
  "updatedOn": "2026-12-24",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "vis-003",
    "visualizacao"
  ],
  "evidence": [
    "../../sandbox/VIS-003-validacao-estilo-20261217-01/resultado-validacao.json",
    "sessions/EBIM-SES-0021.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-SES-0021",
    "EBIM-OBS-0012"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Resultado reproduzível

Na cópia do piloto, um validador em processo verificou conflitos com vistas manuais, escolha de nomes alternativos, preservação dos nomes e estilos existentes, orientação, visibilidade da cobertura e Sombreado com arestas nas vistas gerenciadas.

A segunda execução retornou duas vistas sem alteração. Após mudar o estilo de uma vista gerenciada, o serviço atualizou apenas essa vista e restaurou o estilo. O grupo de teste foi revertido.

O comando real da faixa de opções também informou duas criações e, na repetição, duas vistas sem alteração.

## Reutilização

Em uma cópia autorizada, verificar nomes e estilos das vistas existentes, executar o comando duas vezes e conferir as contagens. Para validar atualização, alterar somente uma vista gerenciada no teste e executar novamente.

## Limites e revisão

O aviso de referência CAD ocorreu na abertura. A aparência após disponibilizar o DWG não foi inspecionada. Persistência após salvar e reabrir e projetos com vínculos RVT permanecem pendentes. Evidência de execução no relatório e na sessão EBIM-SES-0021. Registro em DRAFT.

# Erro | Referência CAD ausente ao abrir a cópia de validação

## Metadados para o índice

```json
{
  "id": "EBIM-ERR-0007",
  "type": "error",
  "path": "errors/EBIM-ERR-0007.md",
  "status": "INVESTIGATING",
  "title": "Referência CAD ausente ao abrir a cópia de validação",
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
    "sessions/EBIM-SES-0021.md",
    "sessions/EBIM-SES-0022.md"
  ],
  "relatedDecisions": [],
  "relatedRecords": [
    "EBIM-SES-0021",
    "EBIM-SES-0022"
  ],
  "relatedErrors": [],
  "relatedLessons": [
    "EBIM-LES-0007"
  ],
  "relatedRegressions": [
    "EBIM-REG-0007"
  ],
  "severity": "LOW",
  "nonObvious": true
}
```

## Sintoma e impacto

Ao abrir a cópia descartável, o Revit informou uma referência CAD não solucionada no caminho relativo da pasta de teste. Os testes de propriedades e nomes passaram. A falta da referência limita a avaliação visual do modelo.

## Reprodução e investigação

Copiar o RVT para outra pasta sem o DWG relativo e abri-lo no Revit 2026 pode produzir o aviso. Na execução registrada, o caminho exibido apontou para a pasta da cópia, onde o DWG ainda não existia.

O DWG foi disponibilizado depois e seu hash foi conferido. Na sessão EBIM-SES-0022, outra cópia foi aberta com o DWG no caminho esperado e a API informou Loaded. A identidade das duas outras entradas sem caminho continua desconhecida. O protocolo completo EBIM-REG-0007 permanece planejado.

## Prevenção

Inventariar referências relativas antes de abrir a cópia. Conferir os arquivos nos caminhos esperados e validar sua resolução no Revit quando houver autorização. Seguir a lição EBIM-LES-0007 e o protocolo EBIM-REG-0007.

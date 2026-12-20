# Observação | Requisitos gerais do Revit 2026 e referências da build 26.5.10.38

## Metadados para o índice

```json
{
  "id": "EBIM-OBS-0001",
  "type": "observation",
  "path": "observations/EBIM-OBS-0001.md",
  "status": "DRAFT",
  "title": "Requisitos gerais do Revit 2026 e referências da build 26.5.10.38",
  "stage": "MEM-003.D.2.A",
  "category": "compatibilidade",
  "context": "Revit 2026.5.1, API 26.5.10.0",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "dotnet"
  ],
  "evidence": [
    "../documentation/Matriz-Compatibilidade.md",
    "knowledge/EBIM-KNW-0005.md",
    "successes/EBIM-SUC-0002.md"
  ],
  "relatedDecisions": [
    "ADR-004",
    "ADR-011"
  ],
  "relatedRecords": [
    "EBIM-KNW-0005",
    "EBIM-SUC-0002"
  ],
  "relatedErrors": [
    "EBIM-ERR-0001"
  ],
  "relatedLessons": [
    "EBIM-LES-0001"
  ],
  "relatedRegressions": [
    "EBIM-REG-0001"
  ]
}
```

## Fato observado

Em FND-004.C, a compilação experimental para net8.0-windows falhou com CS1705. O levantamento em KNW-0005 registra que o guia geral de 2026 cita .NET 8. Na build examinada, RevitAPI.dll e RevitAPIUI.dll referenciam System.Runtime 10.0.0.0. A compilação com net10.0-windows teve sucesso em FND-004.C.1. A evidência cobre uma build. Espera-se que o alvo seja compatível com as duas referências locais.

## Investigação

Uma atualização pode mudar os requisitos dentro do mesmo ano comercial. Outra explicação para uma divergência futura seria o projeto apontar para DLLs de outra instalação. Sob autorização, comparar a build, os caminhos efetivamente usados e as referências de ambas as DLLs antes de repetir EBIM-REG-0001. Confirmar a incompatibilidade apenas para a combinação que reproduzir o diagnóstico. Se os caminhos divergirem, esclarecer a origem dos arquivos antes de atribuir a falha à build.

## Revisão

Em 18/12/2026, o assistente conferiu os documentos locais relacionados a ADR-004, ADR-011. A revisão foi documental. A investigação proposta depende de autorização. Reavaliar quando mudar a build ou a origem das DLLs.

- [Matriz-Compatibilidade.md](../../documentation/Matriz-Compatibilidade.md)
- [EBIM-KNW-0005.md](../knowledge/EBIM-KNW-0005.md)
- [EBIM-SUC-0002.md](../successes/EBIM-SUC-0002.md)

# Observação | Portabilidade dos testes em outra máquina sem Revit

## Metadados para o índice

```json
{
  "id": "EBIM-OBS-0005",
  "type": "observation",
  "path": "observations/EBIM-OBS-0005.md",
  "status": "DRAFT",
  "title": "Portabilidade dos testes em outra máquina sem Revit",
  "stage": "MEM-003.D.2.B",
  "category": "qualidade",
  "context": "SDK .NET 10, projetos de teste do núcleo e da arquitetura",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "testes",
    "portabilidade"
  ],
  "evidence": [
    "../governance/decisions/ADR-016-025.md",
    "../EngineeringBim.slnx",
    "../tests/EngineeringBim.Domain.Tests/EngineeringBim.Domain.Tests.csproj",
    "../tests/EngineeringBim.Application.Tests/EngineeringBim.Application.Tests.csproj",
    "../tests/EngineeringBim.Architecture.Tests/EngineeringBim.Architecture.Tests.csproj",
    "knowledge/EBIM-KNW-0009.md",
    "successes/EBIM-SUC-0004.md"
  ],
  "relatedDecisions": [
    "ADR-025"
  ],
  "relatedRecords": [
    "EBIM-KNW-0009",
    "EBIM-SUC-0004"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Fato observado

Os três projetos de teste têm alvo net10.0 e suas referências de projeto apontam apenas para Domain e Application. A ADR-025 prevê que possam ser compilados individualmente sem os projetos de integração. A solução completa depende das DLLs locais da Autodesk. A documentação consultada não registra execução desses três projetos em uma segunda máquina sem Revit.

## Investigação

Uma dependência indireta da instalação local poderia passar despercebida. Uma falha também pode resultar de SDK incompatível, restauração incompleta ou ausência dos arquivos de projeto que os testes de arquitetura consultam.

Com autorização específica para o ambiente e a execução, usar a mesma revisão do repositório completo em máquina sem Revit, conferir o SDK e validar cada projeto de teste separadamente. Comparar descoberta, aprovações, falhas e testes ignorados com a mesma revisão de referência. Confirmar a portabilidade nesse ambiente se os três projetos compilarem e os testes esperados passarem sem DLLs Autodesk. Se faltar um pré-requisito, registrar o bloqueio e sua origem.

## Revisão

Em 18/12/2026, o assistente comparou as referências locais durante MEM-003.D.2.B. A revisão foi documental. Reavaliar quando houver evidência de execução em outro ambiente.

- [ADR-016-025.md](../../governance/decisions/ADR-016-025.md)
- [EngineeringBim.slnx](../../EngineeringBim.slnx)
- [EngineeringBim.Domain.Tests.csproj](../../tests/EngineeringBim.Domain.Tests/EngineeringBim.Domain.Tests.csproj)
- [EngineeringBim.Application.Tests.csproj](../../tests/EngineeringBim.Application.Tests/EngineeringBim.Application.Tests.csproj)
- [EngineeringBim.Architecture.Tests.csproj](../../tests/EngineeringBim.Architecture.Tests/EngineeringBim.Architecture.Tests.csproj)
- [EBIM-KNW-0009.md](../knowledge/EBIM-KNW-0009.md)
- [EBIM-SUC-0004.md](../successes/EBIM-SUC-0004.md)

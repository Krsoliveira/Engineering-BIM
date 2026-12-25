# Engineering-BIM

Projeto de aprendizagem e desenvolvimento em C# com a Revit API para Engenharia Civil e BIM.

## Começar

- Consulte [as instruções do workspace](AGENTS.md).
- Veja [o estado atual](documentation/PROJECT-STATUS.md), [o roadmap](documentation/ROADMAP.md) e [o histórico](documentation/CHANGELOG.md).
- Consulte [as decisões de arquitetura](governance/decisions) e [o índice do IA Memory](memory/index/memory-index.json).
- Para o piloto residencial, veja [as diretrizes de visualização](documentation/Visualizacao-3D.md).

## Ambiente

O SDK é definido em global.json. No ambiente local aprovado, execute scripts/Activate-EngineeringBIM.ps1 em PowerShell dedicado. A solução completa precisa das DLLs locais do Revit. Os testes portáteis de domínio, aplicação e arquitetura podem ser executados individualmente.

## Governança

Consulte [o fluxo de GitHub e releases](documentation/GitHub-Governanca.md). Preserve modelos originais, credenciais e bibliotecas Autodesk fora do repositório. Operações com o Revit e publicações exigem autorização conforme AGENTS.md.

## Licença

O código e a documentação deste repositório usam a [licença MIT](LICENSE): podem ser usados, alterados e distribuídos, inclusive para fins comerciais, com o aviso de autoria e sem garantia. O Revit e as bibliotecas Autodesk não fazem parte do repositório e seguem os termos da Autodesk.

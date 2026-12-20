# Conhecimento | Distribuição, manifesto e preservação dos complementos existentes

## Metadados para o índice

```json
{
  "id": "EBIM-KNW-0010",
  "type": "knowledge",
  "path": "knowledge/EBIM-KNW-0010.md",
  "status": "DRAFT",
  "title": "Distribuição, manifesto e preservação dos complementos existentes",
  "stage": "MEM-003.C.3.C",
  "category": "distribuição",
  "context": "Engineering-BIM, .NET 10 e Revit 2026.5.1",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "revit",
    "manifesto",
    "sha256"
  ],
  "evidence": [
    "https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API/files/Revit_API_Developers_Guide/Introduction/Add_In_Integration/Revit_API_Revit_API_Developers_Guide_Introduction_Add_In_Integration_Add_in_Registration_html.html",
    "https://learn.microsoft.com/en-us/powershell/module/microsoft.powershell.utility/get-filehash?view=powershell-7.5",
    "../src/EngineeringBim.Revit.Host/App.cs",
    "../src/Revit.Build.props",
    "../governance/decisions/ADR-016-025.md",
    "../documentation/CHANGELOG.md",
    "../documentation/PROJECT-STATUS.md"
  ],
  "relatedDecisions": [
    "ADR-018",
    "ADR-019",
    "ADR-024"
  ],
  "relatedRecords": [
    "EBIM-SUC-0005",
    "EBIM-SUC-0006"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Conceito e aplicação

**Por que uma cópia íntegra pode não produzir um botão no Revit?** A distribuição coloca os binários no destino. O manifesto associa uma entrada ao código. A inicialização executa o ponto de entrada. Cada etapa precisa de evidência própria.

1. **Distribuição.** O histórico registra quatro DLLs, quatro PDBs e um arquivo de dependências no disco D. As referências Autodesk usam Private="false". Conferir a lista do pacote e comparar SHA-256 entre origem e destino por caminho relativo. A igualdade dos hashes indica conteúdo correspondente. A procedência da origem exige verificação própria.
2. **Registro.** Para a classe EngineeringBim.Revit.Host.App, que implementa IExternalApplication, conferir Type="Application", Assembly apontando para a DLL do Host, FullClassName com o nome completo da classe e AddInId exclusivo na sessão. Um manifesto por usuário limita o alcance do registro. Avaliar colisões de nome de arquivo e de identificador também no escopo global.
3. **Preservação.** Antes de uma mudança autorizada, inventariar caminhos e hashes dos manifestos existentes. Depois, conferir que apenas a entrada autorizada mudou. Em FND-005.B.3.C.3, os sete manifestos anteriores permaneceram iguais. A verificação de funcionamento das outras extensões é uma tarefa separada.
4. **Carregamento.** Em abertura autorizada, conferir o journal, a inicialização do Host e a presença do botão. Registrar o resultado do comando separadamente.

O guia Autodesk 2026 ilustra uma pasta final “Revit 2026”. O registro histórico deste projeto usa `%APPDATA%\Autodesk\Revit\Addins\2026\EngineeringBim.addin` no perfil real. O terminal dedicado redireciona APPDATA. Antes de um registro futuro, confirmar a pasta efetivamente usada pela instalação e pelo perfil, sem duplicar manifestos para experimentar caminhos.

## Verificação e aprendizado

Suponha hashes idênticos no pacote e um FullClassName desatualizado. A cópia passa na verificação, mas o Revit pode falhar ao localizar a classe. Compare o nome declarado em App.cs com a entrada esperada e identifique qual etapa exige correção. A revisão confirmou o nome da classe no código e o histórico de distribuição. O manifesto instalado ficou fora da consulta.

## Revisão

Em 18/12/2026, o assistente comparou as fontes oficiais com os arquivos locais e as decisões ADR-018, ADR-019, ADR-024. A revisão foi documental. O exercício permanece sem execução. Reavaliar ao mudar a build, a estrutura do pacote ou o perfil de registro.

- [Autodesk Revit 2026 — Add-in Registration, locais de registro e campos do manifesto](https://help.autodesk.com/cloudhelp/2026/ENU/Revit-API/files/Revit_API_Developers_Guide/Introduction/Add_In_Integration/Revit_API_Revit_API_Developers_Guide_Introduction_Add_In_Integration_Add_in_Registration_html.html)
- [Microsoft Learn — Get-FileHash, PowerShell 7.5, descrição e algoritmo SHA-256](https://learn.microsoft.com/en-us/powershell/module/microsoft.powershell.utility/get-filehash?view=powershell-7.5)
- [App.cs](../../src/EngineeringBim.Revit.Host/App.cs)
- [Revit.Build.props](../../src/Revit.Build.props)
- [ADR-016-025.md](../../governance/decisions/ADR-016-025.md)
- [CHANGELOG.md](../../documentation/CHANGELOG.md)
- [PROJECT-STATUS.md](../../documentation/PROJECT-STATUS.md)
- [EBIM-SUC-0005](../successes/EBIM-SUC-0005.md)
- [EBIM-SUC-0006](../successes/EBIM-SUC-0006.md)

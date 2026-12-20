# Conhecimento | Testes unitários, fronteiras arquiteturais e integração com o Revit

## Metadados para o índice

```json
{
  "id": "EBIM-KNW-0009",
  "type": "knowledge",
  "path": "knowledge/EBIM-KNW-0009.md",
  "status": "DRAFT",
  "title": "Testes unitários, fronteiras arquiteturais e integração com o Revit",
  "stage": "MEM-003.C.3.C",
  "category": "qualidade",
  "context": "Engineering-BIM, .NET 10 e Revit 2026.5.1",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "xunit",
    "mtp",
    "arquitetura"
  ],
  "evidence": [
    "https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-test-mtp",
    "https://xunit.net/docs/getting-started/v3/microsoft-testing-platform",
    "../global.json",
    "../Directory.Packages.props",
    "../tests/EngineeringBim.Application.Tests/GetModelInfoHandlerTests.cs",
    "../tests/EngineeringBim.Architecture.Tests/ArchitectureTests.cs",
    "../governance/decisions/ADR-016-025.md",
    "../documentation/PROJECT-STATUS.md"
  ],
  "relatedDecisions": [
    "ADR-008",
    "ADR-025"
  ],
  "relatedRecords": [
    "EBIM-SUC-0004",
    "EBIM-SUC-0007"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Conceito e aplicação

**O que uma suíte aprovada permite concluir?** Depende da pergunta que cada verificação responde.

| Pergunta | Verificação no Engineering-BIM | Limite |
|---|---|---|
| O caso de uso trata um título em branco? | O teste unitário BlankTitleGetsDisplayFallback injeta um leitor controlado e espera “Sem título”. | O leitor real fica fora desse cenário. |
| O núcleo permanece independente da Autodesk? | Os testes de arquitetura inspecionam referências e dependências de tipos. TestProjectsDoNotReferenceRevit verifica os projetos de teste. | Uma verificação do grafo não carrega o complemento. |
| As referências locais são compatíveis? | A compilação da solução completa usa as DLLs instaladas do Revit. | O sucesso da compilação deixa a inicialização por verificar. |
| O comando funciona no aplicativo? | A validação funcional histórica abriu o diálogo do Model Inspector em um projeto temporário vazio. | Outros tipos de documento exigem cenários próprios. |

O arquivo global.json seleciona Microsoft.Testing.Platform (MTP). Os três projetos de teste referenciam xunit.v3.mtp-v2, versão 4.0.4 na configuração central. O xUnit fornece a estrutura de testes e o MTP coordena sua execução. O SDK espera projetos compatíveis com MTP quando essa opção está ativa. Ao adicionar um projeto, conferir o pacote e o executor antes de interpretar uma falha de descoberta.

A ADR-025 separa os testes portáteis da compilação Autodesk. Os testes de arquitetura precisam dos arquivos do repositório. A portabilidade em uma segunda máquina sem Revit permanece sem comprovação. O histórico de FND-005.B.3.C.2 registra 26 aprovações e nenhum teste ignorado.

## Verificação e aprendizado

Imagine que os 26 testes passem e o botão desapareça. Qual evidência procurar? Conferir primeiro se o Host foi registrado e carregado e se a criação da Ribbon foi registrada no journal. Uma falha nessa etapa pode coexistir com testes unitários aprovados. A inspeção documental confirmou a escolha do executor e a separação dos projetos. A hipótese do botão permanece um exercício.

## Revisão

Em 18/12/2026, o assistente comparou as fontes oficiais com os arquivos locais e as decisões ADR-008, ADR-025. A revisão foi documental. O exercício permanece sem execução. Reavaliar ao mudar o SDK, os pacotes de teste ou o grafo de projetos.

- [Microsoft Learn — dotnet test com MTP, seleção via global.json no SDK .NET 10](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-test-mtp)
- [xUnit.net v3 — Microsoft Testing Platform, escolha do pacote MTP v2](https://xunit.net/docs/getting-started/v3/microsoft-testing-platform)
- [global.json](../../global.json)
- [Directory.Packages.props](../../Directory.Packages.props)
- [GetModelInfoHandlerTests.cs](../../tests/EngineeringBim.Application.Tests/GetModelInfoHandlerTests.cs)
- [ArchitectureTests.cs](../../tests/EngineeringBim.Architecture.Tests/ArchitectureTests.cs)
- [ADR-016-025.md](../../governance/decisions/ADR-016-025.md)
- [PROJECT-STATUS.md](../../documentation/PROJECT-STATUS.md)
- [EBIM-SUC-0004](../successes/EBIM-SUC-0004.md)
- [EBIM-SUC-0007](../successes/EBIM-SUC-0007.md)

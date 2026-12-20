# Conhecimento | Isolamento do SDK .NET, dos caches e das variáveis de ambiente

## Metadados para o índice

```json
{
  "id": "EBIM-KNW-0011",
  "type": "knowledge",
  "path": "knowledge/EBIM-KNW-0011.md",
  "status": "DRAFT",
  "title": "Isolamento do SDK .NET, dos caches e das variáveis de ambiente",
  "stage": "MEM-003.C.3.D",
  "category": "ambiente",
  "context": "Engineering-BIM, Windows, SDK .NET 10.0.405 e NuGet",
  "createdOn": "2026-12-18",
  "updatedOn": "2026-12-18",
  "validity": "DRAFT",
  "tags": [
    "dotnet",
    "nuget",
    "powershell"
  ],
  "evidence": [
    "https://learn.microsoft.com/en-us/dotnet/core/tools/global-json",
    "https://learn.microsoft.com/en-us/nuget/consume-packages/managing-the-global-packages-and-cache-folders",
    "https://learn.microsoft.com/en-us/powershell/module/microsoft.powershell.core/about/about_environment_variables?view=powershell-7.5",
    "../scripts/Activate-EngineeringBIM.ps1",
    "../global.json",
    "../NuGet.Config",
    "../governance/decisions/ADR-001-015.md",
    "../AGENTS.md"
  ],
  "relatedDecisions": [
    "ADR-010"
  ],
  "relatedRecords": [
    "EBIM-SUC-0001"
  ],
  "relatedErrors": [],
  "relatedLessons": [],
  "relatedRegressions": []
}
```

## Conceito e aplicação

**Como saber se uma compilação usará o ambiente dedicado?** Verifique separadamente o executável, a versão selecionada e os destinos de escrita. Uma versão correta também pode existir em outra instalação.

| Verificação | Configuração do Engineering-BIM |
|---|---|
| Executável | O script coloca a pasta do SDK no início de PATH e confere se Get-Command resolve para `D:\Engineering-BIM\.tools\dotnet\dotnet.exe`. |
| Versão | Na raiz do workspace, global.json exige o SDK 10.0.405, desativa rollForward e exclui prévias. O CLI procura global.json a partir do diretório de trabalho e sobe a árvore. |
| Pacotes | NUGET_PACKAGES aponta para `D:\Engineering-BIM\.cache\nuget\packages`. O cache HTTP, os plugins e a área temporária do NuGet têm destinos próprios. |
| Perfil e temporários | DOTNET_CLI_HOME, APPDATA, LOCALAPPDATA, TEMP e TMP são redirecionados pelo script para a árvore de cache do projeto. |

A ADR-010 concentra a configuração no processo dedicado. Processos filhos herdam essas variáveis. Alterações persistentes no perfil do usuário poderiam afetar outros projetos. A separação por diretório também não impede que outro processo do mesmo usuário acesse os arquivos.

Para uso autorizado do Revit, iniciar pelo perfil real do Windows fora do terminal ativado. O redirecionamento de APPDATA pode mudar a pasta em que um processo procura os manifestos do usuário.

## Verificação e aprendizado

Imagine que a versão exibida seja 10.0.405 e o executável esteja em Program Files. O critério de isolamento falhou. Antes de compilar, interromper a operação dependente e conferir a pasta de trabalho, a ordem de PATH e os destinos do NuGet. Se a versão exata faltar, não flexibilizar global.json sem autorização.

A inspeção confirmou os valores declarados no script e no global.json. O ambiente efetivo de uma execução futura ainda precisa ser conferido. Qual destino deve ser investigado se somente o cache HTTP estiver fora do disco D? A variável NUGET_HTTP_CACHE_PATH.

## Revisão

Em 18/12/2026, o assistente comparou a documentação oficial online com os arquivos locais. Revisão documental, sem execução do exercício. Reavaliar ao mudar o SDK, o script de ativação ou o perfil de execução.

- [Microsoft Learn — global.json, seleção do SDK e rollForward](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json)
- [Microsoft Learn — NuGet, pastas de pacotes e caches](https://learn.microsoft.com/en-us/nuget/consume-packages/managing-the-global-packages-and-cache-folders)
- [Microsoft Learn — PowerShell 7.5, variáveis de ambiente e processos filhos](https://learn.microsoft.com/en-us/powershell/module/microsoft.powershell.core/about/about_environment_variables?view=powershell-7.5)
- [Activate-EngineeringBIM.ps1](../../scripts/Activate-EngineeringBIM.ps1)
- [global.json](../../global.json)
- [NuGet.Config](../../NuGet.Config)
- [ADR-001-015.md](../../governance/decisions/ADR-001-015.md)
- [AGENTS.md](../../AGENTS.md)
- [EBIM-SUC-0001](../successes/EBIM-SUC-0001.md)

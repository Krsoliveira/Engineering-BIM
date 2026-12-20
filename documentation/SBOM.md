# Inventário de software

O projeto usa CycloneDX para .NET 6.2.0 como ferramenta local. O manifesto fica em [dotnet-tools.json](../.config/dotnet-tools.json). A ferramenta é restaurada pelo NuGet configurado no projeto e não integra as dependências da aplicação.

## Gerar no ambiente local

Execute em um PowerShell 7 dedicado, a partir de D:\Engineering-BIM\workspace.

    pwsh -NoProfile -File ./scripts/Generate-Sbom.ps1 -Scope RevitHost

A versão padrão do componente é 0.0.0-dev. Para uma versão identificada, informe `-Version` ao executar. Se a instalação do Revit estiver em outro diretório, informe `-RevitInstallDir`.

O script usa o SDK isolado do D:, copia os arquivos de projeto e configuração do grafo para um diretório de cache exclusivo e restaura nessa cópia. Os arquivos de código e os intermediários do workspace não são alterados. O cache de cada execução é mantido no D: para inspeção.

## Saídas

- `artifacts/sbom/revit-host.cdx.json` contém o grafo CycloneDX do Host e dos projetos referenciados, com dependências NuGet resolvidas.
- `artifacts/sbom/revit-host.autodesk.json` registra nome, versões e SHA-256 das referências RevitAPI e RevitAPIUI fornecidas pelo Revit instalado. As DLLs não são copiadas.
- `artifacts/sbom/portable.cdx.json` contém o grafo da Application e do Domain quando o escopo Portable é usado.

O SBOM descreve dependências do projeto resolvidas no momento da restauração. Não comprova o conteúdo binário de uma release, nem inventaria todo o runtime .NET ou a instalação completa do Revit. Para uma release, confira também os arquivos efetivamente distribuídos e suas versões.

## CI

O workflow de testes gera e armazena o SBOM portátil por 14 dias. Esse escopo funciona sem instalação do Revit. O inventário do Host exige execução local com as referências Autodesk disponíveis.

O script verifica o formato básico, os componentes esperados e a consistência das referências. A auditoria de vulnerabilidades do NuGet é uma verificação separada. Consulte a [documentação do CycloneDX para .NET](https://github.com/CycloneDX/cyclonedx-dotnet) e a [auditoria NuGet](https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages).

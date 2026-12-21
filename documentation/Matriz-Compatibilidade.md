# Matriz de compatibilidade do Engineering-BIM

Revisão FND-004.C.1 da matriz FND-003. Validação local do RevitApiProbe para o Revit 2026.5.1, build 26.5.10.38. Revalidar as DLLs ao mudar de build.

| Componente | Valor validado |
|---|---|
| RevitAPI e RevitAPIUI | 26.5.10.0, com referência a System.Runtime 10.0.0.0 |
| SDK local | 10.0.405 |
| TargetFramework | net10.0-windows |
| LangVersion | 14.0 |
| PlatformTarget | x64 |
| UseWPF e UseWindowsForms | true em ambos |
| Release sem parâmetros de compatibilidade | 0 erros e 0 avisos |

O alvo net8.0-windows falhou com CS1705 nesta build. O suporte a Windows Forms resolveu os conflitos de referências observados com WPF sozinho. A validação cobre compilação e referências. O carregamento e a exportação do piloto foram validados no Revit 2026.5.10.38. A versão validada foi registrada no perfil local. Outras builds exigem nova verificação.

## Reproduzir em um PowerShell dedicado

~~~powershell
& 'D:\Engineering-BIM\workspace\scripts\Activate-EngineeringBIM.ps1'
dotnet.exe build '..\sandbox\experiments\RevitApiProbe\RevitApiProbe.csproj' -c Release --no-incremental
~~~

O script posiciona o terminal no workspace para aplicar global.json. Os caches NuGet, TEMP, TMP, DOTNET_CLI_HOME, APPDATA e LOCALAPPDATA apontam para subpastas de D:\Engineering-BIM\.cache. Os processos filhos herdam essas variáveis. Abra outras ferramentas em terminais separados. Feche o terminal dedicado ao terminar.
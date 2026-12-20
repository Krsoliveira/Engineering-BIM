# Execute em um terminal PowerShell dedicado. Feche-o para encerrar a sessao.
& {
    $ErrorActionPreference = 'Stop'
    $workspace = Split-Path -Parent $PSScriptRoot
    $root = Split-Path -Parent $workspace
    $sdk = "$root\.tools\dotnet"
    $cache = "$root\.cache"
    $version = (Get-Content -Raw -LiteralPath "$workspace\global.json" | ConvertFrom-Json).sdk.version
    if (!(Test-Path "$sdk\sdk\$version\dotnet.dll") -or !(Test-Path "$workspace\NuGet.Config")) {
        throw 'SDK ou configuracao do NuGet ausente.'
    }
    # Aplicativos iniciados neste terminal herdam o perfil temporario.
    $env:APPDATA = "$cache\dotnet\roaming"
    $env:LOCALAPPDATA = "$cache\dotnet\local"
    foreach ($dir in $env:APPDATA, $env:LOCALAPPDATA) {
        [IO.Directory]::CreateDirectory($dir) | Out-Null
    }
    $env:DOTNET_ROOT = $sdk
    $env:DOTNET_ROOT_X64 = $sdk
    $env:DOTNET_HOST_PATH = "$sdk\dotnet.exe"
    $env:DOTNET_CLI_HOME = "$cache\dotnet"
    $env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
    $env:DOTNET_NOLOGO = '1'
    $env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
    $env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
    $env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = 'true'
    $env:DOTNET_CLI_USE_MSBUILD_SERVER = '0'
    $env:MSBUILDDISABLENODEREUSE = '1'
    $env:UseSharedCompilation = 'false'
    $env:NUGET_PACKAGES = "$cache\nuget\packages"
    $env:NUGET_HTTP_CACHE_PATH = "$cache\nuget\http"
    $env:NUGET_PLUGINS_CACHE_PATH = "$cache\nuget\plugins"
    $env:NUGET_SCRATCH = "$cache\nuget\scratch"
    $env:RestoreConfigFile = "$workspace\NuGet.Config"
    $env:TEMP = "$cache\temp"
    $env:TMP = $env:TEMP
    if (($env:Path -split ';')[0] -ne $sdk) { $env:Path = "$sdk;" + $env:Path }
    Set-Location -LiteralPath $workspace
    if ((Get-Command dotnet.exe).Source -ne $env:DOTNET_HOST_PATH) { throw 'Executavel inesperado.' }
    $actual = & $env:DOTNET_HOST_PATH --version
    if ($LASTEXITCODE -ne 0 -or $actual -ne $version) { throw 'Versao do SDK divergente.' }
    Write-Host "Engineering-BIM | SDK $actual | $workspace"
}

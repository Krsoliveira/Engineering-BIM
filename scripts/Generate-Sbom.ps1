[CmdletBinding()]
param(
    [ValidateSet('RevitHost', 'Portable')]
    [string]$Scope = 'RevitHost',
    [ValidatePattern('^[0-9A-Za-z][0-9A-Za-z.+-]*$')]
    [string]$Version = '0.0.0-dev',
    [string]$RevitInstallDir = ''
)

$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
$previousLocation = Get-Location
$previousRevitDir = $env:RevitInstallDir

function Invoke-DotNet {
    param([string[]]$Arguments)
    & $dotnet @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "O comando dotnet falhou com código $LASTEXITCODE."
    }
}

try {
    if ($repo -eq 'D:\Engineering-BIM\workspace') {
        & (Join-Path $repo 'scripts/Activate-EngineeringBIM.ps1')
        $dotnet = $env:DOTNET_HOST_PATH
        $cacheRoot = 'D:\Engineering-BIM\.cache\sbom'
    } else {
        if ($env:CI -ne 'true' -or !$env:RUNNER_TEMP) {
            throw 'Execute no workspace isolado do D: ou no runner de CI.'
        }
        $dotnet = (Get-Command dotnet -ErrorAction Stop).Source
        $cacheRoot = Join-Path $env:RUNNER_TEMP 'engineering-bim-sbom'
    }
    Set-Location -LiteralPath $repo

    if ($Scope -eq 'RevitHost') {
        if (!$RevitInstallDir) {
            $RevitInstallDir = Join-Path $env:ProgramW6432 'Autodesk\Revit 2026'
        }
        $RevitInstallDir = [IO.Path]::GetFullPath($RevitInstallDir)
        foreach ($name in 'RevitAPI.dll', 'RevitAPIUI.dll') {
            if (!(Test-Path -LiteralPath (Join-Path $RevitInstallDir $name) -PathType Leaf)) {
                throw "Referência externa ausente, $name."
            }
        }
        $env:RevitInstallDir = $RevitInstallDir
    }

    Invoke-DotNet -Arguments @('tool', 'restore', '--configfile', (Join-Path $repo 'NuGet.Config'))
    $work = Join-Path $cacheRoot ([Guid]::NewGuid().ToString('N'))
    $snapshot = Join-Path $work 'source'
    $generated = Join-Path $work 'generated'
    [IO.Directory]::CreateDirectory($snapshot) | Out-Null

    # A cópia contém os arquivos que definem o grafo MSBuild e NuGet.
    $inputs = @(
        foreach ($name in 'global.json', 'NuGet.Config', 'Directory.Build.props',
            'Directory.Build.targets', 'Directory.Packages.props') {
            $path = Join-Path $repo $name
            if (Test-Path -LiteralPath $path -PathType Leaf) { Get-Item -LiteralPath $path }
        }
        Get-ChildItem -LiteralPath (Join-Path $repo 'src') -Recurse -File |
            Where-Object {
                $_.FullName -notmatch '[\\/](bin|obj)[\\/]' -and
                ($_.Extension -in '.csproj', '.props', '.targets' -or $_.Name -eq 'packages.lock.json')
            }
    )
    foreach ($inputFile in $inputs) {
        $relative = [IO.Path]::GetRelativePath($repo, $inputFile.FullName)
        $destination = Join-Path $snapshot $relative
        [IO.Directory]::CreateDirectory((Split-Path -Parent $destination)) | Out-Null
        $before = (Get-FileHash -LiteralPath $inputFile.FullName -Algorithm SHA256).Hash
        Copy-Item -LiteralPath $inputFile.FullName -Destination $destination
        $copyHash = (Get-FileHash -LiteralPath $destination -Algorithm SHA256).Hash
        $after = (Get-FileHash -LiteralPath $inputFile.FullName -Algorithm SHA256).Hash
        if ($before -ne $copyHash -or $before -ne $after) {
            throw "Entrada alterada durante a cópia, $relative."
        }
    }

    if ($Scope -eq 'RevitHost') {
        $projectName = 'EngineeringBim.Revit.Host'
        $componentType = 'Application'
        $expected = @('EngineeringBim.Revit', 'EngineeringBim.Application', 'EngineeringBim.Domain')
        $fileName = 'revit-host.cdx.json'
    } else {
        $projectName = 'EngineeringBim.Application'
        $componentType = 'Library'
        $expected = @('EngineeringBim.Domain')
        $fileName = 'portable.cdx.json'
    }
    $project = Join-Path $snapshot "src/$projectName/$projectName.csproj"
    if (!(Test-Path -LiteralPath $project -PathType Leaf)) {
        throw "Projeto não encontrado, $projectName."
    }
    Invoke-DotNet -Arguments @('restore', $project, '--configfile', (Join-Path $repo 'NuGet.Config'), '--disable-build-servers', '-p:Configuration=Release')
    Invoke-DotNet -Arguments @(
        'tool', 'run', 'dotnet-CycloneDX', '--', $project,
        '--recursive', '--include-project-references', '--disable-package-restore',
        '--configuration', 'Release', '--output-format', 'Json', '--spec-version', '1.6',
        '--output', $generated, '--set-name', $projectName,
        '--set-version', $Version, '--set-type', $componentType
    )

    $bomPath = Join-Path $generated 'bom.json'
    $bom = Get-Content -LiteralPath $bomPath -Raw | ConvertFrom-Json -ErrorAction Stop
    if ($bom.bomFormat -ne 'CycloneDX' -or $bom.specVersion -ne '1.6' -or
        $bom.metadata.component.name -ne $projectName -or !$bom.dependencies) {
        throw 'Estrutura básica do SBOM inválida.'
    }
    foreach ($name in $expected) {
        if ($name -notin @($bom.components.name)) { throw "Componente esperado ausente, $name." }
    }
    $refs = @($bom.metadata.component.'bom-ref') + @($bom.components | ForEach-Object { $_.'bom-ref' })
    if (@($refs | Where-Object { !$_ }).Count -gt 0 -or @($refs | Sort-Object -Unique).Count -ne $refs.Count) {
        throw 'Referências de componentes ausentes ou duplicadas.'
    }
    foreach ($dependency in $bom.dependencies) {
        foreach ($reference in @($dependency.ref) + @($dependency.dependsOn)) {
            if ($reference -and $reference -notin $refs) { throw "Referência desconhecida, $reference." }
        }
    }

    $output = Join-Path $repo 'artifacts/sbom'
    [IO.Directory]::CreateDirectory($output) | Out-Null
    Copy-Item -LiteralPath $bomPath -Destination (Join-Path $output $fileName) -Force

    if ($Scope -eq 'RevitHost') {
        $references = @(
            foreach ($name in 'RevitAPI.dll', 'RevitAPIUI.dll') {
                $path = Join-Path $RevitInstallDir $name
                $assembly = [Reflection.AssemblyName]::GetAssemblyName($path)
                $versionInfo = [Diagnostics.FileVersionInfo]::GetVersionInfo($path)
                [ordered]@{
                    fileName = $name
                    assemblyVersion = $assembly.Version.ToString()
                    fileVersion = $versionInfo.FileVersion
                    sha256 = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash.ToLowerInvariant()
                    distribution = 'external-not-redistributed'
                }
            }
        )
        $inventory = [ordered]@{
            formatVersion = '1.0'
            scope = 'RevitHost'
            source = 'Autodesk Revit installation'
            references = $references
        }
        $json = $inventory | ConvertTo-Json -Depth 8
        [IO.File]::WriteAllText((Join-Path $output 'revit-host.autodesk.json'), $json, (New-Object Text.UTF8Encoding($false)))
    }

    Write-Host "SBOM validado em $output/$fileName"
    Write-Host "Intermediários isolados em $work"
} finally {
    $env:RevitInstallDir = $previousRevitDir
    Set-Location -LiteralPath $previousLocation
}

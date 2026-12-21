#requires -Version 7.0
[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [string]$ScratchDirectory
)

$ErrorActionPreference = 'Stop'
if (-not $IsWindows) { throw 'Este protocolo verifica o compartilhamento de arquivos no Windows.' }
$directory = [IO.Path]::GetFullPath($ScratchDirectory)
if (-not [IO.Directory]::Exists($directory)) { throw 'Diretório temporário inexistente.' }
$path = Join-Path $directory ('engineering-bim-file-sharing-' + [guid]::NewGuid().ToString('N') + '.tmp')
$bytes = [Text.Encoding]::UTF8.GetBytes('Engineering-BIM synthetic file sharing test')
$expected = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes))
$handle = $null
$created = $false
try {
    $handle = [IO.File]::Open($path, [IO.FileMode]::CreateNew, [IO.FileAccess]::ReadWrite, [IO.FileShare]::None)
    $created = $true
    $handle.Write($bytes, 0, $bytes.Length)
    $handle.Flush($true)

    $sharingError = $null
    try {
        $reader = [IO.File]::OpenRead($path)
        try { [void][Security.Cryptography.SHA256]::HashData($reader) }
        finally { $reader.Dispose() }
    } catch {
        $exception = $_.Exception
        while ($null -ne $exception.InnerException) { $exception = $exception.InnerException }
        if ($exception -isnot [IO.IOException] -or ($exception.HResult -band 0xffff) -notin @(32, 33)) { throw }
        $sharingError = '{0:X8}' -f $exception.HResult
    }
    if ($null -eq $sharingError) { throw 'A abertura exclusiva não bloqueou a segunda leitura.' }

    $handle.Dispose()
    $handle = $null
    $reader = [IO.File]::OpenRead($path)
    try { $actual = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($reader)) }
    finally { $reader.Dispose() }
    if ($actual -ne $expected) { throw 'O hash após liberar o arquivo diverge do esperado.' }

    [pscustomobject]@{
        Result = 'PASSED'
        SharingError = $sharingError
        HashAfterRelease = $actual
        Scope = 'Arquivo sintético, abertura exclusiva e nova leitura após liberação'
    }
} finally {
    if ($null -ne $handle) { $handle.Dispose() }
    if ($created) { [IO.File]::Delete($path) }
}

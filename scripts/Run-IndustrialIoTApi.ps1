$ErrorActionPreference = "Stop"

$scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $scriptRoot
$apiRoot = Join-Path $repoRoot "IndustrialIoT.Api"
$dllPath = Join-Path $repoRoot "IndustrialIoT.Api\bin\Debug\net8.0\IndustrialIoT.Api.dll"

if (-not (Test-Path $dllPath)) {
    throw "API build output not found at '$dllPath'. Build the project first."
}

$env:ASPNETCORE_URLS = "http://localhost:5000"
Write-Host "Starting IndustrialIoT API on $env:ASPNETCORE_URLS"
Set-Location $apiRoot
dotnet $dllPath

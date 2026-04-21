param(
    [Parameter(Mandatory = $true)]
    [string]$Version,

    [Parameter(Mandatory = $false)]
    [ValidateSet("win-x64", "linux-x64", "osx-x64", "osx-arm64", "all")]
    [string]$Platform = "win-x64"
)

$ErrorActionPreference = "Stop"
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$publishRoot = Join-Path $scriptDir "Publish"
$projectFile = Join-Path $scriptDir "mcp-conscience\mcp-conscience.csproj"

$platforms = if ($Platform -eq "all") {
    @("win-x64", "linux-x64", "osx-x64", "osx-arm64")
} else {
    @($Platform)
}

foreach ($rid in $platforms) {
    Write-Host "Publishing v$Version for $rid..." -ForegroundColor Cyan

    $outputDir = Join-Path $publishRoot "$Version\$rid"
    dotnet publish $projectFile -c Release -r $rid -o $outputDir

    if ($LASTEXITCODE -ne 0) {
        Write-Error "Publish failed for $rid (exit code $LASTEXITCODE)."
        exit 1
    }

    # 更新 Latest 符号链接（仅 Windows 支持目录符号链接）
    $latestDir = Join-Path $publishRoot "Latest\$rid"
    if (Test-Path $latestDir) {
        Remove-Item $latestDir -Recurse -Force
    }
    $null = New-Item -ItemType Junction -Path $latestDir -Target (Resolve-Path $outputDir) -Force

    Write-Host "  -> $outputDir" -ForegroundColor Green
}

Write-Host "`nDone. Published v$Version for: $($platforms -join ', ')." -ForegroundColor Green

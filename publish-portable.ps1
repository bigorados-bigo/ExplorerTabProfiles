param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [string]$OutputRoot = "E:\Dev\ExplorerTabProfiles\PortableBuild"
)

$ErrorActionPreference = "Stop"

$projectPath = "E:\Dev\ExplorerTabProfiles\ExplorerTabProfilesApp\ExplorerTabProfilesApp.csproj"
$nugetConfig = "E:\Dev\ExplorerTabProfiles\NuGet.Config"
$iconPath = "E:\Dev\ExplorerTabProfiles\ExplorerTabProfiles.ico"
$appName = "ExplorerTabProfilesApp"
$publishDir = Join-Path $OutputRoot "$appName-portable"
$zipPath = Join-Path $OutputRoot "$appName-portable.zip"

Get-Process $appName -ErrorAction SilentlyContinue | Stop-Process -Force

if (Test-Path $publishDir) {
    Remove-Item -LiteralPath $publishDir -Recurse -Force
}

New-Item -ItemType Directory -Path $publishDir -Force | Out-Null

dotnet publish $projectPath `
    -c $Configuration `
    -r $Runtime `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true `
    --configfile $nugetConfig `
    -o $publishDir

$dataDir = Join-Path $publishDir "app-data"
$logsDir = Join-Path $dataDir "logs"
$iconsDir = Join-Path $dataDir "icons"

New-Item -ItemType Directory -Path $dataDir -Force | Out-Null
New-Item -ItemType Directory -Path $logsDir -Force | Out-Null
New-Item -ItemType Directory -Path $iconsDir -Force | Out-Null

if (Test-Path $iconPath) {
    Copy-Item -LiteralPath $iconPath -Destination (Join-Path $publishDir "ExplorerTabProfiles.ico") -Force
}

@'
Explorer Tab Profiles - Portable Build

What stays portable here:
- profiles: .\app-data\profiles.json
- app settings: .\app-data\settings.json
- logs: .\app-data\logs\latest.log
- custom icons: .\app-data\icons\

How to use:
1. Run ExplorerTabProfilesApp.exe
2. Keep this whole folder together
3. To move the app to another PC, copy this whole folder
'@ | Set-Content -LiteralPath (Join-Path $publishDir "README-portable.txt") -Encoding UTF8

if (Test-Path $zipPath) {
    Remove-Item -LiteralPath $zipPath -Force
}

Compress-Archive -Path (Join-Path $publishDir "*") -DestinationPath $zipPath

Write-Host "Portable publish ready:"
Write-Host "Folder: $publishDir"
Write-Host "Zip:    $zipPath"

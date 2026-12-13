$ErrorActionPreference = 'Stop'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_NOLOGO = '1'
$taskRepo = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$taskProject = Join-Path $taskRepo 'IVSoftware.OnePage.Portable.Interface\IVSoftware.OnePage.Portable.Interface.csproj'
$taskOutput = Join-Path $PSScriptRoot 'package'
$taskPackage = Join-Path $taskOutput 'IVSoftware.OnePage.Portable.Interface.1.0.0-beta.2.nupkg'
if (Test-Path -LiteralPath $taskPackage) { throw 'An existing beta.2 package will not be overwritten. Inspect the existing artifact first.' }
if ((Get-Content -LiteralPath $taskProject -Raw) -notmatch '<VersionSuffix>beta\.2</VersionSuffix>') { throw 'The source project is not beta.2.' }
if (!(Test-Path -LiteralPath $taskOutput)) { New-Item -ItemType Directory -Path $taskOutput | Out-Null }
# Setting GeneratePackageOnBuild=false makes pack perform its normal build first.
# Release retains the existing external signing-key policy; no key is copied.
$taskMsbuild = 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe'
if (!(Test-Path -LiteralPath $taskMsbuild)) { throw 'Visual Studio full MSBuild is required for the existing PFX signing configuration.' }
& $taskMsbuild $taskProject /t:Pack /p:Configuration=Release /p:NoBuild=false "/p:PackageOutputPath=$taskOutput" `
    /p:GeneratePackageOnBuild=false /p:SignAssembly=true `
    /p:TreatWarningsAsErrors=false /p:WarningsAsErrors= `
    /p:UseSharedCompilation=false /m:1 /nr:false 2>&1 |
    Tee-Object -FilePath (Join-Path $PSScriptRoot 'release-pack.log')
if ($LASTEXITCODE -ne 0) { throw "Release build/pack failed with exit code $LASTEXITCODE; no package inspection or publication follows." }
if (!(Test-Path -LiteralPath $taskPackage)) { throw 'Build/pack returned success but beta.2 is missing.' }
Write-Output "Created $taskPackage. Stopping before publication."

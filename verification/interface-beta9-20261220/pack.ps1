param(
    [ValidateSet('Validation', 'Release')]
    [string] $Stage = 'Validation'
)

$ErrorActionPreference = 'Stop'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$taskRepo = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$taskProject = Join-Path $taskRepo 'IVSoftware.OnePage.Portable.Interface\IVSoftware.OnePage.Portable.Interface.csproj'
$taskMsbuild = 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe'
$taskOutput = Join-Path $taskRepo "artifacts\beta9-readiness\$Stage"
$taskVersion = if ($Stage -eq 'Validation') { '1.0.0-alpha.beta9check.20261220.1' } else { '1.0.0-beta.9' }
$taskPackage = Join-Path $taskOutput "IVSoftware.OnePage.Portable.Interface.$taskVersion.nupkg"

if (!(Test-Path -LiteralPath $taskMsbuild)) { throw 'Existing Release signing requires Visual Studio full MSBuild.' }
if ((Get-Content -LiteralPath $taskProject -Raw) -notmatch '<VersionSuffix>beta\.9</VersionSuffix>') { throw 'The project is not beta.9.' }
if (Test-Path -LiteralPath $taskPackage) { throw 'The package already exists; immutable package contents will not be overwritten.' }
New-Item -ItemType Directory -Path $taskOutput -Force | Out-Null

# Build from verified installed dependencies; preserve the external Release signing policy.
# No feed installation, credentials, Git changes, or publication are performed.
& $taskMsbuild $taskProject /t:Pack /p:Configuration=Release /p:NoBuild=false `
    /p:GeneratePackageOnBuild=false "/p:PackageVersion=$taskVersion" "/p:PackageOutputPath=$taskOutput" `
    /p:TreatWarningsAsErrors=false /p:WarningsAsErrors= /p:UseSharedCompilation=false /m:1 /nr:false `
    /verbosity:minimal 2>&1 | Tee-Object -FilePath (Join-Path $taskOutput 'pack.log')
$taskExit = $LASTEXITCODE
if ($taskExit -ne 0) { throw "Signed Release build/pack failed with exit code $taskExit; no publication follows." }
if (!(Test-Path -LiteralPath $taskPackage)) { throw 'MSBuild succeeded but the expected package is absent.' }
Write-Output "Created $taskPackage. Stopping before publication."

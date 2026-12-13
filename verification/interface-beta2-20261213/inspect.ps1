$ErrorActionPreference = 'Stop'
$taskRepo = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$taskPackage = Join-Path $PSScriptRoot 'package\IVSoftware.OnePage.Portable.Interface.1.0.0-beta.2.nupkg'
$taskExtract = Join-Path $PSScriptRoot 'inspection'
if (Test-Path -LiteralPath $taskExtract) { throw 'Inspection output already exists; preserve and review it rather than overwrite.' }
Add-Type -AssemblyName System.IO.Compression.FileSystem
$taskArchive = [IO.Compression.ZipFile]::OpenRead($taskPackage)
try {
    $taskNuspecEntry = $taskArchive.GetEntry('IVSoftware.OnePage.Portable.Interface.nuspec')
    $taskReader = [IO.StreamReader]::new($taskNuspecEntry.Open())
    try { $taskNuspec = [xml]$taskReader.ReadToEnd() } finally { $taskReader.Dispose() }
    if ($taskNuspec.package.metadata.version -ne '1.0.0-beta.2') { throw 'Incorrect packaged version.' }
    New-Item -ItemType Directory -Path $taskExtract | Out-Null
    $taskDll = Join-Path $taskExtract 'IVSoftware.OnePage.Portable.Interface.dll'
    $taskEntry = $taskArchive.GetEntry('lib/netstandard2.0/IVSoftware.OnePage.Portable.Interface.dll')
    $taskEntryStream = $taskEntry.Open()
    $taskDestination = [IO.File]::Create($taskDll)
    try { $taskEntryStream.CopyTo($taskDestination) }
    finally { $taskDestination.Dispose(); $taskEntryStream.Dispose() }
    $taskReader = [IO.StreamReader]::new($taskArchive.GetEntry('README.md').Open())
    try { $taskReadme = $taskReader.ReadToEnd() } finally { $taskReader.Dispose() }
}
finally { $taskArchive.Dispose() }
$taskChecks = [ordered]@{}
$taskAssembly = [Reflection.Assembly]::LoadFrom($taskDll)
$taskOldName = 'IVSoftware.OnePage.Portable.Interface.Mappable.Attributes.OnePageAttribute'
$taskRootName = 'IVSoftware.OnePage.Portable.Interface.OnePageAttribute'
$taskBase = $taskAssembly.GetType($taskOldName, $false)
$taskGeneric = $taskAssembly.GetType(($taskOldName + '`1'), $false)
$taskChecks['Original non-generic type exists'] = $null -ne $taskBase
$taskChecks['Original generic type exists'] = $null -ne $taskGeneric
$taskChecks['Moved root non-generic type absent'] = $null -eq $taskAssembly.GetType($taskRootName, $false)
$taskChecks['Moved root generic type absent'] = $null -eq $taskAssembly.GetType(($taskRootName + '`1'), $false)
$taskChecks['Generic attribute retains original base identity'] = $taskGeneric.BaseType -eq $taskBase
$taskShield = $taskAssembly.GetType('IVSoftware.OnePage.Portable.Interface.Views.Attributes.OnePageShieldOpacityAttribute', $false)
$taskChecks['Shield opacity attribute retained with original base identity'] = $null -ne $taskShield -and $taskShield.BaseType -eq $taskBase
$taskToken = [Convert]::ToHexString($taskAssembly.GetName().GetPublicKeyToken()).ToLowerInvariant()
$taskChecks['Expected Release public-key token'] = $taskToken -eq 'becf53b24b0b41eb'
$taskChecks['Packaged README identifies beta.2'] = $taskReadme.Contains('Version: `1.0.0-beta.2`')
$taskReleaseDll = Join-Path $taskRepo 'IVSoftware.OnePage.Portable.Interface\bin\Release\netstandard2.0\IVSoftware.OnePage.Portable.Interface.dll'
$taskDllHash = (Get-FileHash -LiteralPath $taskDll -Algorithm SHA256).Hash
$taskChecks['Packaged DLL matches fresh Release output'] = $taskDllHash -eq (Get-FileHash -LiteralPath $taskReleaseDll -Algorithm SHA256).Hash
$taskSource = Join-Path $taskRepo 'IVSoftware.OnePage.Portable.Interface\Mappable\Attributes\OnePageAttribute.cs'
$taskSourceBefore = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'source-before.json') -Raw | ConvertFrom-Json
$taskChecks['Original attribute source unchanged'] = (Get-FileHash -LiteralPath $taskSource -Algorithm SHA256).Hash.ToLowerInvariant() -eq $taskSourceBefore.onepage_attribute_source_sha256

# Reproduce the exact formerly failing helper using the DLL extracted from this package.
# This does not install beta.2, alter consumer references, or touch application data.
$taskAssetsPath = 'D:\Codex\IVSoftware\OnePage (Prisma)\IVSoftware.OnePage.Portable.Demo\IVSoftware.OnePage.Portable.Demo\obj\project.assets.json'
$taskAssets = Get-Content -LiteralPath $taskAssetsPath -Raw | ConvertFrom-Json
$taskTarget = @($taskAssets.targets.PSObject.Properties)[0].Value
foreach ($lib in $taskTarget.PSObject.Properties) {
    if ($lib.Value.type -ne 'package' -or $lib.Name -like 'IVSoftware.OnePage.Portable.Interface/*') { continue }
    $taskPackagePath = Join-Path 'C:\Users\tgreg\.nuget\packages' $taskAssets.libraries.($lib.Name).path
    foreach ($asset in $lib.Value.compile.PSObject.Properties) {
        if ($asset.Name.EndsWith('.dll')) { [void][Reflection.Assembly]::LoadFrom((Join-Path $taskPackagePath $asset.Name)) }
    }
}
$taskRuntimeError = $null
try {
    $taskResolvedType = [IVSoftware.OnePage.Portable.Mappable.PortableFrameworkExtensions]::GetOnePageTypeFromAttribute([string])
    $taskChecks['Published Mappable beta.3 Type overload executes'] = $null -eq $taskResolvedType
    $taskResolvedEnum = [IVSoftware.OnePage.Portable.Mappable.PortableFrameworkExtensions]::GetOnePageTypeFromAttribute([DayOfWeek]::Monday)
    $taskChecks['Published Mappable beta.3 Enum overload executes'] = $null -eq $taskResolvedEnum
}
catch { $taskRuntimeError = $_.Exception.ToString(); $taskChecks['Published Mappable beta.3 helper executes'] = $false }
$taskResult = [ordered]@{
    machine = $env:COMPUTERNAME
    verifiedUtc = [DateTime]::UtcNow.ToString('o')
    package = $taskPackage
    version = $taskNuspec.package.metadata.version
    releaseNotes = $taskNuspec.package.metadata.releaseNotes
    packageSha256 = (Get-FileHash -LiteralPath $taskPackage -Algorithm SHA256).Hash
    packagedDllSha256 = $taskDllHash
    assemblyIdentity = $taskAssembly.FullName
    publicKeyToken = $taskToken
    originalTypeNames = @($taskBase.FullName, $taskGeneric.FullName)
    checks = $taskChecks
    runtimeError = $taskRuntimeError
    passed = !(@($taskChecks.Values) -contains $false)
    publication = 'Not published; no upload or feed installation performed.'
}
$taskResult | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $PSScriptRoot 'verification.json')
$taskResult | ConvertTo-Json -Depth 6
if (!$taskResult.passed) { throw 'Packaged-type or compatibility inspection failed. Preserve this artifact; do not publish.' }

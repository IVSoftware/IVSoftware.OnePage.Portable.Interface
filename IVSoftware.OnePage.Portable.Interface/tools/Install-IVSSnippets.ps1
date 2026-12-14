#requires -Version 5.1
<#
.SYNOPSIS
Installs IVSoftware snippets from locally restored NuGet packages into Visual Studio.
.DESCRIPTION
Reads .snippet XML from the newest restored version of each package. Only entries
whose Author identifies IVSoftware or IVS are installed. Bundles are split into
individual snippets, and conflicting shortcuts are reported instead of chosen silently.
No restore, download, build, registry change or execution-policy change is performed.
.PARAMETER PackagesPath
Optional global-packages folders. Defaults to NUGET_PACKAGES, dotnet's configured
global-packages folder, or the standard user-profile location when dotnet is absent.
.PARAMETER DocumentsPath
Optional Documents folder, primarily for redirected profiles and verification.
.PARAMETER VisualStudioVersion
Optional Documents folder suffixes, such as '18' or '2022'. Defaults to all existing
Visual Studio folders containing a Code Snippets directory.
.PARAMETER Force
Replaces differing destination files after saving a uniquely named .bak copy.
Without Force, existing differing files are preserved and reported.
.EXAMPLE
& .\Install-IVSSnippets.ps1 -WhatIf
.EXAMPLE
& .\Install-IVSSnippets.ps1 -VisualStudioVersion 18
.EXAMPLE
& .\Install-IVSSnippets.ps1 -VisualStudioVersion 18 -Force
#>
[CmdletBinding(SupportsShouldProcess = $true)]
param(
    [string[]] $PackagesPath,
    [string] $DocumentsPath = [Environment]::GetFolderPath('MyDocuments'),
    [string[]] $VisualStudioVersion,
    [switch] $Force
)

$ErrorActionPreference = 'Stop'

function Compare-PackageVersion([string] $Left, [string] $Right) {
    # NuGet core versions are numeric; prerelease identifiers use SemVer ordering.
    $pattern = '^(\d+(?:\.\d+){0,3})(?:-([0-9A-Za-z.-]+))?(?:\+[0-9A-Za-z.-]+)?$'
    $leftMatch = [regex]::Match($Left, $pattern)
    $rightMatch = [regex]::Match($Right, $pattern)
    if (!$leftMatch.Success -or !$rightMatch.Success) { throw 'Invalid NuGet version.' }
    $leftParts = @($leftMatch.Groups[1].Value.Split('.'))
    $rightParts = @($rightMatch.Groups[1].Value.Split('.'))
    while ($leftParts.Count -lt 4) { $leftParts += '0' }
    while ($rightParts.Count -lt 4) { $rightParts += '0' }
    $core = ([version]($leftParts -join '.')).CompareTo([version]($rightParts -join '.'))
    if ($core -ne 0) { return [Math]::Sign($core) }
    $leftPre = $leftMatch.Groups[2].Value
    $rightPre = $rightMatch.Groups[2].Value
    if (!$leftPre -and !$rightPre) { return 0 }
    if (!$leftPre) { return 1 }
    if (!$rightPre) { return -1 }
    $leftIds = $leftPre.Split('.')
    $rightIds = $rightPre.Split('.')
    for ($index = 0; $index -lt [Math]::Min($leftIds.Count, $rightIds.Count); $index++) {
        $leftId = $leftIds[$index]
        $rightId = $rightIds[$index]
        $leftNumeric = $leftId -match '^\d+$'
        $rightNumeric = $rightId -match '^\d+$'
        if ($leftNumeric -and $rightNumeric) {
            $leftId = $leftId.TrimStart('0'); $rightId = $rightId.TrimStart('0')
            if ($leftId.Length -ne $rightId.Length) { return [Math]::Sign($leftId.Length - $rightId.Length) }
        }
        elseif ($leftNumeric -ne $rightNumeric) {
            if ($leftNumeric) { return -1 } else { return 1 }
        }
        $comparison = [string]::Compare($leftId, $rightId, [StringComparison]::OrdinalIgnoreCase)
        if ($comparison -ne 0) { return [Math]::Sign($comparison) }
    }
    return [Math]::Sign($leftIds.Count - $rightIds.Count)
}

function Get-SnippetHash([string] $Text) {
    $algorithm = [Security.Cryptography.SHA256]::Create()
    try { return [BitConverter]::ToString($algorithm.ComputeHash([Text.Encoding]::UTF8.GetBytes($Text))).Replace('-', '') }
    finally { $algorithm.Dispose() }
}

function Find-ExistingShortcut([string] $Folder, [string] $Target, [string] $Shortcut, [string] $Language) {
    if (!(Test-Path -LiteralPath $Folder -PathType Container)) { return }
    foreach ($file in Get-ChildItem -LiteralPath $Folder -Recurse -File -Filter '*.snippet') {
        if ($file.FullName -eq $Target) { continue }
        $reader = $null
        try {
            $settings = New-Object Xml.XmlReaderSettings
            $settings.DtdProcessing = [Xml.DtdProcessing]::Prohibit
            $settings.XmlResolver = $null
            $reader = [Xml.XmlReader]::Create($file.FullName, $settings)
            $document = New-Object Xml.XmlDocument
            $document.XmlResolver = $null
            $document.Load($reader)
            $namespaces = New-Object Xml.XmlNamespaceManager($document.NameTable)
            $namespaces.AddNamespace('s', 'http://schemas.microsoft.com/VisualStudio/2005/CodeSnippet')
            foreach ($entry in $document.SelectNodes('/s:CodeSnippets/s:CodeSnippet', $namespaces)) {
                $shortcutNode = $entry.SelectSingleNode('s:Header/s:Shortcut', $namespaces)
                $codeNode = $entry.SelectSingleNode('s:Snippet/s:Code', $namespaces)
                if ($shortcutNode -and $codeNode -and $shortcutNode.InnerText.Trim() -eq $Shortcut -and $codeNode.GetAttribute('Language') -eq $Language) {
                    return $file.FullName
                }
            }
        }
        catch { Write-Verbose "Cannot inspect existing snippet: $($file.FullName)" }
        finally { if ($reader) { $reader.Dispose() } }
    }
}

if (!$PackagesPath) {
    if ($env:NUGET_PACKAGES) { $PackagesPath = @($env:NUGET_PACKAGES) }
    elseif (Get-Command dotnet -ErrorAction SilentlyContinue) {
        $output = @(& dotnet nuget locals global-packages --list --force-english-output 2>&1)
        if ($LASTEXITCODE -ne 0) { throw 'Cannot locate NuGet packages. Supply -PackagesPath explicitly.' }
        $location = @($output | ForEach-Object { if ("$_" -match '^global-packages:\s*(.+)$') { $Matches[1].Trim() } })
        if ($location.Count -ne 1) { throw 'Cannot parse the NuGet package location. Supply -PackagesPath explicitly.' }
        $PackagesPath = $location
    }
    else { $PackagesPath = @(Join-Path ([Environment]::GetFolderPath('UserProfile')) '.nuget\packages') }
}

# Scan all package IDs, including packages whose names do not begin with IVSoftware.
$newest = @{}
foreach ($root in $PackagesPath) {
    if (!(Test-Path -LiteralPath $root -PathType Container)) { throw "Package folder not found: $root" }
    foreach ($package in Get-ChildItem -LiteralPath $root -Directory) {
        foreach ($version in Get-ChildItem -LiteralPath $package.FullName -Directory) {
            # NuGet writes this marker only after extraction completes.
            if (!(Test-Path -LiteralPath (Join-Path $version.FullName '.nupkg.metadata') -PathType Leaf)) { continue }
            if ($version.Name -notmatch '^\d+(?:\.\d+){0,3}(?:-[0-9A-Za-z.-]+)?(?:\+[0-9A-Za-z.-]+)?$') { continue }
            $key = $package.Name.ToLowerInvariant()
            if (!$newest.ContainsKey($key)) { $newest[$key] = @($version) }
            else {
                $comparison = Compare-PackageVersion $version.Name $newest[$key][0].Name
                if ($comparison -gt 0) { $newest[$key] = @($version) }
                elseif ($comparison -eq 0) { $newest[$key] += $version }
            }
        }
    }
}

$candidates = @()
foreach ($key in @($newest.Keys | Sort-Object)) {
    foreach ($version in $newest[$key]) {
        foreach ($file in Get-ChildItem -LiteralPath $version.FullName -Recurse -File -Filter '*.snippet') {
            $reader = $null
            try {
                $settings = New-Object Xml.XmlReaderSettings
                $settings.DtdProcessing = [Xml.DtdProcessing]::Prohibit
                $settings.XmlResolver = $null
                $reader = [Xml.XmlReader]::Create($file.FullName, $settings)
                $document = New-Object Xml.XmlDocument
                $document.XmlResolver = $null
                $document.Load($reader)
            }
            catch { Write-Warning "Skipping invalid snippet XML: $($file.FullName). $($_.Exception.Message)"; continue }
            finally { if ($reader) { $reader.Dispose() } }
            $namespaces = New-Object Xml.XmlNamespaceManager($document.NameTable)
            $namespaces.AddNamespace('s', 'http://schemas.microsoft.com/VisualStudio/2005/CodeSnippet')
            foreach ($entry in $document.SelectNodes('/s:CodeSnippets/s:CodeSnippet', $namespaces)) {
                $author = $entry.SelectSingleNode('s:Header/s:Author', $namespaces)
                if (!$author -or $author.InnerText -notmatch '(?i)\b(?:IVSoftware|IVS)\b') { continue }
                $shortcutNode = $entry.SelectSingleNode('s:Header/s:Shortcut', $namespaces)
                $codeNode = $entry.SelectSingleNode('s:Snippet/s:Code', $namespaces)
                if (!$shortcutNode -or !$codeNode) { Write-Warning "Skipping entry without shortcut/code: $($file.FullName)"; continue }
                $shortcut = $shortcutNode.InnerText.Trim()
                if ($shortcut -notmatch '^[A-Za-z0-9_][A-Za-z0-9_.-]*$') { Write-Warning "Skipping unsafe shortcut '$shortcut' in $($file.FullName)"; continue }
                $language = $codeNode.GetAttribute('Language')
                $single = New-Object Xml.XmlDocument
                $container = $single.CreateElement('CodeSnippets', 'http://schemas.microsoft.com/VisualStudio/2005/CodeSnippet')
                $null = $single.AppendChild($container)
                $null = $container.AppendChild($single.ImportNode($entry, $true))
                $xml = '<?xml version="1.0" encoding="utf-8"?>' + "`r`n" + $single.OuterXml + "`r`n"
                $candidates += [pscustomobject]@{
                    Key = "$language/$shortcut".ToLowerInvariant(); Shortcut = $shortcut
                    Language = $language; Package = "$key/$($version.Name)"; Source = $file.FullName
                    Xml = $xml; Hash = Get-SnippetHash $xml
                }
            }
        }
    }
}

$snippets = @()
foreach ($group in @($candidates | Group-Object Key)) {
    $hashes = @($group.Group.Hash | Select-Object -Unique)
    if ($hashes.Count -gt 1) {
        Write-Warning "Conflicting definitions for '$($group.Name)'; preserved destinations. Sources: $($group.Group.Source -join ', ')"
        continue
    }
    $snippets += $group.Group[0]
}
if (!$snippets.Count) { Write-Warning 'No unambiguous IVSoftware snippets found in the newest restored package versions.'; return }

if (!$DocumentsPath -or !(Test-Path -LiteralPath $DocumentsPath -PathType Container)) { throw 'Documents folder unavailable. Supply -DocumentsPath.' }
$studios = @(Get-ChildItem -LiteralPath $DocumentsPath -Directory | Where-Object {
    $_.Name -like 'Visual Studio *' -and
    (!$VisualStudioVersion -or $VisualStudioVersion -contains $_.Name.Substring('Visual Studio '.Length)) -and
    (Test-Path -LiteralPath (Join-Path $_.FullName 'Code Snippets') -PathType Container)
})
if (!$studios.Count) { Write-Warning 'No matching Visual Studio snippet folders found. Supply -DocumentsPath and/or -VisualStudioVersion.'; return }

$languageFolders = @{
    CSharp = 'Visual C#\My Code Snippets'; VB = 'Visual Basic\My Code Snippets'
    CPP = 'Visual C++\My Code Snippets'; XML = 'XML\My XML Snippets'
    JavaScript = 'JavaScript\My Code Snippets'; TypeScript = 'TypeScript\My Code Snippets'
    HTML = 'Visual Web Developer\My HTML Snippets'; XAML = 'XAML\My XAML Snippets'
}
foreach ($studio in $studios) {
    foreach ($snippet in $snippets) {
        if (!$languageFolders.ContainsKey($snippet.Language)) { Write-Warning "Unsupported language '$($snippet.Language)' in $($snippet.Source); skipped."; continue }
        $folder = Join-Path (Join-Path $studio.FullName 'Code Snippets') $languageFolders[$snippet.Language]
        $target = Join-Path $folder ("IVS-{0}-{1}.snippet" -f $snippet.Language, $snippet.Shortcut)
        $status = 'Installed'
        $existing = Test-Path -LiteralPath $target -PathType Leaf
        $otherFile = Find-ExistingShortcut $folder $target $snippet.Shortcut $snippet.Language
        if ($otherFile) { $status = 'ExistingShortcut'; Write-Warning "Shortcut '$($snippet.Shortcut)' already exists in $otherFile; resolve it manually before installing another definition." }
        elseif ($existing -and [IO.File]::ReadAllText($target) -ceq $snippet.Xml) { $status = 'Unchanged' }
        elseif ($existing -and !$Force) { $status = 'Preserved'; Write-Warning "Existing file differs; use -Force to back up and replace: $target" }
        elseif ($PSCmdlet.ShouldProcess($target, "Install '$($snippet.Shortcut)' from $($snippet.Package)")) {
            $null = New-Item -ItemType Directory -Path $folder -Force
            if ($existing) {
                $backup = $target + '.' + [Guid]::NewGuid().ToString('N') + '.bak'
                Copy-Item -LiteralPath $target -Destination $backup
            }
            [IO.File]::WriteAllText($target, $snippet.Xml, (New-Object Text.UTF8Encoding($false)))
        }
        else { $status = 'NotCopied' }
        [pscustomobject]@{ Shortcut = $snippet.Shortcut; Package = $snippet.Package; Source = $snippet.Source; VisualStudio = $studio.Name; Status = $status; Destination = $target }
    }
}

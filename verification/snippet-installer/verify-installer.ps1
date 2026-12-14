#requires -Version 5.1
# Synthetic folders only. No writes to installed packages or real Visual Studio folders.
[CmdletBinding()]
param([string] $InstallerPath = (Join-Path $PSScriptRoot '../../IVSoftware.OnePage.Portable.Interface/tools/Install-IVSSnippets.ps1'))
$ErrorActionPreference = 'Stop'
$taskFixture = Join-Path $PSScriptRoot ('test-output/' + [Guid]::NewGuid().ToString('N'))
$taskPackages = Join-Path $taskFixture 'packages'
$taskDocuments = Join-Path $taskFixture 'redirected-documents'
$null = New-Item -ItemType Directory -Path $taskPackages -Force
foreach ($taskStudio in @('18', '2022')) {
    $null = New-Item -ItemType Directory -Path (Join-Path $taskDocuments "Visual Studio $taskStudio/Code Snippets") -Force
}
function Assert-Task([bool] $Condition, [string] $Message) {
    if (!$Condition) { throw $Message }
}
function Add-TaskPackage([string] $Id, [string] $Version, [string[]] $Entries) {
    $folder = Join-Path $taskPackages "$Id/$Version/snippets"
    $null = New-Item -ItemType Directory -Path $folder -Force
    [IO.File]::WriteAllText((Join-Path (Split-Path $folder) '.nupkg.metadata'), '{}')
    if ($Entries.Count) {
        $xml = '<CodeSnippets xmlns="http://schemas.microsoft.com/VisualStudio/2005/CodeSnippet">' + ($Entries -join '') + '</CodeSnippets>'
        [IO.File]::WriteAllText((Join-Path $folder 'bundle.snippet'), $xml)
    }
}
function New-TaskEntry([string] $Shortcut, [string] $Code = 'current', [string] $Author = 'IVSoftware,LLC', [string] $Language = 'CSharp') {
    return "<CodeSnippet Format=`"1.0.0`"><Header><Title>$Shortcut</Title><Author>$Author</Author><Shortcut>$Shortcut</Shortcut></Header><Snippet><Code Language=`"$Language`"><![CDATA[$Code]]></Code></Snippet></CodeSnippet>"
}
Add-TaskPackage 'arbitrary.package.name' '1.0.0' @((New-TaskEntry 'opdemo' 'old'))
Add-TaskPackage 'arbitrary.package.name' '1.1.0-beta.1' @((New-TaskEntry 'opdemo' 'newest'), (New-TaskEntry 'foreign' 'foreign' 'Someone Else'))
Add-TaskPackage 'numeric.precedence' '1.0.0-beta.2' @((New-TaskEntry 'numeric' 'two'))
Add-TaskPackage 'numeric.precedence' '1.0.0-beta.10' @((New-TaskEntry 'numeric' 'ten'))
Add-TaskPackage 'stable.precedence' '1.0.0-beta.99' @((New-TaskEntry 'stable' 'prerelease'))
Add-TaskPackage 'stable.precedence' '1.0.0' @((New-TaskEntry 'stable' 'stable'))
Add-TaskPackage 'retired.package' '1.0.0' @((New-TaskEntry 'retired'))
Add-TaskPackage 'retired.package' '2.0.0' @()
Add-TaskPackage 'identical.a' '1.0.0' @((New-TaskEntry 'duplicate'))
Add-TaskPackage 'identical.b' '1.0.0' @((New-TaskEntry 'duplicate'))
Add-TaskPackage 'conflict.a' '1.0.0' @((New-TaskEntry 'conflict' 'a'))
Add-TaskPackage 'conflict.b' '1.0.0' @((New-TaskEntry 'conflict' 'b'))
Add-TaskPackage 'other.language' '1.0.0' @((New-TaskEntry 'vbprobe' 'vb' 'IVS' 'VB'))
Add-TaskPackage 'unsafe.shortcut' '1.0.0' @((New-TaskEntry '../escape'))
Add-TaskPackage 'external.xml' '1.0.0' @()
[IO.File]::WriteAllText((Join-Path $taskPackages 'external.xml/1.0.0/snippets/hostile.snippet'), '<!DOCTYPE x [<!ENTITY external SYSTEM "file:///nonexistent">]><CodeSnippets>&external;</CodeSnippets>')

$taskArguments = @{ PackagesPath = $taskPackages; DocumentsPath = $taskDocuments; VisualStudioVersion = @('18'); WarningAction = 'SilentlyContinue' }
$taskPreview = @(& $InstallerPath @taskArguments -WhatIf)
Assert-Task (@($taskPreview | Where-Object { $_.Status -ne 'NotCopied' }).Count -eq 0) 'Preview returned unexpected status.'
Assert-Task (@(Get-ChildItem -LiteralPath $taskDocuments -Recurse -File).Count -eq 0) 'WhatIf wrote files.'
$taskInstalled = @(& $InstallerPath @taskArguments)
Assert-Task ($taskInstalled.Count -eq 5) 'Expected five unique safe IVS shortcuts.'
Assert-Task (@($taskInstalled | Where-Object { $_.Status -ne 'Installed' }).Count -eq 0) 'Installation did not complete.'
Assert-Task (@(Get-ChildItem -LiteralPath (Join-Path $taskDocuments 'Visual Studio 2022') -Recurse -File).Count -eq 0) 'Version filter wrote to another Visual Studio version.'
foreach ($taskExpectation in @(@('opdemo','newest'), @('numeric','ten'), @('stable','stable'))) {
    $record = $taskInstalled | Where-Object { $_.Shortcut -eq $taskExpectation[0] }
    [xml]$xml = [IO.File]::ReadAllText($record.Destination)
    Assert-Task ($xml.CodeSnippets.CodeSnippet.Snippet.Code.InnerText -ceq $taskExpectation[1]) 'NuGet version ordering failed.'
    Assert-Task (@($xml.CodeSnippets.CodeSnippet).Count -eq 1) 'Bundle was not split.'
}
$taskUnchanged = @(& $InstallerPath @taskArguments)
Assert-Task (@($taskUnchanged | Where-Object { $_.Status -ne 'Unchanged' }).Count -eq 0) 'Repeated install changed files.'
$taskTarget = ($taskInstalled | Where-Object { $_.Shortcut -eq 'opdemo' }).Destination
[IO.File]::WriteAllText($taskTarget, 'personal edits')
$taskPreserved = @(& $InstallerPath @taskArguments)
Assert-Task (($taskPreserved | Where-Object { $_.Shortcut -eq 'opdemo' }).Status -eq 'Preserved') 'Existing file was not preserved.'
Assert-Task ([IO.File]::ReadAllText($taskTarget) -ceq 'personal edits') 'Existing file was overwritten without Force.'
$taskForced = @(& $InstallerPath @taskArguments -Force)
$taskBackups = @(Get-ChildItem -LiteralPath (Split-Path $taskTarget) -File -Filter '*.bak')
Assert-Task ($taskBackups.Count -eq 1) 'Expected one backup.'
Assert-Task ([IO.File]::ReadAllText($taskBackups[0].FullName) -ceq 'personal edits') 'Backup did not preserve original content.'
$taskAllVersions = @(& $InstallerPath -PackagesPath $taskPackages -DocumentsPath $taskDocuments -WarningAction SilentlyContinue)
Assert-Task ($taskAllVersions.Count -eq 10) 'All-version discovery failed.'
$taskPersonal = Join-Path (Join-Path $taskDocuments 'Visual Studio 18/Code Snippets/Visual C#/My Code Snippets') 'personal-bundle.snippet'
[IO.File]::WriteAllText($taskPersonal, '<CodeSnippets xmlns="http://schemas.microsoft.com/VisualStudio/2005/CodeSnippet">' + (New-TaskEntry 'opdemo' 'personal definition' 'Personal') + '</CodeSnippets>')
$taskCollision = @(& $InstallerPath @taskArguments -Force)
Assert-Task (($taskCollision | Where-Object { $_.Shortcut -eq 'opdemo' }).Status -eq 'ExistingShortcut') 'A personal shortcut collision was not reported.'
Assert-Task ([IO.File]::ReadAllText($taskPersonal).Contains('personal definition')) 'A personal bundle was overwritten.'
"Passed: discovery across package IDs, newest/stable/prerelease ordering, bundle splitting, author filtering, source collisions, unsafe shortcut/XML rejection, redirected Documents, Visual Studio selection, WhatIf, idempotence, overwrite protection and Force backups."
"Synthetic evidence: $taskFixture"

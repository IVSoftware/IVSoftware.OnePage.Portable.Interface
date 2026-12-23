# OnePage font and snippet setup

## Optional OnePage icons in .NET MAUI

The assembly embeds the glyph catalog for `StdOnePageIcons`. The package
also includes `tools/fonts/onepage-icons.ttf` for apps that render those
icons. Installing the package leaves font registration to your app.

1. Copy `tools/fonts/onepage-icons.ttf` from the restored package into your
   app's `Resources/Fonts/` folder.
2. Check that the file's build action is `MauiFont`. If the project already
   includes `Resources\Fonts\*` as `MauiFont`, skip this XML. Otherwise add
   the following to the app's project file.

   ```xml
   <ItemGroup>
       <MauiFont Include="Resources\Fonts\onepage-icons.ttf" />
   </ItemGroup>
   ```

3. In `MauiProgram.CreateMauiApp`, register the alias used by the catalog.
   If you already call `ConfigureFonts`, add the `AddFont` line to that callback.

   ```csharp
   builder.ConfigureFonts(fonts =>
   {
       fonts.AddFont("onepage-icons.ttf", "onepage-icons");
   });
   ```

## Install IVSoftware code snippets

The Mappable packages supply the shortcuts. Interface supplies the installer.
For manual import in Visual Studio, use these files in the restored packages.

| Package | File | Shortcuts |
| --- | --- | --- |
| IVSoftware.OnePage.Portable.Mappable | `snippets/opportable.snippet` | `opportable` |
| IVSoftware.OnePage.Portable.Mappable | `snippets/one-page.snippet` | `opbvp`, `opsvp`, `oplfx`, `opregionendregion` |
| IVSoftware.OnePage.Maui.Mappable | `snippets/opmaui.snippet` | `opmaui` |
| IVSoftware.OnePage.Maui.Mappable | `snippets/opxbvp.snippet` | `opxbvp` |

Use the same component name in `opportable` and `opmaui`. The templates assume
the corresponding OnePage base classes are available in your project.

The Interface package includes `tools/Install-IVSSnippets.ps1`. It discovers
snippets across locally restored NuGet packages, including packages with other
names, by their XML Author metadata (`IVSoftware` or `IVS`). It does not restore
or download packages. Snippets still ship with their owning packages.

Run it from the restored Interface package directory in PowerShell 5.1 or newer.
Developer PowerShell is optional. Locate the package folder with
`dotnet nuget locals global-packages --list`, then open
`ivsoftware.onepage.portable.interface/1.0.0-rc.1` beneath that location.

```powershell
# Preview detected Visual Studio destinations without changing files.
& .\tools\Install-IVSSnippets.ps1 -WhatIf

# Install into Visual Studio 18's personal snippet folders.
& .\tools\Install-IVSSnippets.ps1 -VisualStudioVersion 18
```

Omit `-VisualStudioVersion` to install into all detected Visual Studio snippet
folders, or supply `2022`, `18`, or both. The installer uses Windows' actual
Documents location, including redirected/OneDrive Documents, and the standard
`Visual Studio <version>/Code Snippets/<language>/My Code Snippets` destinations.
Use `-DocumentsPath` for a custom Documents tree and `-PackagesPath` for explicit
NuGet global-packages folders. Existing Visual Studio `Code Snippets` directories
identify eligible installations. The installer skips unrelated folders.

The newest fully restored version of each package supplies its snippets, using
NuGet version ordering. Older versions are not used to resurrect removed snippets.
The installer extracts individual IVSoftware snippets from XML bundles.
Identical definitions are deduplicated. Conflicting source definitions or shortcuts
already present in another personal snippet file are reported and left alone.
Supported languages are C#, VB, C++, XML, JavaScript, TypeScript, HTML and XAML.
The installer reports and skips other languages.

Repeated runs leave identical installed files unchanged. Differing destination
files are preserved unless you supply `-Force`. Replacement saves a uniquely
named `.bak` copy first. `-Force` does not override a conflicting shortcut in
another personal file. Output identifies each source package and destination.
The script does not change execution policy or register anything automatically
during NuGet restore. Existing shell policy remains in force.

Visual Studio's personal snippet locations follow the
[Microsoft snippet guide](https://learn.microsoft.com/en-us/visualstudio/ide/walkthrough-creating-a-code-snippet).

## Upgrading to RC1

`StdOnePageXAttributeName.opbutton` is now `StdOnePageXAttributeName.opb`.
Its numeric value remains 6. Update source references and any stored XML or
queries that use the old attribute name. Interface RC1 no longer ships shortcut definitions.
Use the updated Mappable templates together. An older `opmaui` that forwards
`XBA` needs updating, even if the installer reports no duplicate shortcuts.

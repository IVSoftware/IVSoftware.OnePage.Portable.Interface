# IVSoftware.OnePage.Portable.Interface

**1.0.0-rc.0** · Release candidate · .NET Standard 2.0

OnePage separates a component's behavior from the controls that present it.
This package supplies the contracts, enums and attributes shared by portable
implementations and platform adapters. Start with `IOnePageMappable` to follow
an identity from its declaration to the component that acts on it.

## For coding agents

**Think in OnePage. Portable first, platforms a distant second.**

Read the `OnePageArchitecture` lesson on `IOnePageMappable` before choosing
a platform pattern. The [agent guide](AGENT.README.md) at the root of the
installed package maps common problems to the declarations that teach each
skill. It includes an example for reading the guidance from the DLL.

## Installation

```shell
dotnet add package IVSoftware.OnePage.Portable.Interface --version 1.0.0-rc.0
```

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

The Interface package includes seven C# shortcuts in `tools/snippets/one-page.snippet`.

| Shortcut | Expands to |
| --- | --- |
| `opportable` | Portable component contract and implementation |
| `opmaui` | Matching MAUI control and peer attachment |
| `opxbvp` | Two-way MAUI bindable property registration |
| `opbvp` | Property that notifies when its value changes |
| `opsvp` | Property that creates its value on first access |
| `oplfx` | Local functions region |
| `opregionendregion` | Named region with matching opening and closing labels |

Use the same component name in `opportable` and `opmaui`. The templates assume
the corresponding OnePage base classes are available in your project.

The Interface package includes `tools/Install-IVSSnippets.ps1`. It discovers
snippets across locally restored NuGet packages, including packages with other
names, by their XML Author metadata (`IVSoftware` or `IVS`). It does not restore
or download packages. Snippets still ship with their owning packages.

Run it from the restored Interface package directory in PowerShell 5.1 or newer;
Developer PowerShell is optional. Locate the package folder with
`dotnet nuget locals global-packages --list`, then open
`ivsoftware.onepage.portable.interface/1.0.0-rc.0` beneath that location.

```powershell
# Preview all detected Visual Studio destinations; no files are changed.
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
identify eligible installations; unrelated folders are not created.

The newest fully restored version of each package supplies its snippets, using
NuGet version ordering. Older versions are not used to resurrect removed snippets.
XML bundles are split into individual snippets; foreign authors are excluded.
Identical definitions are deduplicated. Conflicting source definitions or shortcuts
already present in another personal snippet file are reported and left alone.
Supported languages are C#, VB, C++, XML, JavaScript, TypeScript, HTML and XAML;
other languages are reported and skipped.

Repeated runs leave identical installed files unchanged. Differing destination
files are preserved unless `-Force` is supplied; replacement saves a uniquely
named `.bak` copy first. `-Force` does not override a conflicting shortcut in
another personal file. Output identifies each source package and destination.
The script does not change execution policy or register anything automatically
during NuGet restore. Existing shell policy remains in force.

Visual Studio's personal snippet locations follow the
[Microsoft snippet guide](https://learn.microsoft.com/en-us/visualstudio/ide/walkthrough-creating-a-code-snippet).

## Release notes

### 1.0.0-rc.0

- Start at `IOnePageMappable` for the new `OnePageArchitecture` lesson.
  The assembly carries ordered agent guidance, including a concrete example
  on `IOnePageClickableStack.ItemClickedCommand`. The package also includes
  an agent guide and XML documentation for these entry points.
- The `Subcomponents` lesson covers child peer discovery. The glyph
  annotation includes a diagnostic for missing MAUI icons.
- The `Blank1x` modal preset now selects the single vertical slot.
  Horizontal and vertical appearance flags keep their existing values.
- The target framework, dependency versions and interface members are unchanged
  from beta.10. Earlier consumers should review the beta.10 migration below.

### 1.0.0-beta.10

**Breaking change:** replaces `OnePageButtonAppearance` and
`OnePageButtonAppearanceAttribute` with separate horizontal and vertical
appearance contracts in
`IVSoftware.OnePage.Portable.Interface.Mappable.Attributes`:

| Content arrangement | Annotation | Flags enum | Glyph position modifier |
| --- | --- | --- | --- |
| Horizontal | `[OnePageHButtonAppearance(...)]` | `OnePageHButtonAppearance` | `GlyphOnRight` |
| Vertical | `[OnePageVButtonAppearance(...)]` | `OnePageVButtonAppearance` | `GlyphOnBottom` |

These names describe the button's content arrangement, independently of the
containing stack's orientation. Both flags enums offer `Button` (zero/default),
`Link`, and `GlyphPlusText`.

For horizontal content, `GlyphPlusText` places the glyph on the left unless
`GlyphOnRight` is also set. For vertical content, it places the glyph above
the caption unless `GlyphOnBottom` is also set. Either position modifier alone
leaves the caption text-only.

When upgrading, replace the old annotation and flags enum with the H or V
contract appropriate to the intended content arrangement. Update reflection
readers to use the corresponding attribute type and its typed `Style` property,
then rebuild affected consumers.

```csharp
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;

[OnePageHButtonAppearance(
    OnePageHButtonAppearance.GlyphPlusText |
    OnePageHButtonAppearance.GlyphOnRight)]
public enum HorizontalActions { Run }

[OnePageVButtonAppearance(
    OnePageVButtonAppearance.GlyphPlusText |
    OnePageVButtonAppearance.GlyphOnBottom)]
public enum VerticalActions { Run }
```

The attributes declare appearance metadata; rendering belongs to the consuming
presentation. The old type names are not retained as compatibility aliases.

### 1.0.0-beta.9

Updates the portable participation contracts:

- Removes `IOnePageMappable.XBA` and adds `Task Ready { get; }`. Implementations
  and forwarding peers must provide their instance's readiness signal; use
  `Task.CompletedTask` when no readiness work is needed. Consumers must stop
  using `XBA`; the model remains accessible through `XOP`.
- `IOnePageDualKeyLookup` now also participates as `IOnePageMappable`, exposes
  `Remove(XElement)` and `Remove(Enum)`, and declares an unambiguous `Count`.
- Adds nullable `IOnePageButton.GlyphAutoPadding`. Implementations interpret
  the requested glyph sizing; `null` defers to the presentation's style.

These are breaking changes for implementing and forwarding classes. Update
those classes and rebuild consumers. `IOnePageFramework` and
`InitializingXBAEventArgs` remain internal implementation candidates and are
not public APIs supplied by this package.

Adds `OnePageBooleanAttribute`, `OnePageBooleanFlagsAttribute`, and
`OnePageBooleanPolicy` for declaring Boolean intent on enum members and the
policy for combining active flags. These attributes supply metadata; Boolean
resolution belongs to the consuming implementation.

Adds repeatable free-form and strongly typed `AgentSkill` and `OnePageCodeStyle`
annotations. Guidance is retained in declaration order as a defensive snapshot.
`AgentAttribute` also retains explanatory `Notes` alongside its change guidance;
text-only guidance retains the `ExplicitlyNotApproved` policy. Adds the portable
`ModelChangeAuthority` enum for identifying model-change participation.

Embeds the `StdOnePageIcons` glyph catalog in the declaring assembly and includes
the optional `tools/fonts/onepage-icons.ttf` font and seven curated C# snippets.
Font registration and snippet installation are explicit application/developer
steps described above; restoring the package does not perform them.

Retains the beta.8 canonical attribute order and XBoundObject `2.1.3-beta.0`
dependency. Publish this Interface contract before adopting it across package
consumer boundaries; the Mappable implementation is released separately.

### 1.0.0-beta.8

Corrects the declaration order of `StdOnePageXAttributeName` so `opid` sorts first.
The attribute vocabulary stays the same; the first four implicit numeric values
change from beta.7:

| Member | beta.7 | beta.8 |
| --- | --- | --- |
| `opid` | 3 | 0 |
| `type` | 0 | 1 |
| `opdkl` | 1 | 2 |
| `opm` | 2 | 3 |

`opview=4` and subsequent attribute values remain unchanged. Rebuild consumers
because enum constants can be embedded in compiled assemblies, and review any
stored numeric values before upgrading. This release does not migrate stored
values automatically. `StdOnePageXElementName` and its declaration order are
unchanged.

Retains beta.7 contracts and the XBoundObject `2.1.3-beta.0` dependency.

### 1.0.0-beta.7

Consolidates `StdOnePageXAttributeName` and `StdOnePageXElementName` in
`IVSoftware.OnePage.Portable.Interface.Mappable.Enums`. The corrected definitions
formerly in `Interface.Enums`, including `opdkl`, move into this canonical home
and replace the stale duplicates. Each enum has one public type identity.
The vocabulary belongs with the common `IOnePageMappable` participation contract.

This is a breaking change. Consumers of the former `Interface.Enums` types must
update imports, fully qualified references, and aliases to `Mappable.Enums`, then
rebuild. `Interface.Enums` remains available for other enums such as `Guidance`.

The corrected definitions retain their compiled members, implicit numeric values,
and declaration order. The replaced legacy `Mappable.Enums` definitions had a
different vocabulary and numeric order; do not reinterpret their numeric values
as values of the corrected definitions. Review persisted numeric values and
references to legacy members when migrating. The canonical lookup attribute is
`opdkl`, replacing the legacy spelling `dualkeylookup`. Deferred names behind
`#if false` remain unavailable; this release does not restore them or migrate
stored XML. Retains the beta.6 configuration contracts.

### 1.0.0-beta.6

Separates configuration operations from bindable state in
`IVSoftware.OnePage.Portable.Interface.Mappable`:

- `IOnePageConfigurable` retains `Configure(Type)`, `Configure<T>()` (where
  `T : struct, Enum`), and `Configure(Enum)`.
- `ConfigurationChanged` now uses `EventHandler`. Implementations may raise it
  with `EventArgs.Empty` or a specialized payload such as the existing
  `ConfigurationChangedEventArgs`; a specialized payload is optional.
- `IOnePageBindableConfiguration` independently exposes writable
  `Type? Configuration` and `Enum? Preset` properties. Neither interface inherits
  the other; implementations may provide either role or both.

This is a breaking contract change. Move state-property access to
`IOnePageBindableConfiguration` and update implementing or forwarding event
declarations from `EventHandler<ConfigurationChangedEventArgs>` to `EventHandler`.
Handlers must accept `EventArgs` and check its type before reading a specialized
payload. Rebuild affected consumers against this version.

Bindable properties expose current state when read; event arguments may describe
the state associated with a particular notification. The contracts do not
automatically wire property setters to Configure operations or notifications.

Corrects the snippet installer's package destination to
`tools/Install-IVSSnippets.ps1`, matching the documented command.
Retains beta.5 type, default, and bootstrap metadata; runtime name resolution,
plural realization, and bootstrap readiness enforcement remain separate.

### 1.0.0-beta.5

Renames `[OnePageTemplate<T>]` to `[OnePageType<T>]` in
`IVSoftware.OnePage.Portable.Interface.Mappable.Attributes`. Its `Type` property
replaces `Template` and identifies the declared type or contract for discovery.
Update annotations and attribute readers when upgrading. Import
`Mappable.Attributes` for the renamed attribute; `Views.Attributes` still owns
the view-specific attributes. The non-generic `Type` property is now nullable
because a string declaration retains `Name` without resolving it to a `Type`.

`OnePageType` and `OnePageTypes` declare that the specified type(s) or contracts
are required on the identity's XOP. Plural entries are cumulative requirements,
not ordered alternatives. `OnePageTypes` remains available as metadata; its
resolution is deferred pending the Prisma unilateral-contract TEA design.

Both attributes support enum declarations, enum fields, and interfaces.
`[OnePageType<IKnownContract>]` supplies a compile-time `Type`.
`[OnePageType("Expected.Runtime.Type")]` supplies a unilateral `Name` and leaves
`Type` null: the declaration predicts a runtime collaborator without referencing
its type at compile time. `OnePageTypes("TypeA", "TypeB")` retains both required
names. Name lookup, type loading, and XOP realization remain separate from these
metadata declarations.

`OnePageType` permits one annotation per declaration (`AllowMultiple = false`).
`OnePageTypes` permits multiple annotations (`AllowMultiple = true`), so typed
requirements and unilateral names can be combined. All declared requirements
are cumulative; repeated annotations do not introduce alternatives or priority.

```csharp
[OnePageTypes(typeof(IKnownContract))]
[OnePageTypes("Expected.Runtime.Collaborator")]
public interface IUnilateralContract { }
```

Adds the public `OnePageDefaultAttribute` marker in
`IVSoftware.OnePage.Portable.Interface.Mappable.Attributes`. It derives from
`OnePageAttribute` and makes default intent available to metadata consumers.
The class has no additional members or usage restrictions.

Adds `[OnePageBootstrap]` in the same namespace: the marked view must have its
platform handler before leaving the splash screen. This readiness requirement
is independent of `[OnePageDefault]`, which identifies the default selection.
The attribute supplies metadata only; host-side handler preparation and splash
release gating are not implemented by this change.

`type.GetOnePageDefault()` in `Interface.Mappable.OnePageContractExtensions`
returns the marked enum value as `Enum?`, or `null` when none is marked. For example:

```csharp
Enum? defaultView = typeof(MainMenu).GetOnePageDefault();
```

A non-enum receiver uses `ThrowHard<ArgumentException>`. Multiple marked enum
fields use `ThrowHard<InvalidOperationException>`. A handled failure returns
`null`. Discovery checks public static enum fields for Interface's
`OnePageDefaultAttribute`; zero-valued defaults remain valid results.

Retains the beta.4 contracts, canonical XML-name enums, and local snippet installer.

### 1.0.0-beta.4

Includes the local snippet discovery/installation tool described above.

Removes `InterfaceOnlyAttribute`. Remove any remaining `[InterfaceOnly]`
annotations when upgrading. The Mappable analyzer is retired in its maintained
source; previously published packages are unaffected by this source change.

`IOnePageConfigurable` exposes `Type? Configuration { get; set; }`, using the
full name consistently with its `Configure` overloads and `ConfigurationChanged`
event. Consumers implementing this interface must provide `Configuration` when
upgrading; use that spelling for any interim `Config` property.

Adds `opdeckhost` and `opdeck` to
`IVSoftware.OnePage.Portable.Interface.Enums.StdOnePageXAttributeName`, before
`ophome`. Retains the active `opm` and `opview` members. Both XML-name enums
continue to use implicit values and declaration order for sorting; deferred
members remain behind `#if false` in their original positions.

The existing `Mappable.Enums` definitions remain available. Downstream consumers
have not been cut over, and this contract release does not change startup behavior.

### 1.0.0-beta.3

Introduces a reduced XML-name vocabulary in
`IVSoftware.OnePage.Portable.Interface.Enums`, scoped initially to
`NavSearchBar.Demo` and ESP Prisma composition. Names outside this scope remain
in the source behind `#if false`, in their original declaration positions for
later restoration. Both enums use implicit values; declaration order controls sorting.

| Enum | Compiled members |
| --- | --- |
| `StdOnePageXAttributeName` | `type`, `dualkeylookup`, `opm`, `opid`, `opview`, `opclickable`, `opbutton`, `opstk`, `opnsb`, `opmd`, `ophome` |
| `StdOnePageXElementName` | `root`, `xop`, `config`, `deck`, `menuitem`, `model`, `tbd` |
| `Guidance` | `NotVirtual`, `Disambiguate`, `ExplicitPreferred` |

`ophome` reserves the default-view identity name for `UseOnePage` startup
configuration. This contract addition does not change startup behavior; the
current ESP composition still uses the existing startup implementation.

The existing XML-name enums in
`IVSoftware.OnePage.Portable.Interface.Mappable.Enums` remain available.
Consumer namespaces and package/project references have not been cut over.
`Guidance` moves from `IVSoftware.OnePage.Portable.Interface` to
`IVSoftware.OnePage.Portable.Interface.Enums`; source consumers of that enum
must review their imports when upgrading. All three guidance values remain active.

Retains the attributes restored in beta.2, including `OnePageShieldOpacityAttribute`.

### 1.0.0-beta.2

`1.0.0-beta.2` restores `OnePageAttribute` and `OnePageAttribute<T>` to
`IVSoftware.OnePage.Portable.Interface.Mappable.Attributes`, preserving compatibility
with existing Mappable consumers. It retains `OnePageShieldOpacityAttribute`.

## License

Licensed under the MIT License; see [LICENSE.txt](LICENSE.txt).

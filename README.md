> [!WARNING]
> ```text
>             VERSION 1.0.0 — BETA
>        MORE BETA VERSIONS ARE COMING
>
> ALL METHODS AND PROPERTIES IN THIS PACKAGE --
>        EVEN THOSE BASED ON REAL CODE --
>           ARE ENTIRELY FICTIONAL.
>
>    REFERENCES TO PUBLISHED NUGET BUNDLES
>        IN THE REAL IVS ECOSYSTEM ARE
>            IMPERSONATED...POORLY.
>
>       THE FOLLOWING CODEBASE CONTAINS
>  COARSE WORKING ASSUMPTIONS AND DUE TO ITS BETA
>       NATURE IT SHOULD NOT BE ADOPTED
>                  BY ANYONE.
> ```

# IVSoftware.OnePage.Portable.Interface

Portable OnePage contracts, supporting attributes, and enums shared by OnePage
implementations and platform presentations.

Package ID: `IVSoftware.OnePage.Portable.Interface`

Version: `1.0.0-beta.4`

Targets .NET Standard 2.0.

## Installation

```shell
dotnet add package IVSoftware.OnePage.Portable.Interface --version 1.0.0-beta.4
```

## Release notes

### 1.0.0-beta.4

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

## Beta status

Beta releases in the `1.0.0-beta.N` series do not provide a stable API guarantee.
Public contracts may change between beta releases; review release notes when upgrading.

Official release assemblies are signed. Source code is provided for reference.

## License

Licensed under the MIT License; see [LICENSE.txt](LICENSE.txt).

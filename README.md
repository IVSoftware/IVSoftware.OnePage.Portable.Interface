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

Version: `1.0.0-beta.2`

Targets .NET Standard 2.0.

## Installation

```shell
dotnet add package IVSoftware.OnePage.Portable.Interface --version 1.0.0-beta.2
```

## Release notes

`1.0.0-beta.2` restores `OnePageAttribute` and `OnePageAttribute<T>` to
`IVSoftware.OnePage.Portable.Interface.Mappable.Attributes`, preserving compatibility
with existing Mappable consumers. It retains `OnePageShieldOpacityAttribute`.

## Beta status

Beta releases in the `1.0.0-beta.N` series do not provide a stable API guarantee.
Public contracts may change between beta releases; review release notes when upgrading.

Official release assemblies are signed. Source code is provided for reference.

## License

Licensed under the MIT License; see [LICENSE.txt](LICENSE.txt).

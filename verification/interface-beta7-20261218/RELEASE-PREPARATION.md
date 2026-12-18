# Interface 1.0.0-beta.7 release preparation

Prepared December 18, 2026 on ASTRALIS. The final namespace decision was applied
as FAF: the corrected enums now live in `Interface.Mappable.Enums`. This final
source has not been rebuilt, retested, or repackaged. Earlier verification below
predates that move. Signed Release packaging remains blocked by the existing PFX
import configuration; no beta.7 Release package was produced or published.

## Changes

- Remove `Mappable/Enums/StdEnums.cs`, which duplicated both public XML-name enums.
- Move the corrected enum files into `Mappable/Enums`, using
  `IVSoftware.OnePage.Portable.Interface.Mappable.Enums` as their sole namespace.
- Redirect the remaining Interface source alias to that namespace.
- Set `VersionSuffix` to `beta.7` and update package release notes and README.
- Add three regression tests for unique exported identities and exact canonical
  names and numeric values.

The corrected enum bodies are unchanged; their declaration namespace and file
location change. Their declaration order, implicit values, `opdkl` spelling, and
deferred `#if false` members are preserved. Other enums and beta.6 configuration
contracts remain present.

## Namespace reasoning

Final developer verdict, December 18, 2026: move the corrected enums, including
`opdkl`, to `Interface.Mappable.Enums`. Cross-component use does not imply a
separate owner because OnePage components participate through `IOnePageMappable`,
commonly implemented through `OPMappableImpl`. The shared vocabulary belongs
with that common participation contract. This supersedes the initial
`Interface.Enums` selection recorded by the earlier verification artifacts.

## Consumer migration

Consumers of the former `Interface.Enums` types must update imports, fully
qualified names, and aliases to `Interface.Mappable.Enums`, then rebuild.
Consumers of the replaced legacy `Mappable.Enums` definitions must review removed
members and numeric values. Do not reinterpret the old enums' numeric values as
canonical values.
The canonical lookup attribute is `opdkl`; `dualkeylookup` and other legacy-only
members require review. Deferred members are not reactivated and no stored XML
is migrated.

One known downstream source adoption remains in the sibling Portable.Mappable
repository: `IVSoftware.OnePage.Portable.Mappable/Framework.cs` already imports
`Mappable.Enums` but refers to `StdOnePageXAttributeName.dualkeylookup`. This declaration
is marked `[Agent(AgentGuidance.ExplicitlyNotApproved)]`. It was inspected only;
no consumer source or dependency versions were changed. Other sibling consumers
using the former `Interface.Enums` XML-name types also need namespace updates.
The downstream cutover has not been built or declared ready against beta.7.

## Historical verification before the final FAF namespace move

These results describe the earlier source with XML-name enums in `Interface.Enums`.
The existing logs, alpha archive, and `package-validation.json` are historical
evidence and do not validate the final namespace. They were preserved unchanged.

- Verified 38 installed dependency packages against their recorded nuget.org
  provenance, archive/content hashes, and installed files using the existing
  read-only package verifier. No dependency retrieval or source changes occurred.
- Debug solution BOK on build attempt 2, with signing disabled for Debug and
  warnings retained. Attempt 1 stopped at the SDK build-server connection; attempt
  2 disabled build servers. Thirteen existing MSTest analyzer warnings remain.
- Direct Microsoft.Testing.Platform executable: 12 passed, 0 failed, 0 skipped,
  including all three new XML-name contract tests.
- Built one unsigned alpha validation package from the successful Debug output:
  `1.0.0-alpha.beta7check.20261218.1`. It stays in this verification directory;
  it was not installed, added to a feed, or published.
- Inspected that package's actual DLL metadata: exactly one type for each XML-name
  enum, both in `Interface.Enums`, with all expected names and numeric values.
  Verified README, license, icon, and snippet installer assets; no signing keys
  are packaged. See `package-validation.json` for the archive SHA-256 and results.
- Packaging retains NU5111 for the intentionally manual snippet installer.
- Git status was inspected read-only. Git diff commands reported that they could
  not run in a work tree, even though status and rev-parse recognized this checkout;
  no successful Git diff check is claimed.

Build and test logs are beside this document. The final FAF pass used static
source checks only; no build, tests, packaging, deployment, or launch followed the
namespace change. This is a .NET Standard contract library increment. Android and
iOS runtime compatibility have not been verified.

## Signed Release blocker

Attempt 3 used `dotnet build` with the existing Release signing policy and stopped
because PFX signing is unsupported on .NET Core MSBuild. Attempt 4 used Visual
Studio 18 Community's full .NET Framework MSBuild; it stopped with MSB3325/MSB3321
while importing `D:\PFX\ivsoft-240410.pfx` into the existing strong-name container
`VS_KEY_3D3B91CB75ABCCA6`.

The developer must resolve the existing certificate/key-container setup in their
normal signing environment before generating the signed beta.7 Release package.
No key was exported or copied, no signing policy was changed, and no signed
Release verification or publication is claimed.

## Separate MAUI canon check

The maintained MAUI umbrella checkout is the sibling
`IVSoftware.OnePage.Maui.Prisma` repository, with solution
`IVSoftware.OnePage.Maui.Prisma.slnx` and project
`IVSoftware.OnePage.Maui/IVSoftware.OnePage.Maui.csproj` inside it.
Its December 15 consolidation note names that single maintained checkout.
The package and assembly identity remain `IVSoftware.OnePage.Maui`.
The former `IVSoftware.OnePage.Maui` checkout currently contains only a residual
project subdirectory. No MAUI files were changed or removed.

## Proposed commit message

```text
Prepare Interface beta.7 with one canonical XML-name vocabulary

Replace duplicate XML-name types with the corrected Mappable.Enums definitions.
Preserve canonical members and values, document migration, and add identity
and vocabulary regression checks.
```

No Git state changes, authenticated GitHub access, remote writes, or NuGet
publication occurred.

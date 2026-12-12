# OnePage contract cutover — December 10, 2026

Acceptance achieved on ASTRALIS: IVSoftware.OnePage.Maui.NavSearchBar.Demo is running on Windows.

- Windows Debug acceptance build succeeded at build attempt 9/10, with zero warnings and zero errors on the final incremental build. Earlier builds exposed existing warnings; no warning policy was suppressed. The focused verification project was build 8 in the same bounded budget.
- Five focused tests passed using the direct MSTest executable inside the sandbox. No VSTest/socket-connected test host was used.
- All eight native creation/focus checks passed on RTS attempt 2/5. Attempt 1 started the app but exposed an existing diagnostic Single() assumption; the probe now selects the menu by its declared NSBComponent.MenuButton identity.
- UI smoke: all seven configuration/status states observed; synthetic search text entered and cleared; drawer opened and dismissed with Windows Escape. The app remains running, with the drawer closed and search text cleared.
- 108 inventoried declarations transferred with contents preserved except the approved drawer and PCI interface signatures; an unchanged policy exception and two unchanged metadata-reader methods moved with their dependent contracts. Three contracts already transferred before the ticket were completed in place.
- Canonical drawer: Interface.Views.IOnePageMenuDrawer adopts the previous Views declaration. Existing concrete Buttons properties remain, with explicit IReadOnlyList<IOnePageButton> projections. Older Deck scaffold contracts are preserved under explicitly legacy namespaces rather than merging their differing members into the canonical Views shape.
- Lookup: IOnePageDualKeyLookup exposes both IReadOnlyDictionary directions and notifications. OPDualKeyLookupImpl reads the single inherited provider lookup and implements no IDictionary. Framework registers the ObjectBound hook in its existing static constructor; the test proves Tag replacement precedes enum population.
- PCI: IOnePagePCIAuthorityDictionary exposes the existing property-provider lookup. PCIAuthorityDictionary stays in Mappable and preserves lazy provider creation; portable/platform peers retain the same dictionary.
- Interface remains 1.0.0-alpha.0. Approved dependency alignment: Common 1.1.2 and XBoundObject 2.1.2-beta; the glyph dependency follows the transferred existing glyph declarations. Debug builds use SignAssembly=false. Release signing remains configured but was not verified.
- Existing NuGet provenance verification passed for 57 Windows/library packages and 32 direct-runner packages. No package stores, lock files, or feeds were modified.
- Other projects received namespace/project-reference updates without a full umbrella build. Android, iOS, other demos, signed Release builds, and the old broader test suites remain unverified. Production additions use shared .NET APIs; Windows runtime evidence does not establish iOS verification.
- Git inspection was local and read-only. No staging, commits, refs, remote GitHub access, NuGet publication, or other remote writes occurred. Existing staging and unrelated work were preserved.

## Separate agreed XBoundObject increment

Add the publisher-owned IDualKeyLookup : INotifyCollectionChanged, IReadOnlyDictionary<Enum, XElement>, IReadOnlyDictionary<XElement, Enum>, and implement it on DualKeyLookup. Validate and release a distinct immutable prerelease, with 2.1.2-rc proposed. This ticket continues using installed 2.1.2-beta; no RC was created or published. After consuming the upstream interface, simplify IOnePageDualKeyLookup/OPDualKeyLookupImpl to use it. The public NuGet lookup was unavailable during this session, so newest-public-version status was not established.

- Static reference audit: all 50 inspected project files have Interface references where required, every inspected project path resolves, and no reference cycle was found. One preexisting sibling reference in the older MAUI aggregate under Maui.Mappable was corrected; that unrelated project was not built.

## Verification files

See final-audit.json, final-declaration-preservation.json, build-9.txt, test-results/contract-cutover.trx, platform-probe-2.json, rts-startup.json, configure-cycle.json, ui-Search.json, ui-Menu.json, ui-Close.json, and navsearchbar-windows.png in the accompanying evidence.

## Proposed commits

Review each repository independently. These messages are proposals, not completed commits.

**IVSoftware.Maui.ButtonWorkshop**

```text
Adopt shared OnePage Interface contracts and project references
```

**IVSoftware.OnePage.Maui**

```text
Adopt shared OnePage Interface contracts and project references
```

**IVSoftware.OnePage.Maui.Clickables**

```text
Adopt shared OnePage Interface contracts and project references
```

**IVSoftware.OnePage.Maui.Deck**

```text
Adopt shared OnePage Interface contracts and project references
```

**IVSoftware.OnePage.Maui.Mappable**

```text
Adopt shared OnePage Interface contracts and project references
```

**IVSoftware.OnePage.Maui.NavSearchBar**

```text
Adopt shared contracts and verify NavSearchBar Windows RTS
```

**IVSoftware.OnePage.Maui.Prisma**

```text
Adopt shared OnePage Interface contracts and project references
```

**IVSoftware.OnePage.Maui.Views**

```text
Adopt shared OnePage Interface contracts and project references
```

**IVSoftware.OnePage.Portable.Clickables**

```text
Adopt shared OnePage Interface contracts and project references
```

**IVSoftware.OnePage.Portable.Deck**

```text
Organize Deck contracts under the shared Interface package
```

**IVSoftware.OnePage.Portable.Demo**

```text
Adopt shared OnePage Interface contracts and project references
```

**IVSoftware.OnePage.Portable.Interface**

```text
Consolidate OnePage contracts in the portable Interface package
```

**IVSoftware.OnePage.Portable.Mappable**

```text
Consume shared contracts and promote bound OnePage lookups
```

**IVSoftware.OnePage.Portable.NavSearchBar**

```text
Adopt shared OnePage Interface contracts and project references
```

**IVSoftware.OnePage.Portable.Prisma**

```text
Adopt shared OnePage Interface contracts and project references
```

**IVSoftware.OnePage.Portable.Views**

```text
Transfer canonical Views contracts to the shared Interface package
```

**IVSoftware.OnePage.WinForms.Clickables**

```text
Adopt shared OnePage Interface contracts and project references
```

**IVSoftware.OnePage.WinForms.Deck**

```text
Adopt shared OnePage Interface contracts and project references
```

**IVSoftware.OnePage.WinForms.Mappable**

```text
Adopt shared OnePage Interface contracts and project references
```

**IVSoftware.OnePage.WinForms.NavSearchBar**

```text
Adopt shared OnePage Interface contracts and project references
```

**IVSoftware.OnePage.WinForms.Prisma**

```text
Adopt shared OnePage Interface contracts and project references
```

**IVSoftware.OnePage.WinForms.Views**

```text
Adopt shared OnePage Interface contracts and project references
```

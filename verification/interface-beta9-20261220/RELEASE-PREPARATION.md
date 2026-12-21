# Interface 1.0.0-beta.9 publication handoff

Prepared December 20, 2026 on ASTRALIS. The signed beta.9 archive is ready for
the developer's publication step. Nothing was uploaded or installed in a feed.

## Changes

- Reconcile the watermarked Nemesis public-surface check with the intentional
  internal status of `IOnePageFramework` and `InitializingXBAEventArgs`. Preserve
  the production declarations and the removal of `IOnePageMappable.XBA`.
- Update README beta.9 notes and package release notes for the actual public
  contract: `Ready`, dual-key lookup participation/removal, `GlyphAutoPadding`,
  Boolean metadata, agent guidance, model-change authority, and packaged assets.
- Preserve the previously committed font, curated snippets, dependency versions,
  optional workspace-import guard, and Release signing policy.
- Add bounded local packaging and archive-validation helpers. No helper publishes.

## Verification

- All 38 installed Interface/test dependency packages were checked against their
  recorded nuget.org source, archive/content hashes, and installed files. The
  archive consumer's 13 resolved dependencies passed the same check.
- Interface developer solution: Windows Debug BOK, 13 existing MSTest analyzer
  warnings and no errors. Debug signing was disabled only on the command line;
  warnings remained visible and were not treated as errors.
- Direct Microsoft.Testing.Platform executable: **12 passed, 0 failed, 0 skipped**.
  The four stale public-access compilation failures found during the initial
  audit are resolved. Existing XML vocabulary and configuration checks remain.
- Signed Release alpha checkpoint:
  `1.0.0-alpha.beta9check.20261220.1`. Signed Release beta.9 then built successfully.
  Both use the existing external PFX through Visual Studio full MSBuild. The
  sandbox could not import the existing signing container; the approved execution
  outside the sandbox succeeded. No key was copied or exported and no signing
  policy was changed.
- The final package contains the .NET Standard 2.0 DLL, current README/release
  notes, license, IVS icon, manual snippet installer, optional font, and all seven
  declared snippets. Manifest dependencies exactly match the project. No signing
  keys or additional implementation DLLs are packaged.
- The separate `PackageConsumer` executable compiled and ran against the actual
  signed DLL extracted from the alpha archive. It verified the public contract,
  internal API exclusions, annotation guidance ownership, embedded glyph catalog,
  font alias, and all 20 distinct icon resolutions. Its first probe used a
  hyphenated manifest-resource name; the probe was corrected to MSBuild's actual
  `onepage_icons` spelling. No production resource change was needed.
- The final beta.9 DLL is byte-for-byte identical to that exercised by the alpha
  archive consumer. `sn.exe -vf` independently verified both signed DLLs.
- NU5111 remains expected: `Install-IVSSnippets.ps1` is deliberately run manually,
  rather than automatically during package installation.

The archive consumer is a deliberate packaging checkpoint, separate from the
developer solution's 12-test total. It is excluded from the normal solution
because it requires an already-created package archive. It references the
extracted DLL and the unchanged public dependencies; it does not install an
unpublished beta, redirect package storage, or substitute a production dependency.
This does not claim a nuget.org restore of beta.9 before publication. Android,
iOS, and MAUI font registration were not executed by this package checkpoint.

Read-only Git status was inspected. Git's worktree diff command reported
`this operation must be run in a work tree` despite status/rev-parse recognizing
the checkout; no successful `git diff --check` is claimed. No Git state changed.

## Exact publication artifact

Package: [IVSoftware.OnePage.Portable.Interface.1.0.0-beta.9.nupkg](../../artifacts/beta9-readiness/Release/IVSoftware.OnePage.Portable.Interface.1.0.0-beta.9.nupkg)

SHA-256:

```text
4212bd2750f53c97e93b2f32f93d2f18a6150985fabf8441efea42d08e9b25e0
```

Signed assembly SHA-256:

```text
f1fd183b65691d73db08a450984d6214d463ed0f4cc77c55e983f126f05affb0
```

Strong-name public key token: `becf53b24b0b41eb`.

Logs, TRX, alpha archive, extraction, and machine-readable validation results
are under `artifacts/beta9-readiness/` and are intentionally Git-ignored.
The checked-in helpers preserve existing archives instead of overwriting them.

## Proposed commit

```text
Reconcile Interface beta.9 release notes and public contract verification

Preserve internal framework candidates and document the current portable API.
Add signed package and archive-consumer validation for the beta.9 handoff.
```

No Git writes, authenticated GitHub access, remote writes, or NuGet publication
occurred. Publication remains the developer's separately approved step.

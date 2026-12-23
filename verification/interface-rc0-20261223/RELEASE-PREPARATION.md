# Interface 1.0.0-rc.0 package handoff

December 23, 2026 on ASTRALIS. **Local package only.** No publication,
feed installation, consumer cutover or branch changes occurred.

## Candidate identity

- [RC archive](../../artifacts/portable-first/Release/IVSoftware.OnePage.Portable.Interface.1.0.0-rc.0.nupkg)
- Package SHA-256 `D49D49AA81DF4F521A134474277B9F6EF18C4BD4DFA2CD176A2496769D0ACCAD`
- Assembly SHA-256 `B92475FB7F5E8C74EFAC601A7E0FE0B1C1E74D9902A51EAE569790C6DE62EAC3`
- Strong-name token `becf53b24b0b41eb`

The SDK recorded base commit `4312e7cc60798c0be3a0492ff55ddbd32819ff0f`
on `261223.A-golden-stk-nsb-demos`. RC changes were uncommitted at build
time. Preserve the reviewed sources separately from that golden checkpoint.
The ignored Release folder includes `source-files.json` for the changed
inputs and `inspection.json` for the packaged files. Preserve the exact
archive for any approved publication.

## What passed

- Verified 38 installed dependencies against their recorded nuget.org source,
  NuGet content and archive hashes, and extracted files. Windows Debug built
  with 13 existing analyzer warnings. Direct MSTest passed 14/14.
- Visual Studio MSBuild signed the Release assembly with the existing
  external key. Strong-name verification passed for the packaged DLL.
- An isolated package check caught an XML path error. The corrected check
  and RC carry byte-identical payloads. The XML sits beside the DLL.
  No validation package entered a feed or a project dependency.
- The nine payload files and eight dependency pins matched the project.
  NU5111 is expected for the manual snippet installer. Seven snippets,
  the optional font and embedded icon catalog are present.
- A separate .NET 10 consumer used the archive DLL and the sample from
  `AGENT.README.md`. It found the portable-first lesson on `IOnePageMappable`,
  all four skill categories and five typed examples. It checked the seven
  XML documentation targets, all 20 glyphs, the corrected blank preset
  and unchanged identities and values for the nine flag enums versus beta.10.

This verifies the package contents and explicit discovery. It does not prove
automatic discovery by an unaided agent. NuGet.org restore, the two Windows
demo trials in DebugNuGet, Android and iOS remain separate checks.

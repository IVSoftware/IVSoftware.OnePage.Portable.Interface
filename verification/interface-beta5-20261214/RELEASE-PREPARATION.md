# Interface 1.0.0-beta.5 release preparation

Prepared December 14, 2026. Stopping point: source and documentation ready for
the developer to BOK and publish. This record does not establish BOK.

## Release scope

- Rename OnePageTemplateAttribute to OnePageTypeAttribute and move it from
  Interface.Views.Attributes to Interface.Mappable.Attributes; Type replaces Template.
- Add OnePageType(string) for unilateral declarations. Name is retained and Type
  is null. The generic form continues to return typeof(T).
- Restrict both type attributes to enum declarations, enum fields, and interfaces.
- Declare required XOP types cumulatively; preserve OnePageTypes as metadata.
- Keep OnePageType single-use and allow repeated OnePageTypes annotations to
  combine typed and unilateral requirements.
- Add OnePageDefaultAttribute and non-generic GetOnePageDefault(Type), including
  null for absence and ThrowHard enforcement for duplicates/non-enum receivers.
- Add OnePageBootstrapAttribute: a marked view must have a platform handler
  before leaving splash. This does not implement the host readiness gate.

Runtime name resolution, plural realization, host handler preparation, and splash
gating remain separate. Portable.Mappable cutover completion follows publication
of the canonical Interface 1.0.0-beta.5 package on nuget.org. Do not substitute
sibling source or a local beta repack for that release dependency.

## Static preparation

Reviewed the beta.5 version, netstandard2.0 target, release notes, migration guidance,
new attribute declarations, nullable Type/Name forms, and default helper source.
Checked that the declared README, license, icon, and snippet installer paths exist.
The solution contains the Interface project. Release signing policy and external
key location are preserved; no signing key is included by the package item rules.

Final static XML, source-shape and packaging-path checks are recorded in the chat.
No build, test run, package generation, deployment, publication, Git state change,
or remote operation was performed for this preparation. Compilation, signed
Release output, and generated package contents await the developer's BOK/pack.

## Proposed commit message

```text
Prepare Interface 1.0.0-beta.5 declarations and release notes

Rename and relocate OnePageType, add unilateral name declarations, and
define Enum/Field/Interface targets for both type attributes.
Add default-selection and bootstrap-readiness metadata and document
deferred runtime resolution and splash enforcement.
```

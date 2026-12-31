# OnePage for coding agents

**Think in OnePage. Portable first, platforms a distant second.**

Start with the `OnePageArchitecture` lesson on `IOnePageMappable`. If a
developer asks for a MAUI fix, first identify the behavior that OnePage
owns. A portable component can run without a native view.

## Follow one decision

Suppose a button is missing. Trace the active configuration to its enum
member. Does the portable stack retain the expected button? Check its
`OnePageId`, its XML node (`XOP`) and the object reached through
`PortableContext`. If the configuration excludes it, address that decision
at its portable owner.

If the portable button exists, follow its `PlatformContext` into the native
stack. Check that the platform peer leads back to the same portable object.
If input arrives twice, trace the original event through
`IOnePageClickableStack.ItemClickedCommand` before adding any handler.
A platform adapter delivers input and draws the result. The portable stack
owns command execution. Preserve the application's own binding context.

## Find a lesson

| Question | Declaration to inspect | Skill |
| --- | --- | --- |
| Who owns behavior or navigation? | `IOnePageMappable` | `OnePageArchitecture` |
| Why does an action run twice? | `IOnePageClickableStack.ItemClickedCommand` | `OnePageArchitecture` |
| When is initialization complete? | `IOnePageMappable.Ready` | `AwaitableReadiness` |
| Why is a native child missing? | `IOnePageMappable.PlatformContext` | `Subcomponents` |
| How should a test author review clipboard-generated limits? | `OnePageAgentSkill.ClipboardTestLimitAuthoring` | `ClipboardTestLimitAuthoring` |

For flag examples, inspect `OnePageHButtonAppearance` and
`OnePageVButtonAppearance`. Use the smallest common width for hexadecimal
literals. A discrete enum such as `OnePageAgentSkill` uses `[NotFlags]`.
A consumer chooses whether to enforce that declaration.

## Teach a component pattern

IVSoftware coding styles are agent skills in their own right, not OnePage framework
tenets. See IVSCodeStyleAgentSkill.LocalMethodEncapsulation for encapsulated mini
programs and AffirmativeExecutionTrees for visible affirmative decision trees,
with deliberate exceptions where early returns improve clarity or preserve required
semantics. The existing [development practices](../Gabriel.Reference/DEVELOPMENT-PRACTICES.md)
record the execution-tree agreement; apply these conventions to authorized work
without turning them into an unrelated rewrite.

For NSB item input, subscribe to IOnePageNavSearchBar.ItemClickableEvent. Its
sender is the component enum identity and its arguments retain the shared clickable
event kind and handling state. Do not add a public interface exposing child
controls as a subscription mechanism. Platform composition resolves bindings from
the owning NSB's XOP after its Ready contract; NSBComponent identities are reusable
and intentionally excluded from tab-wide indexing.

Put the lesson on the declaration that demonstrates it. Use
`[OnePageSkill("Platform discovery", "Load the platform assembly before discovery.")]`
for a named lesson. When a package has a recurring vocabulary, it can own an
enum and use `[OnePageSkill<TSkill>]`. For example, with a namespace alias
`Mappable` and its own `AgentSkill` enum, a companion can write

```csharp
[OnePageSkill<Mappable.AgentSkill>(
    Mappable.AgentSkill.PlatformPeerDiscovery,
    "Keep a supplied peer. Infer a platform only when a peer is missing.")]
```

Both forms appear in the base lookup below. The typed form also retains the
package's enum in `Category`. Read attributes on the actual declaration. They
supply guidance and grant no permissions.

## Read the installed assembly

The DLL retains the teaching text. In a .NET consumer with the package
installed, this example prints the entry lesson followed by the skills on
its properties. It requires no platform startup or repository checkout.

```csharp
using System;
using System.Reflection;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;

static void ShowLessons(MemberInfo declaration)
{
    foreach (var lesson in declaration.GetCustomAttributes<AgentSkillAttribute>(inherit: false))
    {
        Console.WriteLine($"{declaration.Name} — {lesson.Skill}");
        foreach (var point in lesson.Guidance)
            Console.WriteLine(point);
    }
}

var entry = typeof(IOnePageMappable);
ShowLessons(entry);
foreach (var property in entry.GetProperties())
    ShowLessons(property);
```

Read each lesson's guidance in order. Attributes are repeatable and apply
to the declaration itself. When starting at a concrete class or derived
interface, inspect the original interface and its members explicitly.
For typed lessons, use the enum type and `Category` together to identify
related examples. Also check fields on the skill enum. The attribute is
metadata and does not run code when you use a component.

## When maintaining related libraries

- **IsolatePackageCutover** — Keep a working source baseline. Replace one
  dependency with its published package, check the version actually resolved
  and replay the same acceptance tests. Save unrelated upgrades for another trial.
- **CanonizeFromGolden** — Preserve the working checkpoint. Compare both
  histories, account for earlier squashes and protect changes unique to the
  target branch. Reconcile each library after its package passes acceptance.

These maintenance lessons grant no permission to change Git or publish.
When maintaining OnePage projects, guard optional workspace imports with
`Exists` on the same path, including in forwarding files. Keep required
imports and explicit source selections intact.

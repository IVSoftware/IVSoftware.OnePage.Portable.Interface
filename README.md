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

**On a serious note:** We strive to avoid breaking changes in all but the most dire circumstances. However, we reserve the right to introduce breaking changes in any prerelease prior to the stable release of 1.0.0.

# OnePage

What if you wanted a command bar that looked like this?

![A command bar with Add, Edit, Delete and More buttons](https://raw.githubusercontent.com/IVSoftware/IVSoftware.OnePage.Portable.Interface/master/IVSoftware.OnePage.Portable.Interface/img/command-bar-rc0.png)

Start with an enum you define in your own app. Choose the actions, their order and the icons that go with them.

```csharp
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using Icon =
    IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageIcons;

[OnePageVButtonAppearance(OnePageVButtonAppearance.GlyphPlusText | OnePageVButtonAppearance.Link)]
public enum EditorLinks
{
    [OnePageGlyph<Icon>(Icon.Add)]
    Add,

    [OnePageGlyph<Icon>(Icon.Edit)]
    Edit,

    [OnePageGlyph<Icon>(Icon.Delete)]
    Delete,

    [OnePageGlyph<Icon>(Icon.EllipsisHorizontal)]
    More
}
```

## What does that enum say?

`GlyphPlusText` puts each icon above its caption. `Link` lets the toolbar background show through without adding a border around each button. Each member names an action. Each `[OnePageGlyph]` picks the picture for that action. Here, `Icon` is a short name for the OnePage icon catalog.

Look at **More**. Your user sees three dots. Your code sees `EditorLinks.More`. Want to call it `Options`? Rename the member and keep the dots. Prefer vertical dots? Change the attribute to use `Icon.EllipsisVertical` and keep the name.

`GlyphProvider` looks up the symbol in the catalog. Once you’ve registered the font, you can choose icons by name without managing image files or character codes.

## Pass your enum to the bar

With an `OPClickableStack` named `bar`, one line configures all four buttons.

```csharp
bar.Configure<EditorLinks>();
```

## Using .NET MAUI? Put it right in XAML

With `IVSoftware.OnePage.Maui.Clickables`, you can supply the same enum directly in your page.

```xml
<op:OPClickableStack
    Grid.Row="6"
    x:Name="DemoStack"
    StackConfig="{x:Type local:EditorLinks}"
    VerticalOptions="End"
    ItemClickedCommand="{Binding DemoStackItemClickedCommand}" />
```

`local:` points to the namespace where you declared your enum. The `op:` prefix maps to `http://schemas.ivsoftware.com/2026/onepage/maui/`.

One binding handles all four buttons. Your command receives an `ItemClickedCommandContext`. Check `context.Item.OnePageId` for the action and `context.EventType` for the gesture. A long press on **More** still identifies itself as `EditorLinks.More`.

## Bring your own button or start with ours

You can implement `IOnePageButton` with any control that fits your app. If you’d like a working starting point, these companion libraries supply the defaults shown here. Install them separately from Interface.

- **IVSoftware.OnePage.Portable.Clickables** provides `OPButtonImpl` and `OPClickableStackImpl`. They handle button behavior and command dispatch in shared .NET code.
- **IVSoftware.OnePage.Maui.Clickables** provides `OPButton` and `OPClickableStack`. They draw the controls and pass input to their portable counterparts.

## What can you test before you build the screen?

Try your enum in a console app with `IVSoftware.OnePage.Portable.Clickables`.

```csharp
using IVSoftware.OnePage.Portable.Clickables;

var bar = new OPClickableStackImpl();
bar.Configure<EditorLinks>();

System.Console.WriteLine(bar.Buttons[3].OnePageId); // More
```

That’s the idea behind **OnePage**. Your portable code decides which actions are available and what they do. The platform draws the buttons and delivers input. You can change the presentation and keep the behavior you’ve tested.

The same idea extends to navigation. A menu item, a swipe and a toolbar button can all select the same view by its enum identity.

## Ready to build your own component?

Suppose your app needs a rating control. What happens when someone picks four stars? You can write and test that decision in portable code before choosing how to draw a star.

You can implement `IOnePageMappable` yourself. For a head start, derive from `OPMappableImpl` in `IVSoftware.OnePage.Portable.Mappable`. It already manages your component’s identity (`OnePageId`), its node in the shared model (`XOP`), and its connection to a platform control (`PlatformContext`). Await `Ready` when your code depends on initialization.

Each Mappable package supplies its own Visual Studio starter snippet. Use `Rating` as the component name in both.

- `opportable` from Portable.Mappable creates the `IOnePageRating` contract and an `OPRatingImpl` class derived from `OPMappableImpl`.
- `opmaui` from Maui.Mappable creates the matching `OPRating` control and connects it to the portable implementation.

You supply the rating behavior and presentation. Restore the companion packages, then preview the shortcuts with `tools/Install-IVSSnippets.ps1 -WhatIf` from this package.

## What’s in this package?

`IVSoftware.OnePage.Portable.Interface` supplies the .NET Standard 2.0 contracts, attributes, icon catalog, font and manual snippet installer.

```shell
dotnet add package IVSoftware.OnePage.Portable.Interface --version 1.0.0-rc.1
```

For .NET MAUI, copy `tools/fonts/onepage-icons.ttf` into your app’s `Resources/Fonts` folder as a `MauiFont`. Register it once in `ConfigureFonts`.

```csharp
fonts.AddFont("onepage-icons.ttf", "onepage-icons");
```

Working with a coding assistant? Start with the `OnePageArchitecture` lesson on `IOnePageMappable` and the included `AGENT.README.md`. **Think in OnePage. Portable forward, platform inferred.**

[Font setup and Visual Studio snippet reference](https://github.com/IVSoftware/IVSoftware.OnePage.Portable.Interface/blob/master/REFERENCE.md) · MIT License

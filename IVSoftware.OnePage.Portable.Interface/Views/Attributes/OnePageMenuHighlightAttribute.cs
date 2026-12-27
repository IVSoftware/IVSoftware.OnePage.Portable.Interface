using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;

namespace IVSoftware.OnePage.Portable.Interface.Views.Attributes;

/// <summary>Determines how undecorated members of a menu participate in highlighting.</summary>
public enum MenuHighlightMode
{
    OptIn,
    OptOut,
}

/// <summary>
/// Declare OptIn or OptOut on a menu enum. A member declaration overrides that
/// default and includes the member unless explicitly passed false.
/// </summary>
[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field, Inherited = false)]
public sealed class OnePageMenuHighlightAttribute : OnePageAttribute
{
    public OnePageMenuHighlightAttribute(MenuHighlightMode mode) => Mode = mode;

    public OnePageMenuHighlightAttribute(bool enabled = true)
        : this(enabled ? MenuHighlightMode.OptOut : MenuHighlightMode.OptIn) { }

    public MenuHighlightMode Mode { get; }
    public bool Enabled => Mode == MenuHighlightMode.OptOut;

    public static bool IsEnabledFor(Enum item) =>
        item.GetOnePageAttribute<OnePageMenuHighlightAttribute>()?.Enabled
        ?? item.GetType().GetOnePageAttribute<OnePageMenuHighlightAttribute>()?.Enabled
        ?? false;
}

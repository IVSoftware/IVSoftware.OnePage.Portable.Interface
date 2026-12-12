using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;

namespace IVSoftware.OnePage.Portable.Interface.Clickables.Events
{

/// <summary>
/// Carries the platform's input modifiers for a synchronous request.
/// </summary>
public class ModifiersRequestEventArgs : EventArgs
{
    /// <summary>
    /// Gets or sets the modifier flags, which default to zero if the request goes unanswered.
    /// </summary>
    public OnePageModifier Modifiers { get; set; }
}

}

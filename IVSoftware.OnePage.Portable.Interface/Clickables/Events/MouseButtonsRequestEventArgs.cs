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
/// Carries the platform's button flags for a synchronous request.
/// </summary>
public class MouseButtonsRequestEventArgs : EventArgs
{
    /// <summary>
    /// Receives current button flags; an unanswered request retains None.
    /// </summary>
    public OnePagePointerButton MouseButtons { get; set; }
}

}

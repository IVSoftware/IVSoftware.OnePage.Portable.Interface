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
/// Carries a pointer observation and its sampled button state.
/// </summary>
public class OnePagePointerEventArgs : EventArgs
{
    public OPPoint Position { get; init; }
    public OnePagePointerButton MouseButtons { get; init; }

    /// <summary>
    /// Reports movement direction for this pointer observation.
    /// </summary>
    public OnePagePointerDirection Direction { get; init; }

    /// <summary>
    /// Identifies edges within the configured proximity threshold.
    /// </summary>
    public OnePagePointerEdge NearEdges { get; init; }
}

}

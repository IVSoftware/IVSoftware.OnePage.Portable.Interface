using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;

namespace IVSoftware.OnePage.Portable.Interface.Clickables
{

/// <summary>
/// Represents a position or displacement in logical units.
/// </summary>
public readonly record struct OPPoint(double X, double Y);

[Flags]
public enum OnePagePointerButton
{
    None     = 0x00000000,
    Left     = 0x00100000,
    Right    = 0x00200000,
    Middle   = 0x00400000,
    XButton1 = 0x00800000,
    XButton2 = 0x01000000,
}

[Flags]
public enum OnePagePointerDirection
{
    None  = 0,
    Left  = 1,
    Right = 2,
    Up    = 4,
    Down  = 8,
}

[Flags]
public enum OnePagePointerEdge
{
    None   = 0,
    Left   = 1,
    Right  = 2,
    Top    = 4,
    Bottom = 8,
}

}

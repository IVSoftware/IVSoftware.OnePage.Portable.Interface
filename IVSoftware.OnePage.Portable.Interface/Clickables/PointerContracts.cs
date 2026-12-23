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
    None     = 0x0000000,
    Left     = 0x0100000,
    Right    = 0x0200000,
    Middle   = 0x0400000,
    XButton1 = 0x0800000,
    XButton2 = 0x1000000,
}

[Flags]
public enum OnePagePointerDirection
{
    None  = 0x0,
    Left  = 0x1,
    Right = 0x2,
    Up    = 0x4,
    Down  = 0x8,
}

[Flags]
public enum OnePagePointerEdge
{
    None   = 0x0,
    Left   = 0x1,
    Right  = 0x2,
    Top    = 0x4,
    Bottom = 0x8,
}

}

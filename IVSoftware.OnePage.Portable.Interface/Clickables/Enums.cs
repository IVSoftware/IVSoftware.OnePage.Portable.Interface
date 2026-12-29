using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Interface.Clickables
{
    public enum OnePageButtonBehavior { Momentary, Toggle, Radio }
    public enum RadioBehavior { Standard, Hybrid }

    /// <summary>
    /// Describes the portable layout direction of a clickable stack.
    /// </summary>
    public enum ClickableStackOrientation
    {
        Horizontal = 0,
        Vertical = 1,
    }

    public enum CommandBarStackDesignTimeStyle
    {
        [OnePagePreset<Empty>()]
        Hidden,

        [OnePagePreset<Blank>()]
        Blank,

        [OnePagePreset<AddEditDeleteMore>()]
        AddEditDeleteMore,
    }

    public enum ModalStackDesignTimeStyle
    {
        [OnePagePreset<Empty>()]
        Hidden,

        [OnePagePreset<Blank1x>()]
        Blank1x,

        [OnePagePreset<Blank2x>()]
        Blank2x,

        [OnePagePreset<Blank3x>()]
        Blank3x,

        [OnePagePreset<ApplyCancel>()]
        ApplyCancel,

        [OnePagePreset<ApplyCancelLink>()]
        ApplyCancelLink,

        [OnePagePreset<ApplyCancelGOL>()]
        ApplyCancelGOL,

        [OnePagePreset<ApplyCancelGOR>()]
        ApplyCancelGOR,

        [OnePagePreset<ApplyCancelLinkGOL>()]
        ApplyCancelLinkGOL,

        [OnePagePreset<ApplyCancelLinkGOR>()]
        ApplyCancelLinkGOR,
    }

    /// <summary>
    /// Indicates that the character should be rendered literally
    /// </summary>
    /// <remarks>
    /// This sentinel is intentionally empty.
    /// </remarks>
    public enum GlyphLiteral { }

}

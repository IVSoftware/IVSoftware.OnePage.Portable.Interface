using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using IVSoftware.Portable.Xml.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace IVSoftware.OnePage.Portable.Interface.Clickables
{
    [DualKeyLookupIgnore]
    public enum ApplyCancel
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Checked)]
        Apply,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Unchecked)]
        Cancel,
    }

    [DualKeyLookupIgnore]
    [OnePageHButtonAppearance(OnePageHButtonAppearance.Link)]
    public enum ApplyCancelLink
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Checked)]
        Apply,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Unchecked)]
        Cancel,
    }

    [DualKeyLookupIgnore]
    [OnePageHButtonAppearance(OnePageHButtonAppearance.GlyphPlusText)]
    public enum ApplyCancelGOL
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Checked)]
        Apply,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Unchecked)]
        Cancel,
    }

    [DualKeyLookupIgnore]
    [OnePageHButtonAppearance(
        OnePageHButtonAppearance.GlyphPlusText |
        OnePageHButtonAppearance.GlyphOnRight)]
    public enum ApplyCancelGOR
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Checked)]
        Apply,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Unchecked)]
        Cancel,
    }

    [DualKeyLookupIgnore]
    [OnePageHButtonAppearance(
        OnePageHButtonAppearance.Link |
        OnePageHButtonAppearance.GlyphPlusText)]
    public enum ApplyCancelLinkGOL
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Checked)]
        Apply,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Unchecked)]
        Cancel,
    }

    [DualKeyLookupIgnore]
    [OnePageHButtonAppearance(
        OnePageHButtonAppearance.Link |
        OnePageHButtonAppearance.GlyphPlusText |
        OnePageHButtonAppearance.GlyphOnRight)]
    public enum ApplyCancelLinkGOR
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Checked)]
        Apply,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Unchecked)]
        Cancel,
    }

    [DualKeyLookupIgnore]
    public enum SaveClose
    {
        Save,
        Close,
    }

    [DualKeyLookupIgnore]
    [OnePageVisibleWhenCount(1)]
    public enum AddEditDeleteMore
    {
        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Add)]
        [OnePageVisibleWhenCount(0)]
        Add,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Edit)]
        [OnePageVisibleWhenCount(1, 1, Selected = true)]
        Edit,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.Delete)]
        [OnePageVisibleWhenCount(1, Selected = true)]
        Delete,

        [OnePageGlyph<StdOnePageIcons>(StdOnePageIcons.EllipsisHorizontal)]
        More,
    }

}

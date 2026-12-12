using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using IVSoftware.Portable;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Enums
{
    [CssName("onepage-icons")]
    public enum StdOnePageIcons
    {
        [CssName("add")]
        Add,

        [CssName("delete")]
        Delete,

        [CssName("edit")]
        Edit,

        [CssName("ellipsis-horizontal")]
        EllipsisHorizontal,

        [CssName("ellipsis-vertical")]
        EllipsisVertical,

        [CssName("filter")]
        Filter,

        [CssName("menu")]
        Menu,

        [CssName("search")]
        Search,

        [CssName("settings")]
        Settings,

        [CssName("checked")]
        Checked,

        [CssName("unchecked")]
        Unchecked,

        [CssName("eye")]
        Eye,

        [CssName("eye-off")]
        EyeOff,

        [CssName("help-circled")]
        HelpCircled,

        [CssName("help-circled-alt")]
        HelpCircledAlt,

        [CssName("doc-empty")]
        DocEmpty,

        [CssName("doc")]
        Doc,

        [CssName("doc-new")]
        DocNew,

        [CssName("barcode")]
        Barcode,

        [CssName("qrcode")]
        Qrcode
    }

}

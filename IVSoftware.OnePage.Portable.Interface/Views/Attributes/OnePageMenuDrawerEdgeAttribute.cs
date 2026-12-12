using IVSoftware.OnePage.Portable.Interface.Clickables;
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

namespace IVSoftware.OnePage.Portable.Interface.Views.Attributes
{
    /// <summary>
    /// Declares the presentation edge for an enum-configured menu drawer.
    /// </summary>
    [AttributeUsage(AttributeTargets.Enum)]
    public class OnePageMenuDrawerEdgeAttribute(MenuDrawerEdge edge) : OnePageAttribute
    {
        /// <summary>
        /// Exposes the declared menu drawer edge.
        /// </summary>
        public MenuDrawerEdge Edge => edge;
    }

}

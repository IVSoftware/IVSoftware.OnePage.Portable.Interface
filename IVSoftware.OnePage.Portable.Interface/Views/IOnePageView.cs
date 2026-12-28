using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Interface.Views
{
    public interface IOnePageView
        : IOnePageMappable
    {
        bool IsVisible { get; set; }

#if false || AFTER_261228
        uint BackgroundColor { get; set; }
        int[4] Padding { get; set; }
        int[4] Margin { get; set; }
        bool IsEnabled { get; set; }
#endif
    }
}

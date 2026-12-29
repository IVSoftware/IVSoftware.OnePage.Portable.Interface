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

#if false || AFTER_261228_CONFORM_TO_TEA
        bool IsEnabled { get; set; }
        IColorTEA BackgroundColor { get; set; }
        IThicknessTEA Padding { get; set; }
        IThicknessTES Margin { get; set; }
#endif

        Enum? PanRight { get; set; }
        Enum? PanLeft { get; set; }
        IOnePageCarouselSource Carousel { get; }
    }
}

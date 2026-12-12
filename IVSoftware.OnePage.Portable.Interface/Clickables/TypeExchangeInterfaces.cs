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
    public interface IOnePageButtonTEA : IOnePageTypeExchangeAbstraction
    {
        [OnePageTypeExchangeAbstraction<IOnePageButton>(nameof(IOnePageButton.IsVisible), hasNativeBinding: true)]
        bool IsVisible { get; set; }
    }

}

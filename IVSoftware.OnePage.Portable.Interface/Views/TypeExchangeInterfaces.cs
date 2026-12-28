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
    public interface IOnePageViewTEA : IOnePageTypeExchangeAbstraction
    {
        [OnePageTypeExchangeAbstraction<IOnePageView>(nameof(IOnePageView.IsVisible), hasNativeBinding: true)]
        bool IsVisible { get; set; }
    }

    public interface IOnePageStatusBarTEA : IOnePageTypeExchangeAbstraction
    {
        [OnePageTypeExchangeAbstraction<IOnePageStatusBar>(nameof(IOnePageStatusBar.Text), hasNativeBinding: true)]
        string Text { get; set; }

        [OnePageTypeExchangeAbstraction<IOnePageStatusBar>(nameof(IOnePageStatusBar.IsVisible), hasNativeBinding: true)]
        bool IsVisible { get; set; }
    }
    public interface IOnePageLabelTEA : IOnePageTypeExchangeAbstraction
    {
        [OnePageTypeExchangeAbstraction<IOnePageLabel>(nameof(IOnePageLabel.Text), hasNativeBinding: true)]
        string Text { get; set; }

        [OnePageTypeExchangeAbstraction<IOnePageLabel>(nameof(IOnePageLabel.IsVisible), hasNativeBinding: true)]
        bool IsVisible { get; set; }
    }

}

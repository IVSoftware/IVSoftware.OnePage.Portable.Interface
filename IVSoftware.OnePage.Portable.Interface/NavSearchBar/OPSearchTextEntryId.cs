using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using IVSoftware.Portable;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using TextChangedEventArgs = IVSoftware.OnePage.Portable.Interface.Views.Events.TextChangedEventArgs;

namespace IVSoftware.OnePage.Portable.Interface.NavSearchBar
{
    [OnePage<IOnePageSearchTextEntry>]
    public enum OPSearchTextEntryId { Create, }

}

using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.ComponentModel;

namespace IVSoftware.OnePage.Portable.Interface.Deck
{
    public enum OPDeckHostId { Create, }

    public interface IOPDeckHost
    : IOnePageMappable
    { }

}

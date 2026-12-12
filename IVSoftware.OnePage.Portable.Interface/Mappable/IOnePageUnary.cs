using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using IVSoftware.Portable.Common.Attributes;

namespace IVSoftware.OnePage.Portable.Interface.Mappable
{
    [Probationary]
    public interface IOnePageUnary
        : IOnePageMappable
        , IOnePagePortableContext
        , IOnePagePlatformContext
    {
    }

}

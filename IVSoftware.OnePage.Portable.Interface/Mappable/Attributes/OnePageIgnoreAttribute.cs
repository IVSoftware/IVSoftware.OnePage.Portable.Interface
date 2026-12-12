using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
    public sealed class OnePageIgnoreAttribute : OnePageAttribute { }

}

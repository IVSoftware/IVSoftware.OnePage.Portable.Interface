using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using IVSoftware.Portable.Disposable;
using System.Collections.Generic;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.PCI
{
    /// <summary>
    /// Identifies the endpoint that first claimed a synchronous property-change epoch.
    /// </summary>
    public enum Provenance
    {
        Bindable, 
        Native,
        Portable,
        Platform,
    }

    /// <summary>
    /// Names shared context entries retained for the current property-change epoch.
    /// </summary>
    public enum StdProvenanceDictionaryValue
    {
        LastNativeUpdateValue,

        RaiseConfigurationChanged,
    }

}

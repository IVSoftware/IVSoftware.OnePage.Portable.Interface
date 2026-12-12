using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// Identifies metadata interpreted by the portable OnePage foundation.
    /// </summary>
    public abstract class OnePageAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Enum | AttributeTargets.Class | AttributeTargets.Field)]
    public sealed class OnePageAttribute<T> : OnePageAttribute 
    {
        public OnePageAttribute()
        {
            Type = typeof(T);
        }

        public Type Type { get; }
    }

}

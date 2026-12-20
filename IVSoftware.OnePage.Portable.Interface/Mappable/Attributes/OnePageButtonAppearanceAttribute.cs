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
    public enum OnePageButtonAppearance
    {
        Button,
        Link,
        GlyphOnLeft,
    }

    [AttributeUsage(AttributeTargets.Enum, AllowMultiple = false, Inherited = false)]
    public class OnePageButtonAppearanceAttribute : OnePageAttribute
    {
        public OnePageButtonAppearanceAttribute(OnePageButtonAppearance style)
        {
            Style = style;
        }

        public OnePageButtonAppearance Style { get; }
    }

}

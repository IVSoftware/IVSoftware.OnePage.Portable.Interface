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
    public class OnePageGuidanceAttribute(string guidance, string? description = null) : OnePageAttribute
    {
        public string Guidance => guidance;

        public string Description => description ?? string.Empty;
    }
    public class OnePageSnippetGuidanceAttribute(string guidance, string? description = null) : OnePageAttribute
    {
        public string Guidance => guidance;

        public string Description => description ?? string.Empty;
    }

    public class OnePageGuidanceAttribute<T>(T guidance, string? description = null) : Attribute
    {
        public T Guidance => guidance;

        public string Description => description ?? string.Empty;
    }
}

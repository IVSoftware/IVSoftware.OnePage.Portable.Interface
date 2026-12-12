using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System;

namespace IVSoftware.OnePage.Portable.Interface.Views.Attributes
{
    /// <summary>
    /// Identifies a portable template declaration without selecting a platform view.
    /// </summary>
    public abstract class OnePageTemplateAttribute : OnePageAttribute
    {
        public abstract Type Template { get; }
    }

    /// <summary>
    /// Names the template identity that a platform presentation may realize.
    /// </summary>
    public class OnePageTemplateAttribute<T> : OnePageTemplateAttribute
    {
        public override Type Template => typeof(T);
    }
}

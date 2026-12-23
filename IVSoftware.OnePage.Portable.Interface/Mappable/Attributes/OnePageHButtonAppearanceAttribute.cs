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
    /// Styles the horizontal content of a non-square button, regardless of stack orientation.
    /// </summary>
    /// <remarks>
    /// GlyphPlusText places the glyph on the left unless GlyphOnRight is also set.
    /// GlyphOnRight alone leaves the caption text-only.
    /// </remarks>
    [Flags]
    [AgentSkill("Always declare individual flag values using hexadecimal literals.",
        "Use only enough leading zeros to left-justify the values in use.")]
    public enum OnePageHButtonAppearance
    {
        Button = 0x0,
        Link = 0x1,
        GlyphPlusText = 0x2,
        GlyphOnRight = 0x4,
    }

    [AttributeUsage(AttributeTargets.Enum, AllowMultiple = false, Inherited = false)]
    public class OnePageHButtonAppearanceAttribute : OnePageAttribute
    {
        public OnePageHButtonAppearanceAttribute(OnePageHButtonAppearance style)
        {
            Style = style;
        }

        public OnePageHButtonAppearance Style { get; }
    }

}

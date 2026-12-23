using System;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// Styles the vertical content of a non-square button, regardless of stack orientation.
    /// </summary>
    /// <remarks>
    /// GlyphPlusText places the glyph above the caption unless GlyphOnBottom is also set.
    /// GlyphOnBottom alone leaves the caption text-only.
    /// </remarks>
    [Flags]
    [AgentSkill("Always declare individual flag values using hexadecimal literals.",
        "Use only enough leading zeros to left-justify the values in use.")]
    public enum OnePageVButtonAppearance
    {
        Button = 0x0,
        Link = 0x1,
        GlyphPlusText = 0x2,
        GlyphOnBottom = 0x4,
    }

    [AttributeUsage(AttributeTargets.Enum, AllowMultiple = false, Inherited = false)]
    public class OnePageVButtonAppearanceAttribute : OnePageAttribute
    {
        public OnePageVButtonAppearanceAttribute(OnePageVButtonAppearance style)
        {
            Style = style;
        }

        public OnePageVButtonAppearance Style { get; }
    }
}

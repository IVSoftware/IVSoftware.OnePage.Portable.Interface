using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using IVSoftware.Portable;
using System;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// Declares a glyph using its enum type and value while retaining the shared glyph attribute contract.
    /// </summary>
    [OnePageGuidance("For a missing MAUI glyph, verify the GlyphProvider reference, MauiFont item and startup font registration.",
        "Match the AddFont alias to the glyph enum's CSS font name and embed config.json in the enum's assembly.")]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class OnePageGlyphAttribute<TGlyph> : OnePageGlyphAttribute
        where TGlyph : struct, Enum
    {
        /// <summary>
        /// Resolves the font family and member CSS name from the declared enum type and value.
        /// </summary>
        public OnePageGlyphAttribute(TGlyph glyph)
        {
            Glyph = glyph;
            FontFamily = typeof(TGlyph).ToCssFontName();
            GlyphName = glyph.GetCssNameAttribute()?.Name ?? glyph.ToString();
        }

        public OnePageGlyphAttribute(TGlyph glyph, bool isChecked) : this(glyph) => IsChecked = isChecked;

        public OnePageGlyphAttribute(char literal, bool isChecked) : this(literal) => IsChecked = isChecked;

        public OnePageGlyphAttribute(char literal)
        {
            Symbol = literal;
            Glyph = (GlyphLiteral)literal;
        }

        /// <summary>
        /// Retains the catalog owner independently of the decorated OnePage identity.
        /// </summary>
        public override Type GlyphType => typeof(TGlyph);

        public char Symbol { get; }
    }

}

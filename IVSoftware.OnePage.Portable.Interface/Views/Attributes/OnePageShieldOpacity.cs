using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Interface.Views.Attributes
{
    /// <summary>
    /// Declares input-shield opacity clamped to [0, 1], treating NaN as fully opaque.
    /// </summary>
    public class OnePageShieldOpacityAttribute(double opacity) : OnePageAttribute
    {
        public double Opacity { get; } =
            double.IsNaN(opacity) ? 1 : Math.Min(1, Math.Max(opacity, 0));
    }
}

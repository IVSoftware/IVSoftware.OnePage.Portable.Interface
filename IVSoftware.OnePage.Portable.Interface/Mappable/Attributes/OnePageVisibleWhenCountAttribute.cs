using System;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>Inclusive item count range. A member overrides the enum default.</summary>
    [AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field)]
    public sealed class OnePageVisibleWhenCountAttribute : OnePageAttribute
    {
        public OnePageVisibleWhenCountAttribute(int minimum, int maximum = int.MaxValue)
        {
            Minimum = minimum;
            Maximum = maximum;
        }

        public int Minimum { get; }
        public int Maximum { get; }
    }
}

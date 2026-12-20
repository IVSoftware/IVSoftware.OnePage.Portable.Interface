using System;
using System.Collections.Generic;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// Identifies a coding convention demonstrated by the annotated declaration.
    /// </summary>
    /// <remarks>
    /// Preserve the convention when editing the declaration and use it as a
    /// reference for similar code. This annotation grants no editing permission.
    /// </remarks>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
    internal class IVSCodeStyleAttribute : Attribute
    {
        public IVSCodeStyleAttribute(string style, params string[] guidance)
        {
            Style = style;
            Guidance = guidance == null || guidance.Length == 0
                ? Array.Empty<string>()
                : Array.AsReadOnly((string[])guidance.Clone());
        }

        /// <summary>
        /// Names the coding convention to follow.
        /// </summary>
        public string Style { get; }

        /// <summary>
        /// Preserves the maintainer's additional style guidance in declaration order.
        /// </summary>
        public IReadOnlyList<string> Guidance { get; }
    }

    /// <summary>
    /// Classifies a coding convention using the owning domain's style enum.
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
    internal sealed class IVSCodeStyleAttribute<TStyle> : IVSCodeStyleAttribute
        where TStyle : struct, Enum
    {
        public IVSCodeStyleAttribute(TStyle style, params string[] guidance)
            : base(style.ToString(), guidance)
        {
            Category = style;
        }

        /// <summary>
        /// Preserves the enum identity for grouping examples of the same convention.
        /// </summary>
        public TStyle Category { get; }
    }
}

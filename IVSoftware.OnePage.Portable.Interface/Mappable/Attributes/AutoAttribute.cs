using System;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// Declares whether an enum represents automatic OnePage IDs.
    /// </summary>
    /// <remarks>
    /// Use [Auto(false)] for explicitly assigned IDs, including unnamed numeric values.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Enum, AllowMultiple = false, Inherited = false)]
    public sealed class AutoAttribute : OnePageAttribute
    {
        /// <summary>
        /// Records the enum's explicit auto-ID policy.
        /// </summary>
        public AutoAttribute(bool isAuto) => IsAuto = isAuto;

        /// <summary>
        /// Gets the declared policy independently of the enum's names and numeric values.
        /// </summary>
        public bool IsAuto { get; }
    }
}

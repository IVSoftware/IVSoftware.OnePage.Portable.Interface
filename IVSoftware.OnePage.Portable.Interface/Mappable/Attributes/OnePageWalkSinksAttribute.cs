using System;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// Controls ancestor walking; member declarations override enum declarations and omission permits walking.
    /// </summary>
    [AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
    public sealed class OnePageWalkSinksAttribute : OnePageAttribute
    {
        /// <summary>
        /// Declares whether this enum or member permits the normal ancestor walk.
        /// </summary>
        public OnePageWalkSinksAttribute(bool enabled = true) => Enabled = enabled;

        /// <summary>
        /// Permits walking; false suppresses the walk without consuming the local input event.
        /// </summary>
        public bool Enabled { get; }
    }
}

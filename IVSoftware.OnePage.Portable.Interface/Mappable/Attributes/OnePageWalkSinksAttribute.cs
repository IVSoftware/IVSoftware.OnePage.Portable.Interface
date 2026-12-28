using System;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// A member's scope overrides its enum's scope. Omission permits ascent.
    /// </summary>
    [AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
    public sealed class OnePageWalkSinksAttribute : OnePageAttribute
    {
        /// <summary>
        /// Declares how far the source may deliver its transaction.
        /// </summary>
        public OnePageWalkSinksAttribute(WalkScope scope = WalkScope.Ancestors) => Scope = scope;

        /// <summary>
        /// Gets the declared reach of the transaction.
        /// </summary>
        public WalkScope Scope { get; }
    }
}

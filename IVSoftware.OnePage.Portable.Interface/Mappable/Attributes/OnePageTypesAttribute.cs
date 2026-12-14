using System;
using System.Collections.Generic;
using System.Linq;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// Declares types or contracts required on the OnePage identity's XOP.
    /// </summary>
    /// <remarks>
    /// Every declared type is required; entries are not ordered alternatives.
    /// Multiple annotations combine typed and unilateral requirements on the same declaration.
    /// Names express unilateral contracts without compile-time type references.
    /// Plural resolution is deferred pending the Prisma unilateral-contract TEA design.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field | AttributeTargets.Interface, Inherited = false, AllowMultiple = true)]
    public class OnePageTypesAttribute : OnePageAttribute
    {
        /// <summary>
        /// Declares all compile-time types or contracts required on the XOP.
        /// </summary>
        public OnePageTypesAttribute(Type type, params Type[] types)
        {
            // Snapshot every requirement so callers cannot alter the declaration.
            Types = Array.AsReadOnly(new[] { type }.Concat(types).ToArray());
        }

        /// <summary>
        /// Declares all required runtime types by name without compile-time references.
        /// </summary>
        public OnePageTypesAttribute(string name, params string[] names)
        {
            // Retain all names without resolving or loading their types.
            Names = Array.AsReadOnly(new[] { name }.Concat(names).ToArray());
        }

        /// <summary>
        /// Gets the compile-time requirements, or an empty list for name-only declarations.
        /// </summary>
        public IReadOnlyList<Type> Types { get; } = Array.Empty<Type>();

        /// <summary>
        /// Gets the unilateral type names, or an empty list for typed declarations.
        /// </summary>
        public IReadOnlyList<string> Names { get; } = Array.Empty<string>();
    }
}

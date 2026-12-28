using System;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>Identifies the menu card indicator independently of the destination contract.</summary>
    public enum OnePageMenuItemStyle
    {
        Chevron,
        Ellipsis,
    }

    /// <summary>
    /// Declares a type or contract required on the OnePage identity's XOP.
    /// </summary>
    /// <remarks>
    /// A name expresses a unilateral contract without a compile-time type reference.
    /// This attribute retains the declaration; runtime resolution is separate.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field | AttributeTargets.Interface, Inherited = false, AllowMultiple = false)]
    public class OnePageTypeAttribute : OnePageAttribute
    {
        /// <summary>
        /// Supports typed declarations supplied by derived attributes.
        /// </summary>
        protected OnePageTypeAttribute()
        {
        }

        /// <summary>
        /// Declares a required runtime type by name without a compile-time reference.
        /// </summary>
        public OnePageTypeAttribute(string name)
        {
            // Retain the unilateral declaration without resolving or loading its type.
            Name = name;
        }

        /// <summary>
        /// Gets the compile-time type, or null for a name-only declaration.
        /// </summary>
        public virtual Type? Type => null;

        /// <summary>
        /// Gets the unilateral type name, or null for a typed declaration.
        /// </summary>
        public string? Name { get; }

        /// <summary>When unspecified, the menu card uses its normal presentation.</summary>
        public OnePageMenuItemStyle? MenuItemStyle { get; protected set; }
    }

    /// <summary>
    /// Supplies the compile-time type or contract required on the OnePage identity's XOP.
    /// </summary>
    public class OnePageTypeAttribute<T> : OnePageTypeAttribute
    {
        public OnePageTypeAttribute() { }

        public OnePageTypeAttribute(OnePageMenuItemStyle menuItemStyle) => MenuItemStyle = menuItemStyle;

        /// <summary>
        /// Gets the type supplied by the generic declaration.
        /// </summary>
        public override Type Type => typeof(T);
    }
}

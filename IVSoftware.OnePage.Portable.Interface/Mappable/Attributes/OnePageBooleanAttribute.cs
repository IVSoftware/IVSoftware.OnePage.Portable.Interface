using System;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// Declares an enum member's Boolean value independently of its numeric value.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
    public sealed class OnePageBooleanAttribute : OnePageAttribute
    {
        public OnePageBooleanAttribute(bool value)
        {
            Value = value;
        }

        /// <summary>
        /// Only an explicit true opts the member in.
        /// </summary>
        public bool Value { get; }
    }

    /// <summary>
    /// Determines how active flags contribute to a Boolean result.
    /// </summary>
    public enum OnePageBooleanPolicy
    {
        /// <summary>
        /// Every active bit must be explicitly true.
        /// </summary>
        AnyFalseIsFalse,

        /// <summary>
        /// One explicitly true active bit is sufficient.
        /// </summary>
        AnyTrueIsTrue,
    }

    /// <summary>
    /// Enables Boolean resolution of flags when the exact value has no annotation.
    /// </summary>
    [AttributeUsage(AttributeTargets.Enum, AllowMultiple = false, Inherited = false)]
    public sealed class OnePageBooleanFlagsAttribute : OnePageAttribute
    {
        public OnePageBooleanFlagsAttribute(
            OnePageBooleanPolicy policy = OnePageBooleanPolicy.AnyFalseIsFalse)
        {
            Policy = policy;
        }

        /// <summary>
        /// Determines whether a false flag vetoes a true flag.
        /// </summary>
        public OnePageBooleanPolicy Policy { get; }
    }
}

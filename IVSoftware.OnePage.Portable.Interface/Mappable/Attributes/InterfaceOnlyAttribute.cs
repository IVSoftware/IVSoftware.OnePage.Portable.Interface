using System;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// Requires an interface type argument at analyzer-checked generic call sites.
    /// </summary>
    /// <remarks>
    /// Generic forwarding parameters must carry the same marker. The attribute
    /// describes a build-time contract; runtime guards remain the API's responsibility.
    /// </remarks>
    [AttributeUsage(AttributeTargets.GenericParameter, AllowMultiple = false, Inherited = false)]
    public sealed class InterfaceOnlyAttribute : Attribute
    {
    }
}

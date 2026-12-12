using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
namespace IVSoftware.OnePage.Portable.Interface.Mappable.Common
{
    /// <summary>
    /// End User Developer contract violations.
    /// </summary>
    public class EUDContractException : InvalidOperationException
    {
        public EUDContractException(string message)
            : base(message) { }
    }
}

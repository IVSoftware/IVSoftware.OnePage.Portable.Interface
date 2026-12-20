using IVSoftware.Portable.Xml.Linq;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Interface.Mappable;

/// <summary>
/// Provisions the XBoundObject DKL contract with OP identity
/// </summary>
public interface IOnePageDualKeyLookup 
    : IOnePageMappable
    , IDualKeyLookup
{
    bool Remove(XElement key);
    bool Remove(Enum key);

    /// <summary>
    /// Unambiguous (non-dualistic) Count property
    /// </summary>
    new int Count { get; }
}

using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Interface.Mappable;

/// <summary>
/// Exposes the published XBoundObject lookup through the existing OnePage contract.
/// </summary>
public interface IOnePageDualKeyLookup : IDualKeyLookup
{
    new int Count { get; }
    IEnumerable<Enum> EnumKeys { get; }
    event EventHandler<BeforeModifyMappingCancelEventArgs> BeforeModifyMapping;
}

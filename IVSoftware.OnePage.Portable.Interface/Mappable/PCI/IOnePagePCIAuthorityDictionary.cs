using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using IVSoftware.Portable.Disposable;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.PCI;

/// <summary>
/// Exposes the shared per-property authority providers without owning their implementation.
/// </summary>
public interface IOnePagePCIAuthorityDictionary
{
    /// <summary>
    /// Retains one provider for each property throughout the portable peer's lifetime.
    /// </summary>
    AuthorityEpochProvider<Provenance> this[string propertyName] { get; }
}

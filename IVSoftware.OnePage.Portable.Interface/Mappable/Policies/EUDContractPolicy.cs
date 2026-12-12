using IVSoftware.OnePage.Portable.Interface.Mappable.Common;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using System.ComponentModel;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Common.Exceptions;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Policies
{

/// <summary>
/// Declares the end-user developer contract violations enforced by OnePage.
/// </summary>
[Policy(typeof(EUDContractException))]
public enum EUDContractPolicy
{
    [Description("The framework is required to provide an instance of this component on demand.")]
    [PolicyEnforcement(ThrowOrAdvise.ThrowHard)]
    OnDemandFailure,

    [Description("Illegal attempt to modify an immutable property after initialization.")]
    [PolicyEnforcement(ThrowOrAdvise.ThrowHard)]
    ImmutableViolation,

    [Description("The OnePageId is missing or uninitialized")]
    [PolicyEnforcement(ThrowOrAdvise.ThrowHard)]
    IdError,
}

}

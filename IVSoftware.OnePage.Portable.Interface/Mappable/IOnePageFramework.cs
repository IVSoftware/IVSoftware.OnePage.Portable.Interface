using System;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.Portable.Common.Attributes;

namespace IVSoftware.OnePage.Portable.Interface.Mappable;

/// <summary>
/// Exposes the shared OnePage model, state, and synchronous event dispatch through a portable contract.
/// </summary>
/// <remarks>
/// The application framework retains one model root and one owner for its process lifetime.
/// Model availability does not establish configuration or view readiness.
/// </remarks>
[Probationary("Contract for an instance class to service the static Framework identity.")]
internal interface IOnePageFramework
{
    /// <summary>
    /// Exposes the canonical model root without replacing it during configuration or navigation.
    /// </summary>
    XElement Model { get; }

    /// <summary>
    /// Gets or changes the framework's current resource readiness state.
    /// </summary>
    FrameworkState FrameworkState { get; set; }

    /// <summary>
    /// Adds an enum declaration hierarchy to the canonical model and returns its deck node.
    /// </summary>
    XElement AddDeck<TDeck>() where TDeck : struct;

    /// <summary>
    /// Allocates the next value from the framework's shared temporary identity sequence.
    /// </summary>
    uint GetAutoIncrementUINT();

    /// <summary>
    /// Receives framework broadcasts after the dedicated handler has run.
    /// </summary>
    event EventHandler? FrameworkEventRaised;

    /// <summary>
    /// Dispatches arguments synchronously and returns the same instance after subscribers run.
    /// </summary>
    /// <remarks>
    /// The sender is passed through unchanged and may carry an implementation-specific event identity.
    /// An object sender keeps this contract independent of concrete Mappable event types.
    /// </remarks>
    T RaiseEvent<T>(object? sender, T args, [CallerMemberName] string? caller = null) where T : EventArgs;
}

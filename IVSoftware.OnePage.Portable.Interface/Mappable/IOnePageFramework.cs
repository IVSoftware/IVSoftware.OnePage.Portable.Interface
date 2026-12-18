using System;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;

namespace IVSoftware.OnePage.Portable.Interface.Mappable;

/// <summary>
/// Exposes the shared OnePage model, state, and synchronous event dispatch through a portable contract.
/// </summary>
/// <remarks>
/// The application framework retains one model root and one owner for its process lifetime.
/// Model availability does not establish configuration or view readiness.
/// </remarks>
public interface IOnePageFramework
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
    /// Reports whether framework reactions to XML changes are suspended.
    /// </summary>
    bool IsSuspendObjectChanges { get; }

    /// <summary>
    /// Adds an enum declaration hierarchy to the canonical model and returns its deck node.
    /// </summary>
    XElement AddDeck<TDeck>() where TDeck : struct;

    /// <summary>
    /// Allocates the next value from the framework's shared temporary identity sequence.
    /// </summary>
    uint GetAutoIncrementUINT();

    /// <summary>
    /// Registers the first dedicated handler for an exact event-argument type.
    /// </summary>
    /// <remarks>
    /// Registrations last for the framework lifetime; later registrations for the same type leave the first unchanged.
    /// Dedicated handlers run before general subscribers.
    /// </remarks>
    void RegisterEventHandler((Type ArgumentType, EventHandler Handler) registration);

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

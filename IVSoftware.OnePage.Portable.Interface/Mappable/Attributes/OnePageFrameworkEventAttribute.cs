using System;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// Declares one framework-event opt-in while retaining its enum type and value.
    /// </summary>
    /// <remarks>
    /// Multiple declarations are allowed on classes, enum types, and enum members.
    /// Read the collection with GetOnePageAttributes rather than the singular reader.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Enum | AttributeTargets.Field, Inherited = false, AllowMultiple = true)]
    public abstract class OnePageFrameworkEventAttribute : OnePageAttribute
    {
        /// <summary>
        /// Retains the declared event identity for consumers of any event enum.
        /// </summary>
        protected OnePageFrameworkEventAttribute(Enum eventId) => EventId = eventId;

        /// <summary>
        /// Identifies the event without reducing it to an integer or caption.
        /// </summary>
        public Enum EventId { get; }
    }

    /// <summary>
    /// Opts into one framework event using its declaring enum type and member.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Enum | AttributeTargets.Field, Inherited = false, AllowMultiple = true)]
    public sealed class OnePageFrameworkEventAttribute<TEvent> : OnePageFrameworkEventAttribute
        where TEvent : struct, Enum
    {
        /// <summary>
        /// Declares one event; repeat the attribute to declare additional events.
        /// </summary>
        public OnePageFrameworkEventAttribute(TEvent eventId) : base(eventId) { }
    }
}

using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using System;
using System.Collections.Generic;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    public enum AgentGuidance
    {
        /// <summary>
        /// Invariantly preserve the annotated code. Report any attempts to change it.
        /// </summary>
        ExplicitlyNotApproved,

        /// <summary>
        /// Obtain the maintainer's explicit approval for the proposed change before editing.
        /// </summary>
        AskForApproval,

        /// <summary>
        /// Exercise judgment on in-scope edits while honoring applicable approval requirements.
        /// </summary>
        /// <remarks>
        /// Obtain the maintainer's explicit approval before acting on critical safety or security issues.
        /// </remarks>
        ApprovedForNonCriticalChanges,
    }

    /// <summary>
    /// Records the maintainer's guidance on what may change in the annotated declaration.
    /// </summary>
    /// <remarks>
    /// Guidance applies to the annotated declaration and respects existing approval requirements.
    /// </remarks>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = false, Inherited = false)]
    public sealed class AgentAttribute : OnePageAttribute
    {
        public AgentAttribute(AgentGuidance guidance)
            : this(guidance, Array.Empty<string>())
        {
        }

        public AgentAttribute(string guidance)
            : this(guidance, Array.Empty<string>())
        {
        }

        /// <summary>
        /// Text alone retains the existing ExplicitlyNotApproved policy.
        /// </summary>
        public AgentAttribute(string guidance, params string[] moreGuidance)
        {
            Guidance = AgentGuidance.ExplicitlyNotApproved;
            var notes = new string[1 + (moreGuidance?.Length ?? 0)];
            notes[0] = guidance;
            moreGuidance?.CopyTo(notes, 1);
            Notes = Array.AsReadOnly(notes);
        }

        public AgentAttribute(AgentGuidance guidance, params string[] moreGuidance)
        {
            Guidance = guidance;
            Notes = moreGuidance == null || moreGuidance.Length == 0
                ? Array.Empty<string>()
                : Array.AsReadOnly((string[])moreGuidance.Clone());
        }

        /// <summary>
        /// Gets the maintainer's change guidance.
        /// </summary>
        public AgentGuidance Guidance { get; }

        /// <summary>
        /// Gets all guidance text in declaration order, including the first string.
        /// </summary>
        public IReadOnlyList<string> Notes { get; }
    }
}

using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable.Common.Attributes;

namespace IVSoftware.OnePage.Portable.Mappable.Agent
{
    /// <summary>
    /// Identifies lessons attached to OnePage declarations for coding agents.
    /// </summary>
    [NotFlags]
    [AgentSkill("Treat each skill as a discrete value.",
        "NotFlags declares that flag tests are inappropriate. Enforcement belongs to the consumer.")]
    public enum OnePageAgentSkill
    {
        /// <summary>
        /// Describes the one-time readiness signal on a portable component.
        /// </summary>
        AwaitableReadiness,

        /// <summary>
        /// Uses clipboard helpers to author reviewed regression-test limits.
        /// </summary>
        /// <remarks>
        /// - The reviewed expected values and assertions define regression behavior.
        /// - Preserve debugger guards and obtain explicit clipboard access before
        ///   running these verifications; helper calls can overwrite clipboard contents.
        /// - Resolve permission instead of omitting tests or weakening assertions.
        /// - Review generated limits; never regenerate a baseline merely to pass a failure.
        /// </remarks>
        [AgentSkill<OnePageAgentSkill>(OnePageAgentSkill.ClipboardTestLimitAuthoring,
            "Obtain permission before a verification helper overwrites clipboard contents. Preserve debugger guards.",
            "Review expected values independently. Keep the assertions intact when a regression fails.")]
        ClipboardTestLimitAuthoring,

        /// <summary>
        /// Covers discovery and attachment of native peers for portable child controls.
        /// </summary>
        Subcomponents,

        /// <summary>
        /// Starts at IOnePageMappable and follows a portable decision into its platform presentation.
        /// </summary>
        OnePageArchitecture
    }
}

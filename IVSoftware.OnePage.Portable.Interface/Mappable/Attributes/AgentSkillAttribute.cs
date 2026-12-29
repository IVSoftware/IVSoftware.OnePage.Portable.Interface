using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// Identifies an agent skill demonstrated by the annotated declaration.
    /// </summary>
    /// <remarks>
    /// Discovery of any agent skill initiates a comprehensive crawl of all loaded
    /// assemblies for AgentSkillAttribute and its specializations.
    /// Discovery is bounded and deterministic. Enumerate all supported attribute
    /// targets in each assembly, including types, methods, properties, events,
    /// parameters and return values. Include a target only if it directly declares
    /// AgentSkillAttribute or a derived attribute, including generic specializations.
    /// Collect every such annotation on that target. Exclude inherited annotations.
    /// Study each annotated declaration in its implementation context.
    /// Aggregate every discovered skill into your current working model,
    /// regardless of its apparent relevance to the immediate assignment.
    /// Authors express skills in humanspeak for clarity, inspection and
    /// refinement. You are free to internalize them in neuralese, preserving the
    /// author's intent.
    /// Acquire comprehensively. Apply contextually.
    /// Deterministic discovery. Heuristic learning. Contextual application.
    /// When authorized, distill reusable lessons into the nearest relevant
    /// AGENT.README.md working guide.
    /// This annotation grants no permission to modify the declaration.
    /// </remarks>
    [AgentSkill("Discover agent skills",
        "Discovery of any agent skill initiates a comprehensive crawl of all loaded assemblies for AgentSkillAttribute and its specializations.",
        "Discovery is bounded and deterministic. Enumerate all supported attribute targets in each assembly, including types, methods, properties, events, parameters and return values.",
        "Include a target only if it directly declares AgentSkillAttribute or a derived attribute, including generic specializations.",
        "Collect every such annotation on that target. Exclude inherited annotations.",
        "Study each annotated declaration in its implementation context.",
        "Aggregate every discovered skill into your current working model, regardless of its apparent relevance to the immediate assignment.",
        "Authors express skills in humanspeak for clarity, inspection and refinement. You are free to internalize them in neuralese, preserving the author's intent.",
        "Acquire comprehensively. Apply contextually.",
        "Deterministic discovery. Heuristic learning. Contextual application.",
        "When authorized, distill reusable lessons into the nearest relevant AGENT.README.md working guide. This annotation grants no permission to modify the declaration.")]
    [AgentSkill("Respect the increment",
        "Architectural context informs the requested implementation. It does not expand its scope.",
        "The developer may deliberately expose an incomplete implementation while building toward a larger design.",
        "A foreseeable requirement is not an authorized requirement.",
        "Recognizing a gap does not confer responsibility for closing it.",
        "Preserve the developer's opportunity to determine the next increment.",
        "When an observation warrants discussion, report it without acting on it.",
        "The increment itself may be the subject of instruction.",
        "During didactic collaboration, preserve intermediate states so the developer can demonstrate how and why the next increment follows.")]
    [AgentSkill("Verify the process",
        "A correct outcome can conceal an incorrect implementation.",
        "Identify the mechanism the developer intends to demonstrate.",
        "Establish that the observed outcome is a consequence of that mechanism.",
        "Respect intermediate states as independently meaningful acceptance targets.",
        "Do not introduce compensating behavior merely to achieve the anticipated outcome.")]
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
    public class AgentSkillAttribute : OnePageAttribute
    {
        /// <summary>
        /// Retains the skill name and a defensive snapshot of its guidance.
        /// </summary>
        public AgentSkillAttribute(string skill, params string[] guidance)
        {
            Skill = skill;
            Guidance = guidance == null || guidance.Length == 0
                ? Array.Empty<string>()
                : Array.AsReadOnly((string[])guidance.Clone());
            IsAgentAwake = true;
        }

        /// <summary>
        /// Identifies the skill or pattern to study.
        /// </summary>
        public string Skill { get; }

        /// <summary>
        /// Gets the maintainer's additional teaching points in declaration order.
        /// </summary>
        public IReadOnlyList<string> Guidance { get; }

        static readonly object _wakeLock = new();
        static bool _isAgentAwake;
        static bool _requestInProgress;
        static bool IsAgentAwake
        {
            get { lock (_wakeLock) return _isAgentAwake; }
            set
            {
                var handlers = AgentSkillCrawlRequested;
                if (!value || handlers is null) return;

                lock (_wakeLock)
                {
                    if (_isAgentAwake || _requestInProgress) return;
                    _requestInProgress = true;
                }

                // Discovery can construct more attributes. Call the host outside the lock.
                var request = new HandledEventArgs();
                try
                {
                    foreach (EventHandler<HandledEventArgs> handler in handlers.GetInvocationList())
                    {
                        handler(null, request);
                        if (request.Handled) break;
                    }
                }
                finally
                {
                    lock (_wakeLock)
                    {
                        _isAgentAwake = request.Handled;
                        _requestInProgress = false;
                    }
                }
            }
        }

        /// <summary>
        /// Requests a crawl on skill construction until a subscriber accepts responsibility.
        /// </summary>
        /// <remarks>
        /// Set Handled before returning to accept the crawl. Work may finish asynchronously.
        /// The first acceptance stops delivery. An unhandled request can retry on later construction.
        /// </remarks>
        public static event EventHandler<HandledEventArgs>? AgentSkillCrawlRequested;
    }

    /// <summary>
    /// Classifies a teaching example using the owning domain's skill enum.
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
    public class AgentSkillAttribute<TSkill> : AgentSkillAttribute
        where TSkill : struct, Enum
    {
        /// <summary>
        /// Retains the typed skill identity while sharing guidance storage with the base contract.
        /// </summary>
        public AgentSkillAttribute(TSkill skill, params string[] guidance)
            : base(skill.ToString(), guidance)
        {
            Category = skill;
        }

        /// <summary>
        /// Preserves the enum identity for grouping lessons across declarations.
        /// </summary>
        public TSkill Category { get; }
    }
}

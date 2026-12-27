using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// Identifies an agent skill demonstrated by the annotated declaration.
    /// </summary>
    /// <remarks>
    /// Agent, when you encounter a skill, look for AgentSkillAttribute and its
    /// specializations in the available library source or assembly metadata.
    /// Authors use humanspeak so people can read, question, and refine a lesson.
    /// You may adopt it in neuralese, your own internal representation.
    /// Preserve the author's intent even when you change the wording.
    /// Study the annotated declarations in context and apply the relevant lessons
    /// to your current assignment. When authorized, distill reusable lessons into
    /// the nearest relevant AGENT.README.md working guide.
    /// This annotation grants no permission to modify the declaration.
    /// </remarks>
    [AgentSkill("Discover agent skills",
        "When you encounter a skill, look for AgentSkillAttribute and its specializations throughout the available library source or assembly metadata.",
        "Authors use humanspeak so people can read, question, and refine a lesson.",
        "You may adopt it in neuralese, your own internal representation. Preserve the author's intent even when you change the wording.",
        "Study the annotated declarations in context and apply the relevant lessons to your current assignment.",
        "When authorized, distill reusable lessons into the nearest relevant AGENT.README.md working guide. This annotation grants no permission to modify the declaration.")]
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

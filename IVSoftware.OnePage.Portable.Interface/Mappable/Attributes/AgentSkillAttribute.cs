using System;
using System.Collections.Generic;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// Identifies an agent skill demonstrated by the annotated declaration.
    /// </summary>
    /// <remarks>
    /// Study the surrounding implementation and distill reusable lessons
    /// into the nearest relevant AGENT.README.md working guide.
    /// This annotation grants no permission to modify the declaration.
    /// </remarks>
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
        }

        /// <summary>
        /// Identifies the skill or pattern to study.
        /// </summary>
        public string Skill { get; }

        /// <summary>
        /// Gets the maintainer's additional teaching points in declaration order.
        /// </summary>
        public IReadOnlyList<string> Guidance { get; }

        bool IsAgentAwake
        {
            get => _isAgentAwake;
            set
            {
                if (!Equals(_isAgentAwake, value))
                {
                    _isAgentAwake = value;
                    AgentSkillCrawlRequested?.Invoke(this, EventArgs.Empty);
                }
            }
        }
        bool _isAgentAwake = false;
        public static event EventHandler? AgentSkillCrawlRequested;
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

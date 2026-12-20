using System;
using System.Collections.Generic;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// Identifies a OnePage skill demonstrated by the annotated declaration.
    /// </summary>
    /// <remarks>
    /// Study the surrounding implementation and distill reusable lessons
    /// into the nearest relevant AGENT.README.md working guide.
    /// This annotation grants no permission to modify the declaration.
    /// </remarks>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
    public class AgentSkillAttribute : OnePageAttribute
    {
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
    }

    /// <summary>
    /// Classifies a teaching example using the owning domain's skill enum.
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
    public sealed class AgentSkillAttribute<TSkill> : AgentSkillAttribute
        where TSkill : struct, Enum
    {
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

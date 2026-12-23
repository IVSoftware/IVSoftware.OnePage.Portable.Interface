using System;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// Attaches a named OnePage lesson to the declaration that demonstrates it.
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
    public class OnePageSkillAttribute : AgentSkillAttribute
    {
        public OnePageSkillAttribute(string skill, params string[] guidance)
            : base(skill, guidance)
        {
        }
    }

    /// <summary>
    /// Identifies a OnePage lesson using the teaching package's own enum.
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
    public sealed class OnePageSkillAttribute<TSkill> : AgentSkillAttribute<TSkill>
        where TSkill : struct, Enum
    {
        public OnePageSkillAttribute(TSkill skill, params string[] guidance)
            : base(skill, guidance)
        {
        }
    }
}

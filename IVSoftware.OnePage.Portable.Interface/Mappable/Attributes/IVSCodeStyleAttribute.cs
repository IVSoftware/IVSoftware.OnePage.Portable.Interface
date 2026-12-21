using System;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// Identifies a coding convention through the shared agent-skill guidance contract.
    /// </summary>
    /// <remarks>
    /// Preserve the convention when editing the declaration and use it as a
    /// reference for similar code. This annotation grants no editing permission.
    /// </remarks>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
    internal class IVSCodeStyleAttribute : AgentSkillAttribute
    {
        /// <summary>
        /// Supplies a readable style specialization of the shared skill and guidance metadata.
        /// </summary>
        public IVSCodeStyleAttribute(string style, params string[] guidance)
            : base(style, guidance)
        {
        }

        /// <summary>
        /// Names the coding convention using the shared skill identity.
        /// </summary>
        public string Style => Skill;
    }

    /// <summary>
    /// Classifies a coding convention through the shared typed agent-skill contract.
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
    internal sealed class IVSCodeStyleAttribute<TStyle> : AgentSkillAttribute<TStyle>
        where TStyle : struct, Enum
    {
        /// <summary>
        /// Retains the owning style enum while reusing shared guidance storage.
        /// </summary>
        public IVSCodeStyleAttribute(TStyle style, params string[] guidance)
            : base(style, guidance)
        {
        }

        /// <summary>
        /// Names the coding convention using the shared skill identity.
        /// </summary>
        public string Style => Skill;
    }
}

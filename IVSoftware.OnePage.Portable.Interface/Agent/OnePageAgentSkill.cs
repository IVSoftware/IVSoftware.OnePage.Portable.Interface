using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Agent
{
    public enum OnePageAgentSkill
    {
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
        ClipboardTestLimitAuthoring,

        /// <summary>
        /// Covers discovery and attachment of native peers for portable child controls.
        /// </summary>
        Subcomponents
    }
}

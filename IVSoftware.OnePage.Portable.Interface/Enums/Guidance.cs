using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace IVSoftware.OnePage.Portable.Interface.Enums
{
    public enum Guidance
    {
        /// <summary>
        /// This method is intended for internal business logic only.
        /// </summary>
        NotVirtual,

        /// <summary>
        /// Marks a potentially ambiguous reference where correct attribution is critical.
        /// </summary>
        Disambiguate,

        /// <summary>
        /// Call site is intended to meet a raised standard to avoid misuse.
        /// </summary>
        [Description("Explicit call site is recommended.")]
        ExplicitPreferred,
    }
}

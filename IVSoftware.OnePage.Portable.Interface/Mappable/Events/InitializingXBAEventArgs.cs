using IVSoftware.Portable.Xml.Linq;
using System;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Events;

/// <summary>
/// Carries the proposed bound attribute for OnePage credential initialization.
/// </summary>
/// <remarks>
/// This payload does not restore XBA to IOnePageMappable.
/// Runtime event dispatch and attachment are responsibilities of the implementation.
/// </remarks>
public class InitializingXBAEventArgs : EventArgs
{
    /// <summary>
    /// Retains the proposed attribute before an initialization handler customizes it.
    /// </summary>
    public InitializingXBAEventArgs(XBoundAttribute xbaProposed)
    {
        XBA = xbaProposed ?? throw new ArgumentNullException(nameof(xbaProposed));
    }

    /// <summary>
    /// Gets or replaces the proposed attribute before it is attached to the model.
    /// </summary>
    public XBoundAttribute XBA { get; set; }
}

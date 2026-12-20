using IVSoftware.Portable.Common.Attributes;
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
[Probationary("Superceded by opm.WithSelfBind() but keep as internal in case we end up needing it.")]
class InitializingXBAEventArgs : EventArgs
{
    /// <summary>
    /// Retains the proposed attribute before an initialization handler customizes it.
    /// </summary>
    public InitializingXBAEventArgs(string name, object tag, string? text = null)
    {
        Name = name;
        Tag = tag;
        Text = text;
    }
    public string Name { get; set; }
    public object Tag { get; set; }
    public string? Text { get; set; }
}

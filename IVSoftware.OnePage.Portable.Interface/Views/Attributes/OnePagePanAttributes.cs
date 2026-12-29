using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;

namespace IVSoftware.OnePage.Portable.Interface.Views.Attributes;

/// <summary>Initial destination for a left pan. A member overrides its enum's declaration.</summary>
[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field, Inherited = false)]
public sealed class OnePagePanLeftAttribute(object destination) : OnePageAttribute
{
    public Enum Destination { get; } = destination as Enum ?? throw new ArgumentException("Expected an OPID.", nameof(destination));
}

/// <summary>Initial destination for a right pan. A member overrides its enum's declaration.</summary>
[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field, Inherited = false)]
public sealed class OnePagePanRightAttribute(object destination) : OnePageAttribute
{
    public Enum Destination { get; } = destination as Enum ?? throw new ArgumentException("Expected an OPID.", nameof(destination));
}

using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using IVSoftware.Portable.Common.Exceptions;

namespace IVSoftware.OnePage.Portable.Interface.Views.Events;

public enum CarouselDirection { Left, Right }

/// <summary>A qualified horizontal pan proposing a single destination.</summary>
[OnePageSkill("Progressive feature discovery",
    "Keep the intended destination on the OPID. For example, Containers pans right to Databases.",
    "Until the user acknowledges the Databases briefing, a carousel sink can redirect Destination to the flyout and omit Databases there.",
    "OriginalDestination preserves intent. Redirection affects only this pan. The application owns the briefing policy.")]
public sealed class CarouselEventArgs : OnePageWalkSinksEventArgs
{
    public CarouselEventArgs(CarouselDirection direction, Enum destination,
        WalkResponse handledResponse = WalkResponse.Terminal, WalkResponse cancelResponse = WalkResponse.Terminal)
        : base(handledResponse, cancelResponse)
    {
        Direction = direction;
        OriginalDestination = _destination = destination ?? throw new ArgumentNullException(nameof(destination));
    }

    public CarouselDirection Direction { get; }
    public Enum OriginalDestination { get; }
    public Enum Destination
    {
        get => _destination;
        set
        {
            if (value is null)
            {
                this.ThrowHard<ArgumentNullException>(nameof(Destination));
                return;
            }
            _destination = value;
        }
    }
    private Enum _destination;
}

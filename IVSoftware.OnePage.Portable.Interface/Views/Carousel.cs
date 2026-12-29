using IVSoftware.OnePage.Portable.Interface.Views.Events;

namespace IVSoftware.OnePage.Portable.Interface.Views;

/// <summary>Portable pan transaction owned by a view. Null completion abandons the gesture.</summary>
public interface IOnePageCarouselSource
{
    Enum? PanLeft { get; set; }
    Enum? PanRight { get; set; }
    event EventHandler<CarouselEventArgs>? Navigating;
    void BeginPan();
    void CompletePan(CarouselDirection? direction);
}

public delegate void CarouselEventHandler(IOnePageView sender, CarouselEventArgs e);

public interface IOnePageCarouselSink
{
    void SinkCarouselEvent(IOnePageView sender, CarouselEventArgs e);
    event CarouselEventHandler? DescendantCarouselEvent;
}

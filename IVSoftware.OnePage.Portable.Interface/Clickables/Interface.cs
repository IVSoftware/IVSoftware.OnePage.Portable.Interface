using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using IVSoftware.OnePage.Portable.Mappable.Agent;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Input;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Interface.Clickables
{
    /// <summary>Optional selection state supplied by a stack's observable ItemsSource.</summary>
    public interface IOnePageSelectionSource : INotifyPropertyChanged
    {
        int SelectedCount { get; }
    }

    /// <summary>
    /// Auto ID extension receiver.
    /// </summary>
    public enum OPClickableId { Create, }

    public interface IOnePageClickable 
        : IOnePageMappable
    {
        event EventHandler? Clicked;
        event EventHandler? Pressed;
        event EventHandler<ClickableEventArgs>? LongPressed;
        event EventHandler? Released;
        TimeSpan LongPressDelay { get; set; }

        /// <summary>
        /// Dispatches clickable input through its source and sinks.
        /// </summary>
        /// <remarks>
        /// Raw input is immediate. Await the event arguments for the ordered sink
        /// walk, registered work and default action. Radio peers share one FIFO.
        /// Pointer event kinds carry OnePagePointerEventArgs in NativeEventArgs;
        /// pan event kinds carry OnePagePanEventArgs. A pointer payload on Pressed
        /// captures the original position and buttons before pan recognition.
        /// Otherwise PanStarted supplies Origin and OriginMouseButtons.
        /// </remarks>
        void PerformClickableEvent(IOnePageClickable sender, ClickableEventArgs e);

        bool IsLongPress { get; }

        /// <summary>
        /// A false value limits dispatch to the source. Otherwise the declaration supplies the scope.
        /// </summary>
        /// <remarks>
        /// A member declaration overrides its enum declaration. Without either declaration, walking is enabled.
        /// </remarks>
        bool IsOnePageClickableSource { get; set; }

        IOnePagePCIAuthorityDictionary PCIAuthorities { get; }
    }


    /// <summary>
    /// Auto ID extension receiver.
    /// </summary>
    public enum OPButtonId { Create, }

    /// <summary>
    /// Describes the portable behavior shared by OnePage button peers.
    /// </summary>
    public interface IOnePageButton
        : IOnePageMappable
        , IOnePageClickable
    {
        /// <summary>
        /// Allows composition owners to hide the retained button.
        /// </summary>
        bool IsVisible { get; set; }

        OnePageButtonBehavior Behavior { get; set; }
        bool? IsChecked { get; set; }
        Enum? GlyphTrue { get; set; }
        Enum? GlyphFalse { get; set; }
        Enum? GlyphIndeterminate { get; set; }
        Enum? EffectiveGlyph { get; }
        Enum? Glyph { get; set; }

        double? GlyphAutoPadding { get; set; }

        bool WidthTracksHeight { get; set; }
    }

    /// <summary>
    /// Acts as a clickable sink, optionally intercepting or reacting to click
    /// events bubbling up from XML-bound OnePageClickable descendants.
    /// </summary>
    public interface IOnePageClickableSink
    {
        /// <summary>
        /// Dispatches descendant input synchronously through this sink's handler.
        /// </summary>
        /// <remarks>
        /// Claim input with Handled before registering owned work with e.RunAsync.
        /// The caller can await the same arguments to observe registered work.
        /// Setting Result or Handled is not an asynchronous completion signal.
        ///
        /// The shared sink helper records its owning sink with e.TryVisit(owner).
        /// On the first visit, relay the incoming clickable sender and the same args.
        /// On reentry, use Common's owner.ThrowHard&lt;InvalidOperationException&gt;
        /// with "CRITICAL FAULT: Unexpected Reentry" instead of notifying again.
        /// Preserve the if/else decision tree; avoid early returns unless strictly necessary.
        /// </remarks>
        void SinkClickableEvent(IOnePageClickable sender, ClickableEventArgs e);

        /// <summary>
        /// Relays descendant input once per event with the original clickable sender and the same args.
        /// </summary>
        event ClickableEventHandler? DescendantClickableEvent;
    }

    /// <summary>
    /// Receives the original clickable sender and shared arguments during synchronous dispatch.
    /// </summary>
    public delegate void ClickableEventHandler(object? sender, ClickableEventArgs e);

    /// <summary>
    /// Auto ID extension receiver.
    /// </summary>
    public enum OPClickableStackId { Create, }


    /// <summary>
    /// Represents a dynamically configurable stack of clickable event sources.
    /// </summary>
    /// <remarks>
    /// The stack can be reconfigured at any time using the ConfigureStack methods, which define the active enum type
    /// used to construct the clickable sources. An optional modal result sink may be provided to override the default
    /// ancestry-based routing behavior.
    /// </remarks>
    public interface IOnePageClickableStack
        : IOnePageMappable
        , IOnePageConfigurable
        , IOnePageClickableSink
    {
        /// <summary>
        /// Has a value when the respective Row or Column 
        /// config contains ALL values of T and ONLY values of T.
        /// </summary>
        Type? StackConfig { get; }

        /// <summary>
        /// Optional observable collection for count-based command visibility.
        /// Supply an enumerable source so its current count can be read on assignment and Reset.
        /// Without a source, the owner controls button visibility.
        /// </summary>
        INotifyCollectionChanged? ItemsSource { get; set; }

        /// <summary>
        /// Handles descendant input through a command owned and executed by the portable stack.
        /// </summary>
        /// <remarks>
        /// Null disables command execution. Each event passes one ItemClickedCommandContext
        /// to CanExecute and Execute, retaining the sender and original event arguments.
        /// The command chooses which event types to handle. Handled or Result on the
        /// original arguments can stop traversal before ancestor sinks are reached.
        /// </remarks>
        [AgentSkill<OnePageAgentSkill>(
            OnePageAgentSkill.OnePageArchitecture,
            "For a missing or duplicated action, start with IOnePageMappable and the portable stack's ItemClickedCommand.",
            "Trace CanExecute and Execute with the original sender and event arguments. Check Handled and Result before ancestor routing.",
            "The platform delivers input. Keep a single command path through the portable stack.")]
        ICommand? ItemClickedCommand { get; set; }

        /// <summary>
        /// Specifies whether clickables occupy one horizontal row or one vertical column.
        /// </summary>
        /// <remarks>
        /// The portable stack owns orientation; the platform peer projects that layout.
        /// Horizontal is the default. Vertical gives each clickable its own row.
        /// AutoRowHeight applies independently to each row; additional rows increase
        /// total stack height without dividing the requested height among them.
        /// </remarks>
        ClickableStackOrientation Orientation { get; set; }

        /// <summary>
        /// Overrides each visible row's height with a viewport fraction; null leaves styling in control.
        /// </summary>
        /// <remarks>
        /// The height of each row when visible, regardless of the number of rows.
        /// A value of 0.07 requests seven percent of the viewport, clamped to 48–72 DIPs
        /// per complete row including spacing. Row count does not divide this height.
        /// There is no direct native XAML counterpart: a control's HeightRequest
        /// describes its total height rather than the height of each row.
        /// </remarks>
        double? AutoRowHeight { get; set; }
    }

}

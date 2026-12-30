using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Views;

namespace IVSoftware.OnePage.Portable.Interface.Deck
{
    [OnePageSkill(
        "The OnePage Deck",
        "Think of a Deck as a deck of cards in real life.",
        "Views are stacked one on top of another.",
        "Once attached to the Deck, a view remains attached.",
        "Generally speaking, a view is visible when its OnePageId matches OnePageHot.",
        "This qualification leaves room for transitions during which multiple views may be visible.")]
    public interface IOnePageDeck 
        : IOnePageMappable
    {
        Enum? OnePageHot { get; }
        void SetOnePageHot(Enum opHot);
    }

    /// <summary>
    /// Presents the hot target resolved by the portable deck.
    /// </summary>
    public interface IOnePageDeckPresenter
    {
        /// <summary>
        /// Accepts a resolved canonical peer for the default previous-to-next transition.
        /// </summary>
        /// <param name="next">The admitted peer, or null to restore the deck's declared content.</param>
        bool TryPresentOnePageHot(IOnePageMappable? next);
    }

    /// <summary>Optional presentation services attached to the canonical tab manager.</summary>
    public interface IOnePageTabPresentation
        : IOnePageMappable
        , IOnePageConfigurable
    {
        event EventHandler<DrawerRequestEventArgs>? DrawerRequest;
        /// <summary>
        /// Keeps this host busy until every overlapping DisposableHost token is released.
        /// </summary>
        IDisposable GetBusyToken();

        /// <summary>
        /// Retains an operation border until its caller disposes the token.
        /// </summary>
        /// <remarks>
        /// Color is ARGB and width is DIP. The newest active token supplies the border;
        /// releasing it reveals any older token still held by another operation.
        /// Acquiring a token supersedes any timed border normally.
        /// </remarks>
        IDisposable GetBorderToken(uint color, uint width);

        /// <summary>
        /// Shows a timed operation border and completes normally on expiry or supersession.
        /// </summary>
        /// <remarks>
        /// Color is ARGB and width is DIP. A newer border request supersedes this cue;
        /// expiry reveals any scoped border whose token is still held.
        /// </remarks>
        /// <param name="dwell">If null, uses the default two-second dwell.</param>
        Task DisplayEphemeralBorder(uint color, uint width, TimeSpan? dwell);

        /// <summary>
        /// A floating, simple message e.g. [ Saved ] or [Cancelled]
        /// </summary>
        /// <remarks>
        /// Appears below (doesn't overlap) the activity indicator, which will be centered.
        /// </remarks>
        /// <param name="dwell">If null, uses a default dwell time to hide the message.</param>
        Task DisplayEphemeralMessage(string msg, TimeSpan? dwell);

        Task DisplayStatusMessage(string status, TimeSpan? dwell);

        IOnePageMenuDrawer MenuDrawer { get; }


        bool IsBusy { get; }

        /// <summary>
        /// Retains the portable renderer owned by this host's Info layer.
        /// </summary>
        IOnePageMiniMarkdownView InfoView { get; }

        bool IsInfoVisible { get; }

        /// <summary>
        /// Presents prepared Info text until dismissal or replacement completes the caller normally.
        /// </summary>
        Task DisplayInfo(string message);

        void DismissInfo();
    }
}

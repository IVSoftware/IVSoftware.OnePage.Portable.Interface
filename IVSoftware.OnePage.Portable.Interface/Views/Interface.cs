using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace IVSoftware.OnePage.Portable.Interface.Views
{
    /// <summary>
    /// Declaration to Presentation
    /// </summary>
    public interface IOnePageD2PView
        : IOnePageMappable
    {
        /// <summary>
        /// Grid.Row=0 AUTO
        /// </summary>
        IOnePageNavSearchBar NavSearchBar { get; }
#if true || BEFORE_261228
        /// <summary>
        /// Grid.Row=1 STAR
        /// </summary>
        IOnePageView? WorkingContent { get; }
        /// <summary>
        /// Grid.Row=2 AUTO
        /// </summary>
        IOnePageClickableStack ModalStack { get; }
        /// <summary>
        /// Grid.Row=3 AUTO
        /// </summary>
        IOnePageClickableStack CommandBarStack { get; }
        /// <summary>
        /// Grid.Row=4 AUTO
        /// </summary>
        IOnePageStatusBar StatusBar { get; }
#else
        /// <summary>
        /// Grid.Row=1 STAR
        /// </summary>
        /// <remarks>
        /// - Default tracked visibility is Query | Filter
        /// </remarks>
        IOnePageCollectionView2D? CollectionView { get; }
        /// <summary>
        /// Grid.Row=1 STAR
        /// </summary>
        /// <remarks>
        /// - Customer facing `new` Content property (essentially maintaining an existing mental model).
        /// - Default placeholder displays OnePageId centered.
        /// - Default tracked visibility is !CollectionView.IsVisible
        /// </remarks>
        IOnePageView? Content { get; }
        /// <summary>
        /// Grid.Row=1 STAR
        /// </summary>
        /// <remarks>
        /// - Deck already has a full page - this one shields the presentation only
        /// </remarks>
        IOnePageMiniMarkdownView? Overlay { get; }
        /// <summary>
        /// Grid.Row=2 AUTO
        /// </summary>
        IOnePageClickableStack ModalStack { get; }
        /// <summary>
        /// Grid.Row=3 AUTO
        /// </summary>
        IOnePageClickableStack CommandBarStack { get; }
        /// <summary>
        /// Grid.Row=4 AUTO
        /// </summary>
        IOnePageStatusBar StatusBar { get; }
#endif
    }

    public interface IOnePageCollectionView2D
        : IOnePageView
    {

    }

    public interface IOnePageStatusBar
    : IOnePageMappable
    {
        string Text { get; set; }

        bool IsVisible { get; set; }

        /// <summary>
        /// Sizes the status bar from a viewport fraction, clamped to 48–72 DIPs; null uses native styling.
        /// </summary>
        double? AutoHeight { get; set; }
    }

    public interface IOnePageLabel
    : IOnePageMappable
    {
        string Text { get; set; }

        bool IsVisible { get; set; }
    }

    /// <summary>
    /// Auto ID extension receiver.
    /// </summary>
    public enum OPMenuDrawerId { Create, }

    public interface IOnePageMenuDrawer
    : IOnePageMappable
    , IOnePageConfigurable
    , IOnePageAwaitable
    , IReadOnlyDictionary<MenuDrawerEdge, Type?>
    {
        bool IsPresented { get; set; }

        /// <summary>
        /// Identifies the current presentation for acknowledgment by its motion owner.
        /// </summary>
        long PresentationId { get; }

        /// <summary>
        /// Acknowledges completed closure; stale or still-open presentations are ignored.
        /// </summary>
        bool TryCompletePresentation(long presentationId);

        event EventHandler IsPresentedChanged;

        bool IsGestureEnabled { get; set; }

        /// <summary>
        /// Sets the edge and content used when IsPresented is set to true.
        /// </summary>
        Enum? DefaultPresentedConfiguration { get; set; }

        /// <summary>
        /// Presents T's configured drawer without awaiting a result.
        /// </summary>
        /// <remarks>
        /// The shield blocks input below the flyout. Item actions use the normal ancestor walk,
        /// unless the enum member declares OnePageWalkSinks(enabled: false).
        /// </remarks>
        void Present<T>() where T : struct, Enum;
    }
}

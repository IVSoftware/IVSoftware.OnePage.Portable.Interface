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
    /// Declaration to Presention
    /// </summary>
    public interface IOnePageD2PView
        : IOnePageMappable
    {
#if false
        IOnePageNavSearchBar NavSearchBar { get; }
        IOnePageView Content { get; }
        IClickableStack ModalStack { get; }
        IClickableStack CommandBarStack { get; }
#endif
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

using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Enums;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.SQLiteMarkdown;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace IVSoftware.OnePage.Portable.Interface.NavSearchBar
{
    public interface IOnePageNavSearchBar
        : IOnePageMappable
        , IOnePageConfigurable
        , IOnePageSearchTextEntry
    {
        NavSearchConfig NavSearchConfig { get; set; }
        QueryFilterConfig QueryFilterConfig { get; set; }

        /// <summary>
        /// Qualifies query input; assigning null restores the canonical SDK Query predicate.
        /// </summary>
        Predicate<string> ValidationPredicate { get; set; }

        SearchEntryState SearchEntryState { get; }
        FilteringState FilteringState { get; }

        [Probationary]
        QueryFilterMode QueryFilterMode { get; }
        string Title { get; set; }
        IList? ItemsSource { get; set; }
    }

    [OnePageGuidance<Guidance>(Guidance.ExplicitPreferred), Agent("Enforce explicit call sites.")]
    public interface IOnePageNavSearchBarPortableContext
        : IOnePagePortableContext
    {
        [OnePageImmutable]
        IOnePageButton BackNavigateButton { get; }

        [OnePageImmutable]
        IOnePageButton QueryFilterIcon { get; }

        [OnePageImmutable]
        IOnePageLabel TitleLabel { get; }

        [OnePageImmutable]
        IOnePageSearchTextEntry SearchTextEntry { get; }

        [OnePageImmutable]
        IOnePageButton MenuButton { get; }

        [OnePageImmutable]
        IOnePageButton ClearButton { get; }
    }

    /// <summary>
    /// Declares native entry property aliases for exchange with the portable search entry.
    /// </summary>
    public interface IOnePageSearchTextEntryTEA : IOnePageTypeExchangeAbstraction
    {
        [OnePageTypeExchangeAbstraction<IOnePageSearchTextEntry>(nameof(IOnePageSearchTextEntry.SearchText), hasNativeBinding: true)]
        string Text { get; set; }

        [OnePageTypeExchangeAbstraction<IOnePageSearchTextEntry>(nameof(IOnePageSearchTextEntry.PlaceholderText), hasNativeBinding: true)]
        string Placeholder { get; set; }
    }

    public interface IOnePageSearchTextEntry
        : IOnePageMappable
        , IOnePageView
    {
        string SearchText { get; set; }
        string SearchTextPrev { get; }
        string SearchTextSettledPrev { get; }
        string PlaceholderText { get; set; }
        TimeSpan SettleInterval { get; set; }
        bool Focus();
        void Unfocus();
        event EventHandler<TextChangedEventArgs>? SearchTextChanged;
        event EventHandler<TextChangedEventArgs>? SearchTextChangedSettled;
        event EventHandler<CommitAsyncEventArgs>? Commit;
    }
}

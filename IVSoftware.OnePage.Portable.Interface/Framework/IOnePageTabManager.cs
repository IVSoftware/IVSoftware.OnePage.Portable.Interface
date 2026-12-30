using IVSoftware.OnePage.Portable.Interface.Mappable;
using System.Collections.Generic;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Interface.Framework
{
    /// <summary>
    /// Retains tabs by zero-based index.
    /// </summary>
    public interface IOnePageTabManager
        : IOnePageMappable
    {
        /// <summary>
        /// Identifies the selected tab, or -1 before the first creation.
        /// </summary>
        int ActiveTab { get; }

        /// <summary>
        /// Selects an existing tab or creates and activates a new tab when index >= Count.
        /// </summary>
        /// <remarks>
        /// - Defaults to tab zero, creating it if necessary.
        /// - Pass uint.MaxValue to force creation of a new tab.
        /// - Returns the index of the activated tab.
        /// </remarks>
        int ActivateTab(uint index = 0);

        /// <summary>
        /// Gives each tab its own OnePageId lookup, distinct from the manager's inherited lookup.
        /// </summary>
        new IReadOnlyDictionary<int, IOnePageDualKeyLookup> DKL { get; }

        /// <summary>
        /// Provides the retained XML node for each tab.
        /// </summary>
        IReadOnlyDictionary<int, XElement> Tab { get; }

        /// <summary>
        /// Counts all retained tabs, including inactive ones.
        /// </summary>
        int Count { get; }
    }

    /// <summary>
    /// Owns the OnePageId lookup for one tab.
    /// </summary>
    public interface IOnePageTab
    {
        /// <summary>
        /// Resolves identities within this tab.
        /// </summary>
        IOnePageDualKeyLookup DKL { get; }
    }
}

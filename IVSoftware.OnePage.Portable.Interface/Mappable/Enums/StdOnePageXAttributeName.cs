using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Enums
{
    /// <summary>
    /// Canonical choices for names of XAttributes in OnePage
    /// </summary>
    public enum StdOnePageXAttributeName
    {
        /// <summary>
        /// OnePage Id
        /// </summary>
        /// <remarks>
        /// Always the first in sort order.
        /// </remarks>
        opid,

        // Declaration order controls attribute sorting, including deferred names.
        type,

        /// <summary>
        /// OnePage DualKeyLookup
        /// </summary>
        /// <remarks>
        /// This is a specialization of XBoundObject.IDualKeyLookup
        /// </remarks>
        opdkl,

        /// <summary>
        /// OnePage Mappable
        /// </summary>
        opm,

#if false // Deferred beyond NavSearchBar.Demo and the planned ophome startup designation.
        /// <summary>
        /// OnePage Collection Id
        /// </summary>
        opcid,

        /// <summary>
        /// Ad hoc XElement created for parameterless CTORs.
        /// </summary>
        placeholder,
#endif

        /// <summary>
        /// IOnePageView instance (limit 1)
        /// </summary>
        opview,

        /// <summary>
        /// IOnePageClickable instance (limit 1)
        /// </summary>
        opclickable,

        /// <summary>
        /// Identifies the single IOnePageButton instance on this node.
        /// </summary>
        opb,

#if false // Deferred beyond NavSearchBar.Demo and the planned ophome startup designation.
        /// <summary>
        /// OnePageCollectionSource instance (limit 1)
        /// </summary>
        opcs,
#endif

        /// <summary>
        /// OnePageClickableStack instance (limit 1)
        /// </summary>
        opstk,

        /// <summary>
        /// OnePageNavSearchBar instance (limit 1)
        /// </summary>
        opnsb,

        /// <summary>
        /// OnePageMenuDrawer instance (limit 1)
        /// </summary>
        opmd,

        /// <summary>
        /// OnePageDeckHost instance (limit 1)
        /// </summary>
        opdeckhost,

        /// <summary>
        /// OnePageDeck instance (limit 1)
        /// </summary>
        opdeck,

        /// <summary>
        /// The default view identity reserved for UseOnePage startup configuration.
        /// </summary>
        ophome,
        optm,

        /// <summary>
        /// Unbound tab index retained by its primary deck across OPID upgrades.
        /// </summary>
        opdeckid,
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Enums
{
    /// <summary>
    /// Canonical choices for names of XElements in OnePage
    /// </summary>
    public enum StdOnePageXElementName
    {
        // Declaration order controls element sorting, including deferred names.
        root,

        xaml,

        /// <summary>
        /// OnePage Mappable
        /// </summary>
        xop,

#if false // Deferred beyond the current NavSearchBar.Demo and ESP Prisma composition.
        command,
#endif

        config,

        deck,

#if false // Deferred beyond the current NavSearchBar.Demo and ESP Prisma composition.
        impl,
#endif

        menuitem,

        model,

#if false // Deferred beyond the current NavSearchBar.Demo and ESP Prisma composition.
        nav,

        result,

        type,

        /// <summary>
        /// Used by OnePageDeckManager to track a single 'component' node per OnePageComponent enum value.
        /// </summary>
        /// <remarks>
        /// Platforms may attempt to cast this element via To&lt;T&gt;, where T could be a View or Control.
        /// To ensure reliable casting, the 'component' element should remain clean and monolithic—avoid mixing types.
        /// </remarks>
        component,

        /// <summary>
        /// The single backing store for all of the above.
        /// </summary>
        components,

        /// <summary>
        /// Clickable
        /// </summary>
        modal,

        /// <summary>
        ///  Clickable
        /// </summary>
        action,

        /// <summary>
        /// Reusable singleton node which, once put into the DKL, should not
        /// allow its controls to be disposed even if it becomes unparented. 
        /// It's designed for dynamic configuration of Clickable Stacks and Content.
        /// </summary>
        cache,

        invalid,
#endif

        /// <summary>
        /// Created by the WithBoundOPID() extension.
        /// </summary>
        tbd,
    }
}

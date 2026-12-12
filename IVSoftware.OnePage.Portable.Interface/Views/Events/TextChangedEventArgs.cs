using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace IVSoftware.OnePage.Portable.Interface.Views.Events
{
    /// <summary>Event arguments for text changes.</summary>
    public class TextChangedEventArgs : EventArgs
    {
        /// <summary>Creates a new <see cref="TextChangedEventArgs"/> with the old and new text values.</summary>
        /// <param name="oldTextValue">The previous text value.</param>
        /// <param name="newTextValue">The new text value.</param>
        public TextChangedEventArgs(string oldTextValue, string newTextValue, [CallerMemberName] string? caller = null)
        {
            OldTextValue = oldTextValue;
            NewTextValue = newTextValue;
            Caller = caller ?? string.Empty;
        }

        /// <summary>Gets the new text value.</summary>
        public string NewTextValue { get; private set; }

        /// <summary>Gets the previous text value.</summary>
        public string OldTextValue { get; private set; }

        public string Caller { get; }
    }

}

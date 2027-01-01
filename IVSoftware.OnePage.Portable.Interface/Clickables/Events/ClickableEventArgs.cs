using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable.Common.Exceptions;

namespace IVSoftware.OnePage.Portable.Interface.Clickables.Events
{
    public enum ClickableEventType
    {
        Pressed,
        Clicked,
        LongPressed,
        Released,
    }

    [Flags]
    public enum OnePageModifier
    {
        Shift = 0x100000,
        Control = 0x200000,
        Alt = 0x040000,
    }

    /// <summary>
    /// Carries timing-agnostic clickable input, handling state, and a flow-defined result.
    /// </summary>
    /// <remarks>
    /// The caller can await work registered through RunAsync.
    /// Setting Result or Handled describes the input but does not complete the flow.
    /// </remarks>
    public sealed partial class ClickableEventArgs : OnePageWalkSinksEventArgs
    {
        public ClickableEventArgs(object? caller, EventArgs? nativeEventArgs, ClickableEventType eventType)
            : this(caller, nativeEventArgs, eventType, WalkResponse.Terminal, WalkResponse.Terminal) { }

        public ClickableEventArgs(object? caller, EventArgs? nativeEventArgs, ClickableEventType eventType,
            WalkResponse handledResponse, WalkResponse cancelResponse)
            : base(handledResponse, cancelResponse)
        {
            Caller = caller;
            NativeEventArgs = nativeEventArgs ?? Empty;
            EventType = eventType;
        }

        public ClickableEventArgs(object? caller, ClickableEventType eventType)
            : this(caller, Empty, eventType) { }

        /// <summary>
        /// Identifies who requested dispatch and remains unchanged throughout the event's lifetime.
        /// </summary>
        public object? Caller { get; }

        public ClickableEventType EventType { get; }

        /// <summary>True for an opted-in radio reselection or another attempt on a locked button.</summary>
        public bool Reselected { get; private set; }

        /// <summary>True when this attempt found the button locked, even if it is now unchecked.</summary>
        public bool Locked { get; private set; }

        public bool TryBeginClickableWalk(IOnePageClickable sender)
            => TryBeginClickableWalk(sender, locked: false);

        public bool TryBeginClickableWalk(IOnePageClickable sender, bool locked)
        {
            var id = sender.OnePageId;
            var scope = sender.IsOnePageClickableSource
                ? (id.GetOnePageAttribute<OnePageWalkSinksAttribute>() ??
                   id.GetType().GetOnePageAttribute<OnePageWalkSinksAttribute>())?.Scope ?? WalkScope.Ancestors
                : WalkScope.Self;
            if (!TryBeginWalk(id, scope)) return false;
            if (locked)
            {
                Locked = Handled = true;
                Reselected = EventType is ClickableEventType.Pressed or ClickableEventType.Clicked;
                return true;
            }
            if (sender is IOnePageButton { Behavior: OnePageButtonBehavior.Radio, IsChecked: true } &&
                id.GetOnePageAttribute<OnePageGroupAttribute>() is { } group)
                Reselected = group.Group.GetOnePageAttribute<OnePageRadioAttribute>()?.RaiseReselection == true;
            return true;
        }

        /// <summary>
        /// Retains the input payload, normalized by the portable owner for pan notifications.
        /// </summary>
        public EventArgs NativeEventArgs { get; internal set; }

        /// <summary>
        /// The first non-null result handles the input and remains available even after a veto.
        /// </summary>
        public Enum? Result
        {
            get => _result;
            set
            {
                if (Equals(_result, value)) return;
                if (_result != null)
                {
                    this.ThrowHard<InvalidOperationException>("An established clickable result cannot be changed.");
                    return;
                }
                _result = value;
                Handled = true;
            }
        }
        private Enum? _result;
    }
}

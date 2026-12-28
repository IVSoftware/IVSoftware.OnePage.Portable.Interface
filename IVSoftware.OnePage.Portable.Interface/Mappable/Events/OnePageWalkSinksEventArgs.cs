using IVSoftware.Portable.Common.Exceptions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Events
{
    public enum WalkScope { Self, Local, Ancestors }
    public enum WalkResponse { Terminal, ContinueWalk }

    /// <summary>One contribution, captured by value at the time of the handoff.</summary>
    public sealed class WalkHandoff
    {
        internal WalkHandoff(Enum onePageId, string json, string? typeHint)
        {
            OnePageId = onePageId;
            Json = json;
            TypeHint = typeHint;
            Timestamp = DateTimeOffset.UtcNow;
        }

        public DateTimeOffset Timestamp { get; }
        public Enum OnePageId { get; }
        public string Json { get; }
        public string? TypeHint { get; }
    }

    /// <summary>
    /// Shared transaction state. Each event family owns its strongly typed dispatch.
    /// </summary>
    public abstract class OnePageWalkSinksEventArgs : EventArgs
    {
        protected OnePageWalkSinksEventArgs(
            WalkResponse handledResponse = WalkResponse.Terminal,
            WalkResponse cancelResponse = WalkResponse.Terminal)
        {
            HandledResponse = handledResponse;
            CancelResponse = cancelResponse;
        }

        public WalkResponse HandledResponse { get; }
        public WalkResponse CancelResponse { get; }
        public bool Handled { get => _handled; set => _handled |= value; }
        public bool Cancel { get => _cancel; set => _cancel |= value; }
        private bool _handled, _cancel;

        public bool CanContinueWalk =>
            (!Handled || HandledResponse == WalkResponse.ContinueWalk) &&
            (!Cancel || CancelResponse == WalkResponse.ContinueWalk);

        public bool CanExecuteDefault => !Handled && !Cancel;

        /// <summary>Captured by the source before local delivery.</summary>
        public Enum? OriginalOnePageId { get; private set; }
        public WalkScope Scope { get; private set; } = WalkScope.Ancestors;

        public bool TryBeginWalk(Enum onePageId, WalkScope scope)
        {
            if (OriginalOnePageId != null)
            {
                this.ThrowHard<InvalidOperationException>("This transaction has already started.");
                return false;
            }
            OriginalOnePageId = onePageId ?? throw new ArgumentNullException(nameof(onePageId));
            Scope = scope;
            return true;
        }

        private readonly List<object> _visited = new();
        public IReadOnlyCollection<object> Visited => _visitedView ??= _visited.AsReadOnly();
        private IReadOnlyCollection<object>? _visitedView;

        /// <summary>Register the sink owner exactly once, including direct delivery.</summary>
        public bool TryVisit(object sink)
        {
            if (sink is null) throw new ArgumentNullException(nameof(sink));
            foreach (var visited in _visited)
            {
                if (!ReferenceEquals(visited, sink)) continue;
                sink.ThrowHard<InvalidOperationException>("CRITICAL FAULT: Unexpected Reentry");
                return false;
            }
            _visited.Add(sink);
            return true;
        }

        private List<WalkHandoff> HandoffList => _handoffs ??= new();
        private List<WalkHandoff>? _handoffs;
        public IReadOnlyList<WalkHandoff> Handoffs => _handoffView ??= HandoffList.AsReadOnly();
        private IReadOnlyList<WalkHandoff>? _handoffView;

        public void Handoff(Enum onePageId, object? value, string? typeHint = null)
        {
            string json;
            try
            {
                json = JsonConvert.SerializeObject(value);
            }
            catch (Exception ex)
            {
                this.RethrowHard(new InvalidOperationException("Could not serialize the handoff.", ex));
                return;
            }
            HandoffList.Add(new WalkHandoff(onePageId, json, typeHint ?? value?.GetType().FullName));
        }

        public void HandoffJson(Enum onePageId, string json, string? typeHint = null)
        {
            try
            {
                JToken.Parse(json);
            }
            catch (Exception ex)
            {
                this.RethrowHard(new InvalidOperationException("Invalid handoff JSON.", ex));
                return;
            }
            HandoffList.Add(new WalkHandoff(onePageId, json, typeHint));
        }
    }
}

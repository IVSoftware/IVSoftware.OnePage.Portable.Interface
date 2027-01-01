using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using System.Runtime.CompilerServices;

namespace IVSoftware.OnePage.Portable.Interface.Clickables.Events
{
    partial class ClickableEventArgs
    {
        private readonly List<TaskCompletionSource<object?>> _completions = new();
        private Task? _walk;
        private Task _turn = Task.CompletedTask;

        /// <summary>
        /// Reserve this input's place before raising the raw event. Work registered by
        /// a raw handler starts on its turn. The handler itself remains synchronous.
        /// </summary>
        public void TrackWalk(Task turn, Task completion)
        {
            if (_walk != null) throw new InvalidOperationException("Walk already registered.");
            _turn = turn;
            _walk = completion;
        }

        public Task RunAsync(Func<Task> actionAsync)
        {
            if (actionAsync is null)
            {
                throw new ArgumentNullException(nameof(actionAsync));
            }

            // A locked repeat is notification only. The app can respond on the raw event.
            if (Locked) return Task.CompletedTask;

            var completion = new TaskCompletionSource<object?>(
                TaskCreationOptions.RunContinuationsAsynchronously);

            lock (_completions)
            {
                _completions.Add(completion);
            }

            _ = CompleteAsync(actionAsync, completion);
            return completion.Task;
        }

        public TaskAwaiter GetAwaiter() => (_walk ?? WhenWorkCompletesAsync()).GetAwaiter();

        /// <summary>Await registered work between sinks without awaiting the walk itself.</summary>
        public async Task WhenWorkCompletesAsync()
        {
            int count = 0;
            while (true)
            {
                Task[] tasks;
                lock (_completions)
                {
                    if (count == _completions.Count) return;
                    tasks = _completions.Skip(count).Select(completion => (Task)completion.Task).ToArray();
                    count = _completions.Count;
                }
                await Task.WhenAll(tasks);
            }
        }

        private async Task CompleteAsync(
            Func<Task> actionAsync,
            TaskCompletionSource<object?> completion)
        {
            try
            {
                await _turn;
                await actionAsync();
                completion.TrySetResult(null);
            }
            catch (OperationCanceledException)
            {
                completion.TrySetCanceled();
            }
            catch (Exception ex)
            {
                completion.TrySetException(ex);
            }
        }
    }

}

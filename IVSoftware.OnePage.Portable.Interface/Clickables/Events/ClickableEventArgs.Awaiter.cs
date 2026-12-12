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

        public Task RunAsync(Func<Task> actionAsync)
        {
            if (actionAsync is null)
            {
                throw new ArgumentNullException(nameof(actionAsync));
            }

            var completion = new TaskCompletionSource<object?>(
                TaskCreationOptions.RunContinuationsAsynchronously);

            lock (_completions)
            {
                _completions.Add(completion);
            }

            _ = CompleteAsync(actionAsync, completion);
            return completion.Task;
        }

        public TaskAwaiter GetAwaiter()
        {
            Task[] tasks;
            lock (_completions)
            {
                tasks = _completions.Select(completion => (Task)completion.Task).ToArray();
            }

            return Task.WhenAll(tasks).GetAwaiter();
        }

        private static async Task CompleteAsync(
            Func<Task> actionAsync,
            TaskCompletionSource<object?> completion)
        {
            try
            {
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

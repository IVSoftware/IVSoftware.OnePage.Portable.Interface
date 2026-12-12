using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace IVSoftware.OnePage.Portable.Interface.Views.Events
{
    /// <summary>
    /// Carries a text commit and its awaitable query recordset.
    /// </summary>
    /// <remarks>
    /// One handler completes each instance with a recordset or a query failure.
    /// </remarks>
    public class CommitAsyncEventArgs : TextChangedEventArgs
    {
        private readonly TaskCompletionSource<ICollection> _tcs =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public CommitAsyncEventArgs(
            string oldTextValue,
            string newTextValue,
            [CallerMemberName] string? caller = null)
            : base(oldTextValue, newTextValue, caller)
        {
        }

        /// <summary>
        /// Completes the commit with the query recordset.
        /// </summary>
        public void SetResult(ICollection result)
        {
            if (result is null)
                throw new ArgumentNullException(nameof(result));

            _tcs.SetResult(result);
        }

        /// <summary>
        /// Completes the commit with an actual query failure.
        /// </summary>
        public void SetException(Exception exception)
            => _tcs.SetException(exception);

        /// <summary>
        /// Allows awaiting these arguments directly to obtain the recordset.
        /// </summary>
        public TaskAwaiter<ICollection> GetAwaiter()
            => _tcs.Task.GetAwaiter();
    }
}
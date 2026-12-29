#if ONEPAGE_MDC
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Policies;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.SQLiteMarkdown.Events;
using System.Collections;
using System.Runtime.CompilerServices;

namespace IVSoftware.OnePage.Portable.Interface.NavSearchBar;

/// <summary>One SQL request. Observers and synchronous producers need no deferral.</summary>
public sealed class RecordsetRequestAsyncEventArgs : RecordsetRequestEventArgs
{
    public RecordsetRequestAsyncEventArgs(string sql) : base(sql) { }

    private TaskCompletionSource<object?>? _completion;

    [OnePageImmutable]
    public new IList? Recordset
    {
        get => base.Recordset;
        set
        {
            if (Equals(base.Recordset, value)) return;
            if (base.Recordset != null)
            {
                this.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
                return;
            }
            base.Recordset = value;
            _completion?.TrySetResult(null);
        }
    }

    public void SetResult(IList records) => Recordset = records;

    /// <summary>Register the producer during event delivery, before its first await.</summary>
    public Task RunAsync(Func<Task> producer)
    {
        if (producer is null) throw new ArgumentNullException(nameof(producer));
        if (_completion != null || Recordset != null)
        {
            this.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
            return Task.CompletedTask;
        }
        _completion = new TaskCompletionSource<object?>(TaskCreationOptions.RunContinuationsAsynchronously);
        return ProduceAsync(producer, _completion);
    }

    private async Task ProduceAsync(Func<Task> producer, TaskCompletionSource<object?> completion)
    {
        try
        {
            await producer();
            if (Recordset == null)
            {
                this.ThrowHard<InvalidOperationException>("The asynchronous producer must supply a recordset. An empty list is valid.");
                // A policy handler can remediate the omission or handle it without supplying records.
                completion.TrySetResult(null);
            }
        }
        catch (OperationCanceledException)
        {
            if (!completion.TrySetCanceled()) throw;
        }
        catch (Exception error)
        {
            if (!completion.TrySetException(error)) throw;
        }
        await completion.Task;
    }

    public TaskAwaiter GetAwaiter() => ((Task?)_completion?.Task ?? Task.CompletedTask).GetAwaiter();
}
#endif

using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using IVSoftware.Portable.Common.Exceptions;

namespace IVSoftware.OnePage.Portable.Interface.Nemesis.Tests;

[TestClass]
public sealed class WalkTransactionTests
{
    private enum Id { Source, Ok, Other }

    [TestMethod]
    public void ResponsesAreIndependentAndIrrevocable()
    {
        foreach (var handled in Enum.GetValues<WalkResponse>())
        foreach (var cancel in Enum.GetValues<WalkResponse>())
        {
            var e = new ClickableEventArgs(this, null, ClickableEventType.Clicked, handled, cancel);
            Assert.IsTrue(e.CanContinueWalk);
            e.Handled = true;
            e.Handled = false;
            Assert.IsTrue(e.Handled);
            Assert.IsFalse(e.Cancel);
            Assert.AreEqual(handled == WalkResponse.ContinueWalk, e.CanContinueWalk);
            e.Cancel = true;
            e.Cancel = false;
            Assert.IsTrue(e.Cancel);
            Assert.AreEqual(handled == WalkResponse.ContinueWalk && cancel == WalkResponse.ContinueWalk,
                e.CanContinueWalk);
        }
    }

    [TestMethod]
    public void FirstResultWinsEvenWhenFaultsAreRemediated()
    {
        var e = new ClickableEventArgs(this, ClickableEventType.Clicked) { Cancel = true };
        Assert.IsFalse(e.CanContinueWalk);
        Assert.IsFalse(e.Handled);
        e.Result = Id.Ok;
        e.Result = Id.Ok;
        Assert.IsTrue(e.Handled && e.Cancel);
        var faults = 0;
        Throw.BeginThrowOrAdvise += Observe;
        try
        {
            e.Result = Id.Other;
            e.Result = null;
        }
        finally { Throw.BeginThrowOrAdvise -= Observe; }
        Assert.AreEqual(2, faults);
        Assert.AreEqual(Id.Ok, e.Result);

        void Observe(object? sender, Throw fault)
        {
            if (!ReferenceEquals(sender, e) || fault.Exception is not InvalidOperationException) return;
            faults++;
            fault.Handled = true;
        }
    }

    [TestMethod]
    public void VisitsUseIdentityAndRejectRepeatDelivery()
    {
        var e = new ClickableEventArgs(this, ClickableEventType.Pressed);
        var first = new string('a', 1);
        var second = new string('a', 1);
        Assert.IsTrue(e.TryVisit(first));
        Assert.IsTrue(e.TryVisit(second));
        Assert.ThrowsExactly<InvalidOperationException>(() => e.TryVisit(first));
        Assert.HasCount(2, e.Visited);
        Assert.ThrowsExactly<NotSupportedException>(() => ((ICollection<object>)e.Visited).Clear());
    }

    [TestMethod]
    public void HandoffsSnapshotValuesInOrderWithoutClaimingTheTransaction()
    {
        var e = new ClickableEventArgs(this, ClickableEventType.Clicked);
        var history = e.Handoffs;
        var value = new List<int> { 3 };
        var start = DateTimeOffset.UtcNow;
        e.Handoff(Id.Source, value);
        value.Clear();
        const string raw = "  { \"x\" : 1 }  ";
        e.HandoffJson(Id.Source, raw, "Custom");
        e.Handoff(Id.Source, "plain");
        Assert.HasCount(3, history);
        Assert.AreEqual("[3]", history[0].Json);
        Assert.AreEqual(value.GetType().FullName, history[0].TypeHint);
        Assert.AreEqual(raw, history[1].Json);
        Assert.AreEqual("Custom", history[1].TypeHint);
        Assert.AreEqual("\"plain\"", history[2].Json);
        Assert.IsTrue(history.All(item => Equals(item.OnePageId, Id.Source) &&
            item.Timestamp.Offset == TimeSpan.Zero && item.Timestamp >= start && item.Timestamp <= DateTimeOffset.UtcNow));
        Assert.ThrowsExactly<NotSupportedException>(() => ((ICollection<WalkHandoff>)history).Clear());
        Assert.IsFalse(e.Handled || e.Cancel);
    }

    [TestMethod]
    public void FailedHandoffsKeepHistoryAndPreserveTheUnderlyingError()
    {
        var e = new ClickableEventArgs(this, ClickableEventType.Clicked);
        e.Handoff(Id.Source, 1);
        var cycle = new List<object>();
        cycle.Add(cycle);
        var serialization = Assert.ThrowsExactly<InvalidOperationException>(() => e.Handoff(Id.Source, cycle));
        var parsing = Assert.ThrowsExactly<InvalidOperationException>(() => e.HandoffJson(Id.Source, "{"));
        Assert.IsNotNull(serialization.InnerException);
        Assert.IsNotNull(parsing.InnerException);
        Assert.HasCount(1, e.Handoffs);
        Assert.IsFalse(e.Handled || e.Cancel);
    }
}

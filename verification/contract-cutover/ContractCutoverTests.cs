using System.Collections;
using System.Collections.Specialized;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.Collections;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.Portable.Xml.Linq;

namespace ContractCutover.Checks;

[TestClass, DoNotParallelize]
public sealed class ContractCutoverTests
{
    public enum Probe { Alpha, Beta, Missing }

    [TestMethod]
    public void BothReadOnlyDirectionsObserveTheSameLiveProvider()
    {
        var owner = new OPDualKeyLookupImpl();
        IOnePageDualKeyLookup contract = owner;
        var forward = (IReadOnlyDictionary<Enum, XElement>)contract;
        var reverse = (IReadOnlyDictionary<XElement, Enum>)contract;
        var first = new XElement("first");
        var second = new XElement("second");
        var changes = new List<NotifyCollectionChangedEventArgs>();
        contract.CollectionChanged += (_, e) => changes.Add(e);

        owner[Probe.Alpha] = first;
        owner[Probe.Beta] = second;

        Assert.AreEqual(2, contract.Count);
        Assert.AreSame(first, forward[Probe.Alpha]);
        Assert.AreEqual(Probe.Beta, reverse[second]);
        Assert.IsTrue(forward.TryGetValue(Probe.Beta, out var found));
        Assert.AreSame(second, found);
        Assert.IsTrue(reverse.TryGetValue(first, out var identity));
        Assert.AreEqual(Probe.Alpha, identity);
        CollectionAssert.AreEquivalent(new Enum[] { Probe.Alpha, Probe.Beta }, forward.Keys.ToArray());
        CollectionAssert.AreEquivalent(new[] { first, second }, reverse.Keys.ToArray());
        Assert.AreEqual(2, forward.ToArray().Length);
        Assert.AreEqual(2, reverse.ToArray().Length);
        Assert.IsTrue(changes.Any(e => e.Action == NotifyCollectionChangedAction.Add));
        Assert.IsFalse(typeof(IDictionary).IsAssignableFrom(owner.GetType()));
        Assert.IsFalse(typeof(IDictionary<Enum, XElement>).IsAssignableFrom(owner.GetType()));
        Assert.IsFalse(typeof(IDictionary<XElement, Enum>).IsAssignableFrom(owner.GetType()));

        owner.Clear();
        Assert.AreEqual(0, forward.Count);
        Assert.AreEqual(0, reverse.Count);
    }

    [TestMethod]
    public void MissingKeysHonorBothReadOnlyDictionaryContracts()
    {
        var owner = new OPDualKeyLookupImpl();
        var forward = (IReadOnlyDictionary<Enum, XElement>)owner;
        var reverse = (IReadOnlyDictionary<XElement, Enum>)owner;
        var absent = new XElement("absent");
        Assert.IsFalse(forward.ContainsKey(Probe.Missing));
        Assert.IsFalse(reverse.ContainsKey(absent));
        Assert.IsFalse(forward.TryGetValue(Probe.Missing, out var missingElement));
        Assert.IsNull(missingElement);
        Assert.IsFalse(reverse.TryGetValue(absent, out var missingIdentity));
        Assert.IsNull(missingIdentity);
        Assert.Throws<KeyNotFoundException>(() => _ = forward[Probe.Missing]);
        Assert.Throws<KeyNotFoundException>(() => _ = reverse[absent]);
    }

    [TestMethod]
    public void FrameworkSubstitutesTheBoundLookupBeforePopulation()
    {
        _ = Framework.Model;
        var observedCounts = new List<int>();
        ObjectBoundEventHandler observer = (_, e) =>
        {
            if (e.BoundObject is XBoundAttribute { Tag: OPDualKeyLookupImpl lookup })
                observedCounts.Add(lookup.Count);
        };
        XBoundAttribute.ObjectBound += observer;
        XElement? deck = null;
        try
        {
            deck = Framework.AddDeck<Probe>();
            var lookup = deck.DescendantsAndSelf().Attributes().OfType<XBoundAttribute>()
                .Select(attribute => attribute.Tag).OfType<OPDualKeyLookupImpl>().Single();
            Assert.AreEqual(1, observedCounts.Count);
            Assert.AreEqual(0, observedCounts[0]);
            Assert.IsTrue(((IReadOnlyDictionary<Enum, XElement>)lookup).ContainsKey(Probe.Alpha));
            var forward = (IReadOnlyDictionary<Enum, XElement>)lookup;
            var reverse = (IReadOnlyDictionary<XElement, Enum>)lookup;
            Assert.AreEqual(Probe.Alpha, reverse[forward[Probe.Alpha]]);
        }
        finally
        {
            XBoundAttribute.ObjectBound -= observer;
            deck?.Remove();
        }
    }

    [TestMethod]
    public void PciContractRetainsOneProviderPerPropertyInTheOriginalDictionary()
    {
        var owner = new PCIAuthorityDictionary();
        IOnePagePCIAuthorityDictionary contract = owner;
        var first = contract["Text"];
        Assert.AreSame(first, contract["Text"]);
        Assert.AreSame(first, owner["Text"]);
        Assert.AreNotSame(first, contract["IsVisible"]);
        Assert.AreEqual(2, owner.Count);
    }

    [TestMethod]
    public void CanonicalDrawerAndPeerContractsExposeTheirInterfaceTypes()
    {
        Assert.AreEqual(typeof(IReadOnlyList<IOnePageButton>),
            typeof(IOnePageMenuDrawer).GetProperty("Buttons")!.PropertyType);
        Assert.AreEqual(typeof(IOnePageDualKeyLookup),
            typeof(IOnePageMappable).GetProperty("DKL")!.PropertyType);
        Assert.AreEqual(typeof(IOnePagePCIAuthorityDictionary),
            typeof(IOnePagePortableContext).GetProperty("PCIAuthorities")!.PropertyType);
        Assert.AreEqual(typeof(IOnePagePCIAuthorityDictionary),
            typeof(IOnePageClickable).GetProperty("PCIAuthorities")!.PropertyType);
    }
}

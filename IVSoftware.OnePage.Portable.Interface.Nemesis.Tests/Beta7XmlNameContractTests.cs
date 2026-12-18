using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;

namespace IVSoftware.OnePage.Portable.Interface.Nemesis.Tests;

/// <summary>
/// Guards the single shared XML vocabulary and its existing sort order.
/// </summary>
[TestClass]
public sealed class Beta7XmlNameContractTests
{
    /// <summary>
    /// Rejects duplicate public type identities anywhere in the Interface assembly.
    /// </summary>
    [TestMethod]
    public void XmlNameEnumsHaveOnePublicIdentityEach()
    {
        var exported = typeof(StdOnePageXAttributeName).Assembly.GetExportedTypes();
        foreach (var expected in new[] { typeof(StdOnePageXAttributeName), typeof(StdOnePageXElementName) })
        {
            var matches = exported.Where(type => type.Name == expected.Name).ToArray();
            Assert.HasCount(1, matches);
            Assert.AreSame(expected, matches[0]);
            Assert.AreEqual("IVSoftware.OnePage.Portable.Interface.Mappable.Enums", matches[0].Namespace);
        }
    }

    /// <summary>
    /// Preserves attribute names and values used for XML emission and sorting.
    /// </summary>
    [TestMethod]
    public void CanonicalAttributeVocabularyAndValuesAreUnchanged()
    {
        CollectionAssert.AreEqual(new[]
        {
            "type=0", "opdkl=1", "opm=2", "opid=3", "opview=4",
            "opclickable=5", "opbutton=6", "opstk=7", "opnsb=8", "opmd=9",
            "opdeckhost=10", "opdeck=11", "ophome=12",
        }, Describe(typeof(StdOnePageXAttributeName)));
    }

    /// <summary>
    /// Preserves element names and values without activating deferred vocabulary.
    /// </summary>
    [TestMethod]
    public void CanonicalElementVocabularyAndValuesAreUnchanged()
    {
        CollectionAssert.AreEqual(new[]
        {
            "root=0", "xop=1", "config=2", "deck=3", "menuitem=4", "model=5", "tbd=6",
        }, Describe(typeof(StdOnePageXElementName)));
    }

    private static string[] Describe(Type type) => Enum.GetNames(type)
        .Select(name => $"{name}={Convert.ToInt32(Enum.Parse(type, name))}")
        .ToArray();
}

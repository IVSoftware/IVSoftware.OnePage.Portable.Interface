using System.Reflection;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Disposable;

namespace IVSoftware.OnePage.Portable.Interface.Nemesis.Tests;

/// <summary>
/// Nemesis-generated verification of beta.5 declarations and default-selection failure policy.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the existing contract checks.
/// - Exercises Interface directly without concrete Mappable or platform implementations.
/// </remarks>
[TestClass, DoNotParallelize]
public sealed class Nemesis_Beta5ContractTests
{
    /// <summary>
    /// Supplies compile-time and unilateral requirements on an interface declaration.
    /// </summary>
    [OnePageType<IOnePageMappable>]
    [OnePageTypes(typeof(IOnePageMappable), typeof(IOnePageConfigurable))]
    [OnePageTypes("Unilateral.Runtime.Peer", "Unilateral.Runtime.TEA")]
    public interface IDeclaredContract { }

    /// <summary>
    /// Supplies the name-only singular form on an interface declaration.
    /// </summary>
    [OnePageType("Unilateral.Runtime.Peer")]
    public interface INamedContract { }

    /// <summary>
    /// Covers enum-level metadata and independent default and bootstrap membership.
    /// </summary>
    [OnePageType("Unilateral.Runtime.Deck")]
    [OnePageTypes(typeof(IOnePageMappable))]
    [OnePageTypes("Unilateral.Runtime.DeckTEA")]
    public enum Launch
    {
        [OnePageDefault, OnePageType<IOnePageMappable>]
        [OnePageTypes(typeof(IOnePageMappable))]
        [OnePageTypes("Unilateral.Runtime.ViewTEA")]
        Default = 0,
        [OnePageBootstrap, OnePageType("Unilateral.Runtime.Secondary")]
        BootstrapOnly = 1,
        [OnePageBootstrap]
        Other = 2,
    }

    /// <summary>
    /// Supplies a nonzero default with bootstrap readiness on the same member.
    /// </summary>
    public enum NonzeroDefault { Ordinary, [OnePageDefault, OnePageBootstrap] Selected = 7 }

    /// <summary>
    /// Supplies the absence case independently of the enum's numeric zero.
    /// </summary>
    public enum NoDefault { Ordinary }

    /// <summary>
    /// Supplies two marked fields whose shared underlying value must not hide duplication.
    /// </summary>
    public enum DuplicateDefault { [OnePageDefault] First = 3, [OnePageDefault] Alias = 3 }

    /// <summary>
    /// Checks typed and unilateral metadata on all three supported declaration targets.
    /// </summary>
    [TestMethod]
    public void TypedAndNamedRequirementsRemainDistinctAcrossSupportedTargets()
    {
        var typed = typeof(IDeclaredContract).GetCustomAttribute<OnePageTypeAttribute>()!;
        Assert.AreSame(typeof(IOnePageMappable), typed.Type);
        Assert.IsNull(typed.Name);
        var named = typeof(INamedContract).GetCustomAttribute<OnePageTypeAttribute>()!;
        Assert.AreEqual("Unilateral.Runtime.Peer", named.Name);
        Assert.IsNull(named.Type, "Metadata inspection must not resolve a unilateral name.");
        CollectionAssert.AreEquivalent(new[]
        {
            "types=IOnePageMappable,IOnePageConfigurable;names=",
            "types=;names=Unilateral.Runtime.Peer,Unilateral.Runtime.TEA",
        }, Describe(typeof(IDeclaredContract)));

        Assert.AreEqual("Unilateral.Runtime.Deck", typeof(Launch).GetCustomAttribute<OnePageTypeAttribute>()!.Name);
        Assert.AreEqual(2, Describe(typeof(Launch)).Length);
        var field = typeof(Launch).GetField(nameof(Launch.Default))!;
        Assert.AreSame(typeof(IOnePageMappable), field.GetCustomAttribute<OnePageTypeAttribute>()!.Type);
        CollectionAssert.AreEquivalent(new[]
        {
            "types=IOnePageMappable;names=",
            "types=;names=Unilateral.Runtime.ViewTEA",
        }, Describe(field));
        Assert.IsNull(typeof(Launch).GetField(nameof(Launch.BootstrapOnly))!
            .GetCustomAttribute<OnePageTypeAttribute>()!.Type);
    }

    /// <summary>
    /// Checks target restrictions and singular versus plural multiplicity independently.
    /// </summary>
    [TestMethod]
    public void UsageTargetsAndMultiplicityMatchThePublicContract()
    {
        var expected = AttributeTargets.Enum | AttributeTargets.Field | AttributeTargets.Interface;
        foreach (var type in new[] { typeof(OnePageTypeAttribute), typeof(OnePageTypeAttribute<>), typeof(OnePageTypesAttribute) })
        {
            var usage = type.GetCustomAttribute<AttributeUsageAttribute>(inherit: true)!;
            Assert.AreEqual(expected, usage.ValidOn, type.Name);
            Assert.IsFalse(usage.Inherited, type.Name);
            Assert.AreEqual(type == typeof(OnePageTypesAttribute), usage.AllowMultiple, type.Name);
        }
    }

    /// <summary>
    /// Checks that plural declarations retain every requirement and snapshot caller arrays.
    /// </summary>
    [TestMethod]
    public void PluralRequirementsAreImmutableSnapshotsRatherThanFallbackSelections()
    {
        Type[] moreTypes = [typeof(IOnePageConfigurable)];
        string[] moreNames = ["Unilateral.Runtime.TEA"];
        var typed = new OnePageTypesAttribute(typeof(IOnePageMappable), moreTypes);
        var named = new OnePageTypesAttribute("Unilateral.Runtime.Peer", moreNames);
        moreTypes[0] = typeof(string);
        moreNames[0] = "changed";
        CollectionAssert.AreEqual(new[] { typeof(IOnePageMappable), typeof(IOnePageConfigurable) }, typed.Types.ToArray());
        CollectionAssert.AreEqual(new[] { "Unilateral.Runtime.Peer", "Unilateral.Runtime.TEA" }, named.Names.ToArray());
        Assert.AreEqual(0, typed.Names.Count);
        Assert.AreEqual(0, named.Types.Count);
        Assert.ThrowsExactly<NotSupportedException>(() => ((IList<Type>)typed.Types)[0] = typeof(string));
        Assert.ThrowsExactly<NotSupportedException>(() => ((IList<string>)named.Names)[0] = "changed");
    }

    /// <summary>
    /// Distinguishes boxed zero, nonzero defaults, and the absence of a declaration.
    /// </summary>
    [TestMethod]
    public void DefaultLookupReturnsTheOriginalEnumValueOrNull()
    {
        Enum? zero = typeof(Launch).GetOnePageDefault();
        Assert.IsNotNull(zero);
        Assert.AreEqual(typeof(Launch), zero.GetType());
        Assert.AreEqual((Enum)Launch.Default, zero);
        Assert.AreEqual((Enum)NonzeroDefault.Selected, typeof(NonzeroDefault).GetOnePageDefault());
        Assert.IsNull(typeof(NoDefault).GetOnePageDefault());
    }

    /// <summary>
    /// Requires duplicate default fields to fail even when their underlying values alias.
    /// </summary>
    [TestMethod]
    public void DuplicateDefaultsThrowOrAdviseOnceAndReturnNullWhenHandled()
    {
        var type = typeof(DuplicateDefault);
        var error = Assert.ThrowsExactly<InvalidOperationException>(() => type.GetOnePageDefault());
        StringAssert.Contains(error.Message, nameof(DuplicateDefault.First));
        StringAssert.Contains(error.Message, nameof(DuplicateDefault.Alias));
        var signals = new List<Throw>();
        using var observation = type.WithOnDispose(
            onInit: (_, _) => Throw.BeginThrowOrAdvise += Handle,
            onDispose: (_, _) => Throw.BeginThrowOrAdvise -= Handle);
        Assert.IsNull(type.GetOnePageDefault());
        Assert.AreEqual(1, signals.Count);
        Assert.IsInstanceOfType<InvalidOperationException>(signals[0].Exception);
        Assert.AreEqual(2, type.GetFields(BindingFlags.Public | BindingFlags.Static)
            .Count(field => field.IsDefined(typeof(OnePageDefaultAttribute), false)));

        // Handle only this receiver's expected diagnostic; unrelated failures must escape.
        void Handle(object? sender, Throw args)
        {
            if (ReferenceEquals(sender, type) && args.Exception is InvalidOperationException)
            {
                signals.Add(args);
                args.Handled = true;
            }
        }
    }

    /// <summary>
    /// Requires non-enum receivers to use the public failure policy in both modes.
    /// </summary>
    [TestMethod]
    public void NonEnumReceiverThrowsOrAdvisesAndReturnsNullWhenHandled()
    {
        var type = typeof(IOnePageMappable);
        Assert.ThrowsExactly<ArgumentException>(() => type.GetOnePageDefault());
        int signals = 0;
        using var observation = type.WithOnDispose(
            onInit: (_, _) => Throw.BeginThrowOrAdvise += Handle,
            onDispose: (_, _) => Throw.BeginThrowOrAdvise -= Handle);
        Assert.IsNull(type.GetOnePageDefault());
        Assert.AreEqual(1, signals);

        void Handle(object? sender, Throw args)
        {
            if (ReferenceEquals(sender, type) && args.Exception is ArgumentException)
            {
                signals++;
                args.Handled = true;
            }
        }
    }

    /// <summary>
    /// Keeps splash-readiness declarations independent from default destination selection.
    /// </summary>
    [TestMethod]
    public void BootstrapMembershipDoesNotChangeDefaultSelection()
    {
        var members = typeof(Launch).GetFields(BindingFlags.Public | BindingFlags.Static);
        CollectionAssert.AreEquivalent(new[] { nameof(Launch.BootstrapOnly), nameof(Launch.Other) },
            members.Where(field => field.IsDefined(typeof(OnePageBootstrapAttribute), false)).Select(field => field.Name).ToArray());
        Assert.IsFalse(typeof(Launch).GetField(nameof(Launch.Default))!.IsDefined(typeof(OnePageBootstrapAttribute), false));
        Assert.AreEqual((Enum)Launch.Default, typeof(Launch).GetOnePageDefault());
        Assert.IsTrue(typeof(NonzeroDefault).GetField(nameof(NonzeroDefault.Selected))!.IsDefined(typeof(OnePageBootstrapAttribute), false));
        Assert.AreEqual((Enum)NonzeroDefault.Selected, typeof(NonzeroDefault).GetOnePageDefault());
    }

    /// <summary>
    /// Confirms that a consuming assembly can inspect these contracts without concrete Mappable.
    /// </summary>
    [TestMethod]
    public void PublicContractSurfaceHasNoConcreteOnePageDependency()
    {
        var assembly = typeof(IOnePageMappable).Assembly;
        Assert.AreSame(assembly, typeof(IOnePageConfigurable).Assembly);
        Assert.AreSame(assembly, typeof(IOnePageFramework).Assembly);
        Assert.AreSame(assembly, typeof(InitializingXBAEventArgs).Assembly);
        Assert.IsNull(typeof(IOnePageMappable).GetProperty("XBA"));
        Assert.IsTrue(typeof(InitializingXBAEventArgs).GetProperty("XBA")!.GetMethod!.IsPublic);
        Assert.IsTrue(typeof(InitializingXBAEventArgs).GetProperty("XBA")!.SetMethod!.IsPublic);
        Assert.AreSame(assembly, typeof(IOnePageBindableConfiguration).Assembly);
        Assert.AreSame(assembly, typeof(OnePageTypeAttribute).Assembly);
        Assert.AreSame(assembly, typeof(OnePageDefaultAttribute).Assembly);
        Assert.AreSame(assembly, typeof(OnePageBootstrapAttribute).Assembly);
        Assert.IsFalse(assembly.GetReferencedAssemblies().Any(name =>
            name.Name == "IVSoftware.OnePage.Portable.Mappable" || name.Name!.StartsWith("IVSoftware.OnePage.Maui")));
        Assert.IsFalse(AppDomain.CurrentDomain.GetAssemblies().Any(loaded => loaded.GetName().Name == "IVSoftware.OnePage.Portable.Mappable"));
        Assert.IsNull(assembly.GetType("IVSoftware.OnePage.Portable.Interface.Views.Attributes.OnePageTemplateAttribute"));
        Assert.IsNull(assembly.GetType("IVSoftware.OnePage.Portable.Interface.Views.Attributes.OnePageTypeAttribute"));
        Assert.IsTrue(typeof(IOnePageBindableConfiguration).GetProperty("Configuration")!.GetMethod!.IsPublic);
        Assert.IsTrue(typeof(IOnePageBindableConfiguration).GetProperty("Configuration")!.SetMethod!.IsPublic);
        Assert.IsNull(typeof(IOnePageConfigurable).GetProperty("Config"));
    }

    /// <summary>
    /// Produces a readable metadata witness while retaining order within each requirement list.
    /// </summary>
    private static string[] Describe(MemberInfo declaration)
        => declaration.GetCustomAttributes<OnePageTypesAttribute>(false)
            .Select(attribute => $"types={string.Join(",", attribute.Types.Select(type => type.Name))};names={string.Join(",", attribute.Names)}")
            .ToArray();
}

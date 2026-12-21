using IVSoftware.OnePage.Portable.Interface.Mappable;

namespace IVSoftware.OnePage.Portable.Interface.Nemesis.Tests;

/// <summary>
/// Nemesis-generated verification of independent configuration roles and optional event payloads.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification of the beta.6 public contract.
/// - Exercises Interface without concrete Mappable or platform implementations.
/// </remarks>
[TestClass]
public sealed class Nemesis_Beta6ConfigurationContractTests
{
    /// <summary>
    /// Guards configuration entry points, independent state binding, and the untyped notification delegate.
    /// </summary>
    [TestMethod]
    public void ConfigurationRolesRemainIndependent()
    {
        var configurable = typeof(IOnePageConfigurable);
        var bindable = typeof(IOnePageBindableConfiguration);

        // Configuration operations remain available without requiring a binding role.
        Assert.AreEqual(0, configurable.GetInterfaces().Length);
        Assert.AreEqual(0, configurable.GetProperties().Length);
        var configure = configurable.GetMethods().Where(method => method.Name == "Configure").ToArray();
        Assert.AreEqual(3, configure.Length);
        Assert.IsTrue(configure.Any(method => !method.IsGenericMethod &&
            method.GetParameters() is [{ ParameterType: var type }] && type == typeof(Type)));
        Assert.IsTrue(configure.Any(method => !method.IsGenericMethod &&
            method.GetParameters() is [{ ParameterType: var type }] && type == typeof(Enum)));
        var generic = configure.Single(method => method.IsGenericMethodDefinition);
        Assert.AreEqual(0, generic.GetParameters().Length);
        var argument = generic.GetGenericArguments().Single();
        Assert.IsTrue(argument.GenericParameterAttributes.HasFlag(
            System.Reflection.GenericParameterAttributes.NotNullableValueTypeConstraint));
        CollectionAssert.Contains(argument.GetGenericParameterConstraints(), typeof(Enum));
        Assert.IsTrue(configure.All(method => method.ReturnType == typeof(void)));

        // EventHandler accepts both EventArgs.Empty and specialized EventArgs.
        Assert.AreEqual(typeof(EventHandler), configurable.GetEvent("ConfigurationChanged")!.EventHandlerType);
        Assert.AreEqual(1, configurable.GetEvents().Length);

        Assert.AreEqual(0, bindable.GetInterfaces().Length);
        Assert.AreEqual(0, bindable.GetEvents().Length);
        Assert.IsFalse(bindable.GetMethods().Any(method => method.Name == "Configure"));
        Assert.AreEqual(2, bindable.GetProperties().Length);
        foreach (var (name, type) in new[] { ("Configuration", typeof(Type)), ("Preset", typeof(Enum)) })
        {
            var property = bindable.GetProperty(name)!;
            Assert.AreEqual(type, property.PropertyType);
            Assert.IsTrue(property.GetMethod!.IsPublic);
            Assert.IsTrue(property.SetMethod!.IsPublic);
        }
    }
}

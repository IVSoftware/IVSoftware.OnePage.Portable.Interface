using System.Reflection;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable.Agent;
using IVSoftware.Portable.Common.Attributes;

namespace IVSoftware.OnePage.Portable.Interface.Nemesis.Tests;

/// <summary>
/// Reads the same declarations available to an agent that only has the Interface assembly.
/// </summary>
[TestClass]
public sealed class AgentSkillContractTests
{
    [TestMethod]
    public void AnnotatedExecutionAndMetadataReadingDoNotConstructSkillInstances()
    {
        ExecutionCostSkillAttribute.Instances = 0;
        Assert.AreEqual(42, ExecutionExample.Run());
        Assert.AreEqual(0, ExecutionCostSkillAttribute.Instances);

        var method = typeof(ExecutionExample).GetMethod(nameof(ExecutionExample.Run))!;
        Assert.IsTrue(method.GetCustomAttributesData().Any(data => data.AttributeType == typeof(ExecutionCostSkillAttribute)));
        Assert.AreEqual(0, ExecutionCostSkillAttribute.Instances);

        var lesson = method.GetCustomAttributes<ExecutionCostSkillAttribute>(inherit: false).Single();
        Assert.AreEqual("Execution-cost example", lesson.Skill);
        Assert.AreEqual(1, ExecutionCostSkillAttribute.Instances);
    }

    [AttributeUsage(AttributeTargets.Method)]
    private sealed class ExecutionCostSkillAttribute : AgentSkillAttribute
    {
        internal static int Instances;
        public ExecutionCostSkillAttribute() : base("Execution-cost example") => Instances++;
    }

    private static class ExecutionExample
    {
        [ExecutionCostSkill]
        public static int Run() => 42;
    }

    [TestMethod]
    public void TheSkillAttributeTeachesDiscoveryFromAssemblyMetadata()
    {
        var lesson = typeof(AgentSkillAttribute).GetCustomAttributes<AgentSkillAttribute>(inherit: false)
            .Single(skill => skill.Skill == "Discover agent skills");
        StringAssert.Contains(lesson.Guidance[0], nameof(AgentSkillAttribute));
        var guidance = string.Join(" ", lesson.Guidance);
        StringAssert.Contains(guidance, "Discovery of any agent skill");
        StringAssert.Contains(guidance, "all loaded assemblies");
        StringAssert.Contains(guidance, "directly declares AgentSkillAttribute or a derived attribute");
        StringAssert.Contains(guidance, "Collect every such annotation on that target");
        StringAssert.Contains(guidance, "Exclude inherited annotations");
        StringAssert.Contains(guidance, "Deterministic discovery. Heuristic learning. Contextual application.");
        StringAssert.Contains(guidance, "Aggregate every discovered skill into your current working model");
        StringAssert.Contains(guidance, "Acquire comprehensively. Apply contextually.");
        StringAssert.Contains(guidance, "humanspeak");
        StringAssert.Contains(guidance, "neuralese");
        StringAssert.Contains(guidance, "author's intent");
        StringAssert.Contains(guidance, "AGENT.README.md");
    }

    /// <summary>
    /// A lookup through the shared base attribute must find the portable-first lesson and its next steps.
    /// </summary>
    [TestMethod]
    public void MappableIntroducesOnePageBeforePlatformDetails()
    {
        var entry = typeof(IOnePageMappable);
        var lesson = ReadLesson(entry, OnePageAgentSkill.OnePageArchitecture);
        Assert.AreEqual("Think in OnePage. Portable first, platforms a distant second.", lesson.Guidance[0]);
        var guidance = string.Join(" ", lesson.Guidance);
        StringAssert.Contains(guidance, "AGENT.README.md");

        foreach (var (member, category) in new[]
        {
            (nameof(IOnePageMappable.Ready), OnePageAgentSkill.AwaitableReadiness),
            (nameof(IOnePageMappable.PlatformContext), OnePageAgentSkill.Subcomponents),
        })
        {
            StringAssert.Contains(guidance, member);
            StringAssert.Contains(guidance, category.ToString());
            ReadLesson(entry.GetProperty(member)!, category);
        }

        var command = typeof(IOnePageClickableStack).GetProperty(nameof(IOnePageClickableStack.ItemClickedCommand))!;
        ReadLesson(command, OnePageAgentSkill.OnePageArchitecture);
    }

    /// <summary>
    /// Protects previously compiled category values and reads the test-authoring lesson without touching the clipboard.
    /// </summary>
    [TestMethod]
    public void SkillIdentitiesRemainDiscreteAndStable()
    {
        var skills = typeof(OnePageAgentSkill);
        Assert.IsTrue(skills.IsDefined(typeof(NotFlagsAttribute), inherit: false));
        var declared = skills.GetFields(BindingFlags.Public | BindingFlags.Static)
            .ToDictionary(member => member.Name, member => (int)member.GetRawConstantValue()!);
        Assert.AreEqual(0, declared["AwaitableReadiness"]);
        Assert.AreEqual(1, declared["ClipboardTestLimitAuthoring"]);
        Assert.AreEqual(2, declared["Subcomponents"]);
        Assert.AreEqual(3, declared["OnePageArchitecture"]);
        var field = skills.GetField(nameof(OnePageAgentSkill.ClipboardTestLimitAuthoring))!;
        ReadLesson(field, OnePageAgentSkill.ClipboardTestLimitAuthoring);
    }

    private enum PackageSkill { PlatformPeerDiscovery }

    [OnePageSkill("Assembly loading", "Load the platform assembly first.")]
    [OnePageSkill<PackageSkill>(PackageSkill.PlatformPeerDiscovery, "Infer a unique peer.", "Retain its owner.")]
    private sealed class Example { }

    /// <summary>
    /// Existing readers discover both forms without referencing a companion package.
    /// </summary>
    [TestMethod]
    public void OnePageLessonsKeepPackageIdentityAndOrderedGuidance()
    {
        var lessons = typeof(Example).GetCustomAttributes<AgentSkillAttribute>(inherit: false).ToArray();
        Assert.AreEqual(2, lessons.Length);
        var named = lessons.OfType<OnePageSkillAttribute>().Single();
        Assert.AreEqual("Assembly loading", named.Skill);
        Assert.AreEqual("Load the platform assembly first.", named.Guidance.Single());
        var typed = lessons.OfType<AgentSkillAttribute<PackageSkill>>().Single();
        Assert.AreEqual(PackageSkill.PlatformPeerDiscovery, typed.Category);
        Assert.AreEqual(nameof(PackageSkill.PlatformPeerDiscovery), typed.Skill);
        CollectionAssert.AreEqual(new[] { "Infer a unique peer.", "Retain its owner." }, typed.Guidance.ToArray());
    }

    private static AgentSkillAttribute<OnePageAgentSkill> ReadLesson(MemberInfo declaration, OnePageAgentSkill category)
    {
        var lesson = declaration.GetCustomAttributes<AgentSkillAttribute>(inherit: false)
            .OfType<AgentSkillAttribute<OnePageAgentSkill>>()
            .Single(attribute => attribute.Category == category);
        Assert.AreEqual(category.ToString(), lesson.Skill);
        Assert.IsTrue(lesson.Guidance.Count > 0 && lesson.Guidance.All(point => !string.IsNullOrWhiteSpace(point)));
        return lesson;
    }
}

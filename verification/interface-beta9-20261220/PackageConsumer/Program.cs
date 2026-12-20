using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.Portable;

// Nemesis package checkpoint: exercise the signed archive's public surface and glyph discovery.
var assembly = typeof(IOnePageMappable).Assembly;
Require(assembly.GetName().GetPublicKeyToken() is { Length: 8 }, "Strong-name public key token is absent.");
using (var stream = File.OpenRead(assembly.Location))
using (var pe = new PEReader(stream))
{
    Require((pe.PEHeaders.CorHeader!.Flags & CorFlags.StrongNameSigned) != 0, "Strong-name signed flag is absent.");
}
var exported = assembly.GetExportedTypes();
Require(!exported.Any(type => type.Name is "IOnePageFramework" or "InitializingXBAEventArgs"), "Internal candidates leaked into the public API.");
Require(typeof(IOnePageMappable).GetProperty("Ready")!.PropertyType == typeof(Task), "Ready does not expose Task.");
Require(typeof(IOnePageMappable).GetProperty("XBA") is null, "Removed XBA contract is present.");
Require(typeof(IOnePageButton).GetProperty("GlyphAutoPadding")!.PropertyType == typeof(double?), "GlyphAutoPadding is not nullable.");
Require(typeof(IOnePageMappable).IsAssignableFrom(typeof(IOnePageDualKeyLookup)), "Dual-key lookup lost OnePage participation.");

var resource = assembly.GetManifestResourceNames().Single(name => name.EndsWith("onepage_icons.config.json", StringComparison.Ordinal));
using var catalogStream = assembly.GetManifestResourceStream(resource)!;
using var catalog = JsonDocument.Parse(catalogStream);
var catalogCodes = catalog.RootElement.GetProperty("glyphs").EnumerateArray()
    .Select(item => item.GetProperty("code").GetInt32()).ToHashSet();
Require(typeof(StdOnePageIcons).ToCssFontName() == "onepage-icons", "Unexpected icon font alias.");
var icons = Enum.GetValues<StdOnePageIcons>();
var resolved = icons.Select(icon => ((Enum)icon).ToGlyph()).ToArray();
Require(resolved.Length == 20 && resolved.Distinct().Count() == 20, "The twenty declared icons did not resolve uniquely.");
Require(resolved.All(glyph => !string.IsNullOrEmpty(glyph) && catalogCodes.Contains(char.ConvertToUtf32(glyph, 0))), "A resolved icon is absent from the packaged catalog.");

var guidance = new[] { "original lesson" };
var annotation = new AgentSkillAttribute("Package checkpoint", guidance);
guidance[0] = "mutated outside the annotation";
Require(annotation.Guidance.Single() == "original lesson", "Annotation guidance retained a mutable caller array.");
Require(typeof(AgentSkillAttribute).GetCustomAttribute<AttributeUsageAttribute>()!.AllowMultiple, "Agent skills are not repeatable.");
Require(new OnePageBooleanFlagsAttribute().Policy == OnePageBooleanPolicy.AnyFalseIsFalse, "Boolean flag default changed.");

Console.WriteLine(JsonSerializer.Serialize(new
{
    assembly = assembly.Location,
    publicKeyToken = Convert.ToHexString(assembly.GetName().GetPublicKeyToken()!),
    resource,
    icons = icons.Length,
    passed = true,
}, new JsonSerializerOptions { WriteIndented = true }));

static void Require(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

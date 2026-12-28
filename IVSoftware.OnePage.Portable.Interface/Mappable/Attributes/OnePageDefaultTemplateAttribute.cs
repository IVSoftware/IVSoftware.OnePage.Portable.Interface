using System;
using System.Reflection;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;

/// <summary>Declares a record's default card contract or concrete view.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public abstract class OnePageDefaultTemplateAttribute : OnePageAttribute
{
    public abstract Type TemplateType { get; }

    // Different closed generic attributes can coexist up the inheritance chain.
    public static Type? Resolve(Type recordType)
    {
        for (Type? type = recordType; type != null; type = type.BaseType)
            if (type.GetCustomAttribute<OnePageDefaultTemplateAttribute>(inherit: false) is { } declaration)
                return declaration.TemplateType;
        return null;
    }
}

public sealed class OnePageDefaultTemplateAttribute<TTemplate> : OnePageDefaultTemplateAttribute
{
    public override Type TemplateType => typeof(TTemplate);
}

using IVSoftware.OnePage.Portable.Interface.Clickables;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;

[AttributeUsage(AttributeTargets.Field)]
public sealed class OnePageGroupAttribute : OnePageAttribute
{
    public OnePageGroupAttribute(object group) => Group = (Enum)group;
    public Enum Group { get; }
}

/// <summary>Decorate the group identity. Its members belong to one configured stack.</summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class OnePageRadioAttribute : OnePageAttribute
{
    public OnePageRadioAttribute(RadioBehavior behavior = RadioBehavior.Standard, bool raiseReselection = false)
    {
        Behavior = behavior;
        RaiseReselection = raiseReselection;
    }

    public RadioBehavior Behavior { get; }
    public bool RaiseReselection { get; }
}

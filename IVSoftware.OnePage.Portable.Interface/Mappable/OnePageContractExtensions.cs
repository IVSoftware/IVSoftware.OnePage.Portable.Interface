using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using System.Reflection;
namespace IVSoftware.OnePage.Portable.Interface.Mappable;

public static class OnePageContractExtensions
{

    /// <summary>
    /// - Retrieves a OnePage attribute applied to an Enum member, or null if not found.
    /// - Throws if multiple attributes of type TAttr are applied to the same Enum member.
    /// - To retrieve intentional multiple attributes, call GetOnePageAttributes() instead.
    /// </summary>
    public static TAttr? GetOnePageAttribute<TAttr>(this Enum opid)
        where TAttr : OnePageAttribute
        => opid
            .GetType()
            .GetField(opid.ToString())
            ?.GetCustomAttributes<TAttr>()
            .SingleOrDefault();

    /// <summary>
    /// Retrieves a OnePage attribute applied to a type, typically an Enum type used in OnePage configuration.
    /// Returns null if the attribute is not found.
    /// </summary>
    public static TAttr? GetOnePageAttribute<TAttr>(this Type enumType)
        where TAttr : OnePageAttribute
        => enumType.GetCustomAttribute<TAttr>(inherit: false);

    /// <summary>
    /// Retrieves all matching declarations on an enum member, including repeatable attributes.
    /// </summary>
    public static IEnumerable<TAttr> GetOnePageAttributes<TAttr>(this Enum opid)
        where TAttr : OnePageAttribute
        => opid
            .GetType()
            .GetField(opid.ToString())
            ?.GetCustomAttributes<TAttr>(inherit: false)
            ?? Enumerable.Empty<TAttr>();

    /// <summary>
    /// Retrieves all matching declarations on a type without including inherited attributes.
    /// </summary>
    public static IEnumerable<TAttr> GetOnePageAttributes<TAttr>(this Type type)
        where TAttr : OnePageAttribute
        => type.GetCustomAttributes<TAttr>(inherit: false);

}

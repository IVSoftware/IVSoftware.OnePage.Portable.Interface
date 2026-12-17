using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;

using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.SQLiteMarkdown;
using IVSoftware.Portable.Xml.Linq;
using Newtonsoft.Json.Converters;
using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Interface.Mappable
{
    /// <summary>
    /// Defines the portable peer and its writable platform companion reference.
    /// </summary>
    public interface IOnePagePortableContext
        : INotifyPropertyChanged
    {
        /// <summary>
        /// Allows the paired platform peer to attach itself.
        /// </summary>
        /// <remarks>
        /// Implement this property explicitly.
        /// </remarks>
        [OnePageImmutable]
        [OnePageGuidance("Explicit call site is recommended.")]
        IOnePagePlatformContext? PlatformContext { get; set; }

        /// <summary>
        /// Retains the shared per-property authority providers for this peer pair.
        /// </summary>
        IOnePagePCIAuthorityDictionary PCIAuthorities { get; }

        [OnePageGuidance("Explicit call site is recommended.")]
        void RaiseEvent<T>(object? sender, T e);
    }

    /// <summary>
    /// Defines the platform peer and its writable portable companion reference.
    /// </summary>
    public interface IOnePagePlatformContext
        : INotifyPropertyChanged
    {
        /// <summary>
        /// Announces each native component lifetime after platform initialization completes.
        /// </summary>
        /// <remarks>
        /// Raised on the platform UI thread after reciprocal peer attachment.
        /// Native availability does not imply layout completion or visibility.
        /// </remarks>
        event EventHandler? PlatformComponentCreated;

        /// <summary>
        /// Allows the paired portable peer to attach itself.
        /// </summary>
        /// <remarks>
        /// Implement this property explicitly.
        /// </remarks>
        [OnePageImmutable, OnePageGuidance("Explicit call site is recommended.")]
        IOnePagePortableContext PortableContext { get; set; }
    }

    /// <summary>
    /// Sentinel interface to define properties using <see cref="OnePageTypeExchangeAbstractionAttribute"/>
    /// </summary>
    public interface IOnePageTypeExchangeAbstraction { }

    public interface IOnePageConfigurable
    {
        void Configure(Type type);
        void Configure<T>() where T : struct, Enum;
        void Configure(Enum preset);

        event EventHandler<ConfigurationChangedEventArgs> ConfigurationChanged;
    }

    public interface IOnePageBindableConfiguration
    {
        Type? Configuration { get; set; }

        Enum? Preset { get; set; }
    }
}

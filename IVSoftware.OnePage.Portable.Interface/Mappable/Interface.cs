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

    /// <summary>
    /// Applies configuration without requiring bindable state properties.
    /// </summary>
    public interface IOnePageConfigurable
    {
        /// <summary>
        /// Applies the configuration identified by its type.
        /// </summary>
        void Configure(Type type);

        /// <summary>
        /// Applies the configuration identified by an enum type.
        /// </summary>
        void Configure<T>() where T : struct, Enum;

        /// <summary>
        /// Applies the configuration identified by a preset.
        /// </summary>
        void Configure(Enum preset);

        /// <summary>
        /// Announces a configuration change with an optional specialized payload.
        /// </summary>
        /// <remarks>
        /// Implementations may supply EventArgs.Empty or ConfigurationChangedEventArgs.
        /// Subscribers must not assume a specialized payload.
        /// </remarks>
        event EventHandler ConfigurationChanged;
    }

    /// <summary>
    /// Exposes writable configuration state for binding independently of Configure operations.
    /// </summary>
    /// <remarks>
    /// These properties expose current state; they do not preserve an earlier notification's state.
    /// Implementations define how property changes coordinate with configuration and notifications.
    /// </remarks>
    public interface IOnePageBindableConfiguration
    {
        /// <summary>
        /// Gets or sets the current configuration type.
        /// </summary>
        Type? Configuration { get; set; }

        /// <summary>
        /// Gets or sets the current preset.
        /// </summary>
        Enum? Preset { get; set; }
    }
}

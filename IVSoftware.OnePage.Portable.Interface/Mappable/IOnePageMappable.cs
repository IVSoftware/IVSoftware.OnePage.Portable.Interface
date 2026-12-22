using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using IVSoftware.OnePage.Portable.Mappable.Agent;
using IVSoftware.Portable.Xml.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Interface.Mappable
{
    /// <summary>
    /// Declares a OnePage Framework object that participates in the global XElement model,
    /// gaining direct access to hierarchical context, identity, visibility, and cross-object interaction.
    /// Once within the framework root, all objects become mutually addressable.
    /// </summary>
    public interface IOnePageMappable
        : INotifyPropertyChanged
    {
        /// <summary>
        /// Identity of a mappable object — treated as immutable once validation conditions are met.
        /// </summary>
        /// <remarks>
        /// Auto-generated IDs remain mutable until replaced.  
        /// An ID is considered immutable when: XOP.Parent is not null && !OnePageId.IsAuto().
        /// </remarks>
        [OnePageImmutable]
        Enum OnePageId { get; set; }

        /// <summary>
        /// The XElement that contains OnePage identity information
        /// and often features multiple XBoundAttributes that expose
        /// related interfaces for the common OnePageID.
        /// </summary>
        XElement XOP { get; }

        /// <summary>
        /// - get: Returns XOP.Parent ?? XOP 
        /// - set: Adds unique OnePageId to parent or merges with existing.
        /// </summary>
        XElement PXOP { get; set; }

        /// <summary>
        /// O(1) Navigation with cached access to the XBound opid attribute.
        /// </summary>
        IOnePageDualKeyLookup? DKL { get; }

        Type? DerivedOnePageInterface { get; }

        IOnePagePortableContext PortableContext { get; }

        /// <summary>
        /// Returns the attached platform peer, which can be absent during headless use.
        /// </summary>
        [OnePageGuidance("Load the platform assemblies for nested controls before creating the page.",
            "A portable child can be constructed before its native type is available for discovery.")]
        [AgentSkill<OnePageAgentSkill>(
            OnePageAgentSkill.Subcomponents,
            "For a missing native child, inspect PreviewType candidates at portable construction.",
            "If none are found, preload the assembly of the concrete platform type in UseOnePage before creating the page.",
            "For example, MAUI can call RuntimeHelpers.RunClassConstructor(typeof(OPLabel).TypeHandle).",
            "For multiple candidates, inspect the owning control's PreviewType selection.",
            "If a peer exists but a stack is empty, compare XML child count with projected button count.",
            "Follow a platform-bound child's PortableContext to the retained portable object. Preserve its identity.")]
        IOnePagePlatformContext? PlatformContext { get; }

        /// <summary>
        /// Provides an awaitable readiness signal defined by the implementation.
        /// </summary>
        [AgentSkill<OnePageAgentSkill>(
            OnePageAgentSkill.AwaitableReadiness,
            "Represents a one-time readiness signal for this instance.",
            "Often, but not always, a OnePage CTor will call _ = InitializeAsync(), a method that returns Task",
            "In this case, dev can assign its return value to Ready",
            "Use Task.CompletedTask when there is no readiness work to await.")]
        Task Ready { get; }
    }
}

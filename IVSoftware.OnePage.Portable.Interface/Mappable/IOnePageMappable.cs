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
    /// Connects a OnePage identity and its XML node to the portable owner and optional platform peer.
    /// </summary>
    /// <remarks>
    /// Start with OnePageArchitecture here. Follow the skills on Ready and PlatformContext
    /// for initialization and child discovery. The package includes AGENT.README.md.
    /// </remarks>
    [AgentSkill<OnePageAgentSkill>(
        OnePageAgentSkill.OnePageArchitecture,
        "Think in OnePage. Portable first, platforms a distant second.",
        "Start with the intended behavior. Trace the enum declaration, OnePageId and XOP to the responsible PortableContext.",
        "Identify what should happen without a native view. Keep command and navigation decisions with their portable owners.",
        "Follow the same object into PlatformContext for native input and presentation. Preserve the application's BindingContext.",
        "For initialization inspect Ready (AwaitableReadiness). For missing children inspect PlatformContext (Subcomponents).",
        "For command routing see IOnePageClickableStack.ItemClickedCommand. For test limits see OnePageAgentSkill.ClipboardTestLimitAuthoring.",
        "Read AGENT.README.md in the Interface package. Follow AgentSkill annotations on the relevant interfaces, members and enum fields in declaration order.")]
    [OnePageSkill("ThrowHard: remediate and handle",
        "For a contract violation, call ThrowHard<TException> on the offending instance (for example, cell.ThrowHard<InvalidOperationException>(message)). The sender gives the subscriber the object to remediate.",
        "Raise the advisory before applying the invalid change. A subscriber can remediate the sender and set Handled = true. By default an unhandled advisory throws.",
        "Plan for execution to continue after ThrowHard. Return from the rejected operation without applying the invalid input or undoing the subscriber's repair.",
        "A competing write during an edit authority epoch violates the contract. A Commit veto is an ordinary business outcome and uses cancellation.")]
    [OnePageSkill("Contracts and impedance",
        "OnePage is an abstract — a set of battle-tested patterns-as-interfaces, offering concretes that are low-impedance paths to fulfill contracts.",
        "The lower the impedance, the narrower the moat. Measure impedance by the work an EUD must do to put a pattern to use.",
        "Require the interface contract. Give every implementation that fulfills it equal standing, including one the EUD writes independently.")]
    [OnePageSkill("Provisioning a OnePage component",
        "When considering implementation of IOnePageMappable or any derived contract, first discover the available OnePage snippets.",
        "The canonical opportable snippet is supplied by IVSoftware.OnePage.Portable.Mappable.",
        "Its MAUI companion, opmaui, is supplied by IVSoftware.OnePage.Maui.Mappable.",
        "Read the snippets themselves, including their substitution parameters and embedded OnePageSnippetGuidance.",
        "Use the same bare component name for both expansions.",
        "The opportable contract parameter accommodates specialization of existing OnePage interfaces.",
        "This mechanism applies equally to new components and retrofitting existing native views.")]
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

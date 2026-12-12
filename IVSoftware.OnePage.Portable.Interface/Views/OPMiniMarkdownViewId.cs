using IVSoftware.OnePage.Portable.Interface.Mappable;
using System.Collections.Generic;

namespace IVSoftware.OnePage.Portable.Interface.Views
{
    public enum OPMiniMarkdownViewId { Create, }

    /// <summary>
    /// Supplies passive mini Markdown text and its portable line interpretation.
    /// </summary>
    public interface IOnePageMiniMarkdownView : IOnePageMappable
    {
        string Message { get; set; }

        IReadOnlyList<MiniMarkdownLine> Lines { get; }
    }

    public enum MiniMarkdownKind { Text, Heading, Bullet, Spacer }

    /// <summary>
    /// Retains one immutable line without executable links, HTML or commands.
    /// </summary>
    public sealed class MiniMarkdownLine
    {
        public MiniMarkdownLine(MiniMarkdownKind kind, string text)
            => (Kind, Text) = (kind, text);

        public MiniMarkdownKind Kind { get; }

        public string Text { get; }
    }
}

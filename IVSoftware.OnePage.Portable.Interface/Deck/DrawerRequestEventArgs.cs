using System;
using IVSoftware.OnePage.Portable.Interface.Views;

namespace IVSoftware.OnePage.Portable.Interface.Deck
{
    /// <summary>
    /// Requests drawer content as soon as a native horizontal edge drag is recognized.
    /// </summary>
    public sealed class DrawerRequestEventArgs : EventArgs
    {
        public DrawerRequestEventArgs(MenuDrawerEdge edge = MenuDrawerEdge.Left)
        {
            if (edge is not (MenuDrawerEdge.Left or MenuDrawerEdge.Right))
                throw new ArgumentOutOfRangeException(nameof(edge));
            Edge = edge;
        }

        /// <summary>
        /// Identifies the native edge requesting the application's declarative menu configuration.
        /// </summary>
        public MenuDrawerEdge Edge { get; }

        /// <summary>
        /// Claims this request when the application starts its menu interaction.
        /// </summary>
        public bool Handled { get; set; }
    }
}

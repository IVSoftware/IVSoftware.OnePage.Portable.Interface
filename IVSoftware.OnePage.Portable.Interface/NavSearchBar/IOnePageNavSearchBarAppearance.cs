using IVSoftware.OnePage.Portable.Interface.Views;

namespace IVSoftware.OnePage.Portable.Interface.NavSearchBar;

/// <summary>
/// Provides optional search bar sizing and icon colors.
/// </summary>
public interface IOnePageNavSearchBarAppearance : IOnePageViewAppearance
{
    double? AutoRowHeight { get; set; }
    NavSearchBarIconColors? IconColors { get; set; }
    uint? CurrentIconColorArgb { get; }
}

/// <summary>
/// Holds immutable 0xAARRGGBB colors for the magnifier and funnel.
/// </summary>
public sealed class NavSearchBarIconColors(
    uint idle, uint ineligible, uint eligible, uint noResults, uint filterArmed, uint filterActive)
{
    public uint Idle { get; } = idle;
    public uint Ineligible { get; } = ineligible;
    public uint Eligible { get; } = eligible;
    public uint NoResults { get; } = noResults;
    public uint FilterArmed { get; } = filterArmed;
    public uint FilterActive { get; } = filterActive;
}

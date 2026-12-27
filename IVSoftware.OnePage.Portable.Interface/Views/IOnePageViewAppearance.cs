namespace IVSoftware.OnePage.Portable.Interface.Views;

/// <summary>
/// Provides optional portable styling for a OnePage view.
/// </summary>
public interface IOnePageViewAppearance
{
    /// <summary>
    /// Supplies 0xAARRGGBB, including transparent black. Null restores the platform style.
    /// </summary>
    uint? BackgroundColorArgb { get; set; }
}

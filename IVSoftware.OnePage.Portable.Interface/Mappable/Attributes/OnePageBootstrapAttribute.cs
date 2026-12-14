namespace IVSoftware.OnePage.Portable.Interface.Mappable.Attributes
{
    /// <summary>
    /// Requires the marked view to have its platform handler before leaving the splash screen.
    /// </summary>
    /// <remarks>
    /// Declares startup readiness independently of the OnePage default selection.
    /// The platform host is responsible for acquiring the handler and gating splash release.
    /// </remarks>
    public class OnePageBootstrapAttribute : OnePageAttribute
    {
    }
}

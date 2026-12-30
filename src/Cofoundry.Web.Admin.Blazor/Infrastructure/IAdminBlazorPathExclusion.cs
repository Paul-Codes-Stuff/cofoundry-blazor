namespace Cofoundry.Web.Admin.Blazor;

/// <summary>
/// Paths under the Blazor admin's directory that something else on the site answers, such as a plugin's own
/// middleware. The admin leaves requests for them to the rest of the pipeline. Implement it in any assembly Cofoundry
/// scans and it is picked up automatically. Read once, at startup.
/// </summary>
/// <remarks>
/// The admin doesn't authorize these requests: whatever answers them must check the user itself.
/// </remarks>
public interface IAdminBlazorPathExclusion
{
    /// <summary>
    /// The paths relative to the admin's directory, e.g. "/hangfire" for "/admin-next/hangfire" and everything under it.
    /// </summary>
    IEnumerable<string> GetPaths();
}

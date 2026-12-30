namespace Cofoundry.Plugins.BackgroundTasks.Hangfire.Admin.Blazor;

/// <summary>
/// Whether the site has the dashboard, and where. It's off unless
/// <c>Cofoundry:Plugins:Hangfire:EnableHangfireDashboard</c> is set, as without this package.
/// </summary>
public class HangfireDashboardAvailability
{
    /// <summary>
    /// The dashboard's path within the Blazor admin.
    /// </summary>
    public const string Path = "/hangfire";

    private readonly HangfireSettings _hangfireSettings;
    private readonly AdminSettings _adminSettings;

    public HangfireDashboardAvailability(HangfireSettings hangfireSettings, AdminSettings adminSettings)
    {
        _hangfireSettings = hangfireSettings;
        _adminSettings = adminSettings;
    }

    public static string Url => AdminBlazorRoutes.Root + Path;

    public bool IsEnabled => _hangfireSettings.EnableHangfireDashboard && !_hangfireSettings.Disabled && !_adminSettings.Disabled;
}

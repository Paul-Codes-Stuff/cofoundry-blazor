using Hangfire.Dashboard;

namespace Cofoundry.Plugins.BackgroundTasks.Hangfire.Admin.Blazor;

/// <summary>
/// Hangfire's own check on every dashboard request. Replaces the plugin's
/// <see cref="HangfireDashboardAuthorizationFilter"/>, which lets in any admin user whatever their role.
/// </summary>
internal sealed class HangfireDashboardPermissionFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        return context.GetHttpContext().GetHangfireDashboardAccess() != HangfireDashboardAccess.None;
    }
}

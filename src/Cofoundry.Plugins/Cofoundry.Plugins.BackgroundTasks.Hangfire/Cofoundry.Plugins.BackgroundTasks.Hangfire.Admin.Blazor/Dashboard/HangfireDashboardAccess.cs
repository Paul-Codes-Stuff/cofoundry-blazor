using Microsoft.AspNetCore.Http;

namespace Cofoundry.Plugins.BackgroundTasks.Hangfire.Admin.Blazor;

/// <summary>
/// What the signed-in user can do in the dashboard.
/// </summary>
internal enum HangfireDashboardAccess
{
    None = 0,
    View,
    Manage
}

/// <summary>
/// Works the access out once per request and keeps it with the request, because Hangfire asks many times while
/// rendering a page. A request it wasn't set on has none.
/// </summary>
internal static class HangfireDashboardAccessExtensions
{
    private static readonly object ItemKey = new();

    public static HangfireDashboardAccess FromPermissions(bool canRead, bool canManage)
    {
        return (canRead, canManage) switch
        {
            (true, true) => HangfireDashboardAccess.Manage,
            (true, false) => HangfireDashboardAccess.View,
            _ => HangfireDashboardAccess.None
        };
    }

    public static void SetHangfireDashboardAccess(this HttpContext context, HangfireDashboardAccess access)
    {
        context.Items[ItemKey] = access;
    }

    public static HangfireDashboardAccess GetHangfireDashboardAccess(this HttpContext context)
    {
        return context.Items.TryGetValue(ItemKey, out var value) && value is HangfireDashboardAccess access
            ? access
            : HangfireDashboardAccess.None;
    }
}

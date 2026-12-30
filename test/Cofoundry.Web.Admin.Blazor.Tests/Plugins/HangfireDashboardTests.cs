using Cofoundry.Domain;
using Cofoundry.Plugins.BackgroundTasks.Hangfire;
using Cofoundry.Plugins.BackgroundTasks.Hangfire.Admin.Blazor;
using Microsoft.AspNetCore.Http;

namespace Cofoundry.Web.Admin.Blazor.Tests.Plugins;

public class HangfireDashboardTests
{
    [Theory]
    [InlineData(false, false, "None")]
    [InlineData(false, true, "None")]
    [InlineData(true, false, "View")]
    [InlineData(true, true, "Manage")]
    public void Access_ManagingAlsoNeedsRead(bool canRead, bool canManage, string expected)
    {
        Assert.Equal(expected, HangfireDashboardAccessExtensions.FromPermissions(canRead, canManage).ToString());
    }

    [Fact]
    public void Access_WhenNotChecked_IsNone()
    {
        var context = new DefaultHttpContext();
        Assert.Equal(HangfireDashboardAccess.None, context.GetHangfireDashboardAccess());

        context.SetHangfireDashboardAccess(HangfireDashboardAccess.View);
        Assert.Equal(HangfireDashboardAccess.View, context.GetHangfireDashboardAccess());
    }

    [Theory]
    [InlineData(true, false, false, true)]
    [InlineData(false, false, false, false)]
    [InlineData(true, true, false, false)]
    [InlineData(true, false, true, false)]
    public void LinkAndPath_OnlyWhenTheDashboardIsOn(bool enabled, bool hangfireDisabled, bool adminDisabled, bool expected)
    {
        var availability = new HangfireDashboardAvailability(
            new HangfireSettings { EnableHangfireDashboard = enabled, Disabled = hangfireDisabled },
            new AdminSettings { Disabled = adminDisabled });

        var modules = new HangfireAdminModuleRegistration(availability).GetModules().ToList();
        var paths = new HangfireAdminBlazorPathExclusion(availability).GetPaths().ToList();

        Assert.Equal(expected, modules.Count == 1);
        Assert.Equal(expected, paths.Count == 1);
        Assert.All(modules, m => Assert.Equal("/admin-next/hangfire", m.Url));
        Assert.All(modules, m => Assert.IsType<HangfireDashboardReadPermission>(m.RestrictedToPermission));
        // It leaves the admin, so it's never what the Settings heading opens if there's anything else.
        Assert.All(modules, m => Assert.Equal(AdminModuleMenuPrimaryOrdering.Last, m.PrimaryOrdering));
    }
}

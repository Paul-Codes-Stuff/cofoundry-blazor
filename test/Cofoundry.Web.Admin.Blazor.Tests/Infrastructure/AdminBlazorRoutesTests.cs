namespace Cofoundry.Web.Admin.Blazor.Tests.Infrastructure;

public class AdminBlazorRoutesTests
{
    [Theory]
    [InlineData("/")]
    [InlineData("/admin-next/pages")]
    [InlineData("/admin-next/pages?pageDirectoryId=1")]
    public void IsLocalUrl_WhenSitePath_ReturnsTrue(string url)
    {
        Assert.True(AdminBlazorRoutes.IsLocalUrl(url));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("admin-next/pages")]
    [InlineData("https://example.com/")]
    [InlineData("//example.com/")]
    [InlineData("/\\example.com/")]
    public void IsLocalUrl_WhenNotSitePath_ReturnsFalse(string? url)
    {
        Assert.False(AdminBlazorRoutes.IsLocalUrl(url));
    }

    [Fact]
    public void LoginWithReturnUrl_EscapesReturnUrl()
    {
        var result = AdminBlazorRoutes.LoginWithReturnUrl("/admin-next/pages?a=1&b=2");

        Assert.Equal("/admin-next/auth/login?ReturnUrl=%2Fadmin-next%2Fpages%3Fa%3D1%26b%3D2", result);
    }

    [Theory]
    [InlineData(null, "/admin-next/auth/change-password")]
    [InlineData("", "/admin-next/auth/change-password")]
    [InlineData("/admin-next/users", "/admin-next/auth/change-password?ReturnUrl=%2Fadmin-next%2Fusers")]
    public void ChangePassword_AddsReturnUrlWhenSet(string? returnUrl, string expected)
    {
        Assert.Equal(expected, AdminBlazorRoutes.ChangePassword(returnUrl));
    }

    [Theory]
    [InlineData("/admin-next/_framework/Microsoft.NET.Sdk.BlazorWeb.HotReload.v1vy2to33n.lib.module.js", "/_framework/Microsoft.NET.Sdk.BlazorWeb.HotReload.v1vy2to33n.lib.module.js")]
    [InlineData("/Admin-Next/_framework/blazor.web.js", "/_framework/blazor.web.js")]
    [InlineData("/admin-next/_content/Example/Example.lib.module.js", "/_content/Example/Example.lib.module.js")]
    public void TryGetSiteAssetPath_WhenAssetUnderAdmin_ReturnsPathOnSite(string path, string expected)
    {
        Assert.True(AdminBlazorRoutes.TryGetSiteAssetPath(path, out var assetPath));
        Assert.Equal(expected, assetPath.Value);
    }

    [Theory]
    [InlineData("/admin-next")]
    [InlineData("/admin-next/pages")]
    [InlineData("/admin-next/_blazor/negotiate")]
    [InlineData("/admin-next/_framework/opaque-redirect")]
    [InlineData("/admin-next/_contents/a.js")]
    [InlineData("/_framework/blazor.web.js")]
    public void TryGetSiteAssetPath_WhenNotAssetUnderAdmin_ReturnsFalse(string path)
    {
        Assert.False(AdminBlazorRoutes.TryGetSiteAssetPath(path, out _));
    }

    [Theory]
    [InlineData("/admin-next", true)]
    [InlineData("/Admin-Next/pages", true)]
    [InlineData("/admin-next/hangfires", true)]
    [InlineData("/admin-next/pages/hangfire", true)]
    [InlineData("/admin-next/api/pages", false)]
    [InlineData("/admin-next/hangfire", false)]
    [InlineData("/admin-next/Hangfire/jobs/enqueued", false)]
    [InlineData("/admin/pages", false)]
    [InlineData("/", false)]
    public void IsAdminPath_LeavesOutExcludedPaths(string path, bool expected)
    {
        Assert.Equal(expected, AdminBlazorRoutes.IsAdminPath(path, ["/api", "/hangfire"]));
    }
}

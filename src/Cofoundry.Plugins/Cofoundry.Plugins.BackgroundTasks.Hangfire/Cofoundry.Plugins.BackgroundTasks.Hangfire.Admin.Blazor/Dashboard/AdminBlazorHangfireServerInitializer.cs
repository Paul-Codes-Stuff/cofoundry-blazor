using Hangfire;
using Hangfire.Dashboard;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Cofoundry.Plugins.BackgroundTasks.Hangfire.Admin.Blazor;

/// <summary>
/// Replaces the plugin's <see cref="HangfireServerInitializer"/>, which puts the dashboard under the AngularJS admin's
/// directory and opens it to every admin user. This puts it under the Blazor admin's, and needs
/// <see cref="HangfireDashboardReadPermission"/> to view it and <see cref="HangfireJobManagePermission"/> to change anything.
/// </summary>
public class AdminBlazorHangfireServerInitializer : IHangfireServerInitializer
{
    private readonly HangfireDashboardAvailability _availability;

    public AdminBlazorHangfireServerInitializer(HangfireDashboardAvailability availability)
    {
        _availability = availability;
    }

    public void Initialize(IApplicationBuilder app)
    {
        if (!_availability.IsEnabled)
        {
            return;
        }

        var dashboardPath = HangfireDashboardAvailability.Url;

        app.Use((context, next) => context.Request.Path.StartsWithSegments(dashboardPath, StringComparison.OrdinalIgnoreCase)
            ? CheckAccessAsync(context, next)
            : next(context));

        app.UseHangfireDashboard(dashboardPath, new DashboardOptions
        {
            Authorization = [new HangfireDashboardPermissionFilter()],
            // Hangfire refuses the actions on the server as well as hiding their buttons.
            IsReadOnlyFunc = context => context.GetHttpContext().GetHangfireDashboardAccess() != HangfireDashboardAccess.Manage,
            AppPath = AdminBlazorRoutes.Root
        });
    }

    private static async Task CheckAccessAsync(HttpContext context, RequestDelegate next)
    {
        var user = await context.RequestServices
            .GetRequiredService<IUserContextService>()
            .GetCurrentContextByUserAreaAsync(CofoundryAdminUserArea.Code);

        if (!user.IsCofoundryUser())
        {
            if (HttpMethods.IsGet(context.Request.Method))
            {
                var request = context.Request;
                context.Response.Redirect(AdminBlazorRoutes.LoginWithReturnUrl(request.PathBase + request.Path + request.QueryString));
            }
            else
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            }

            return;
        }

        var permissions = context.RequestServices.GetRequiredService<IPermissionValidationService>();
        var access = HangfireDashboardAccessExtensions.FromPermissions(
            permissions.HasPermission<HangfireDashboardReadPermission>(user),
            permissions.HasPermission<HangfireJobManagePermission>(user));

        if (access == HangfireDashboardAccess.None)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        context.SetHangfireDashboardAccess(access);
        await next(context);
    }
}

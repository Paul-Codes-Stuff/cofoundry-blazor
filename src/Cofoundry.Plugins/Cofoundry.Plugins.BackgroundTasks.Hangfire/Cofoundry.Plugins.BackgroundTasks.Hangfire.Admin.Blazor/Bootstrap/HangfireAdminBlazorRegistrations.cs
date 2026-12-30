namespace Cofoundry.Plugins.BackgroundTasks.Hangfire.Admin.Blazor;

public class HangfireAdminBlazorDependencyRegistration : IDependencyRegistration
{
    public void Register(IContainerRegister container)
    {
        container
            .Register<HangfireDashboardAvailability>()
            .Register<IHangfireServerInitializer, AdminBlazorHangfireServerInitializer>(RegistrationOptions.Override());
    }
}

/// <summary>
/// The nav link, shown to users who can view the dashboard.
/// </summary>
public class HangfireAdminModuleRegistration : IAdminModuleRegistration
{
    public const string AdminModuleCode = "HNGDSH";

    private readonly HangfireDashboardAvailability _availability;

    public HangfireAdminModuleRegistration(HangfireDashboardAvailability availability)
    {
        _availability = availability;
    }

    public IEnumerable<AdminModule> GetModules()
    {
        if (!_availability.IsEnabled)
        {
            yield break;
        }

        yield return new AdminModule()
        {
            AdminModuleCode = AdminModuleCode,
            Title = "Hangfire",
            Description = "View and manage background jobs.",
            MenuCategory = AdminModuleMenuCategory.Settings,
            // After everything else, My Account included, as it leaves the admin. The AngularJS admin's Settings heading
            // opens its first module whatever it is.
            PrimaryOrdering = AdminModuleMenuPrimaryOrdering.Last,
            SecondaryOrdering = -1,
            Url = HangfireDashboardAvailability.Url,
            RestrictedToPermission = new HangfireDashboardReadPermission()
        };
    }
}

/// <summary>
/// Keeps the Blazor admin from answering the dashboard's urls.
/// </summary>
public class HangfireAdminBlazorPathExclusion : IAdminBlazorPathExclusion
{
    private readonly HangfireDashboardAvailability _availability;

    public HangfireAdminBlazorPathExclusion(HangfireDashboardAvailability availability)
    {
        _availability = availability;
    }

    public IEnumerable<string> GetPaths()
    {
        return _availability.IsEnabled ? [HangfireDashboardAvailability.Path] : [];
    }
}

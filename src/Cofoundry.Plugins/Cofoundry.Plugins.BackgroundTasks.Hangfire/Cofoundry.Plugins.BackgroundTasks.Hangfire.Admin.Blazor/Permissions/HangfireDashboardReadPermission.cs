namespace Cofoundry.Plugins.BackgroundTasks.Hangfire.Admin.Blazor;

/// <summary>
/// View the dashboard, without being able to change anything. Uses the common "Read" type, so the role editor only
/// allows <see cref="HangfireJobManagePermission"/> to be ticked with it.
/// </summary>
public sealed class HangfireDashboardReadPermission : IEntityPermission
{
    public IEntityDefinition EntityDefinition { get; } = new HangfireDashboardEntityDefinition();

    public PermissionType PermissionType { get; } = new(CommonPermissionTypes.ReadPermissionCode, "Read", "View the Hangfire dashboard in the admin panel");
}

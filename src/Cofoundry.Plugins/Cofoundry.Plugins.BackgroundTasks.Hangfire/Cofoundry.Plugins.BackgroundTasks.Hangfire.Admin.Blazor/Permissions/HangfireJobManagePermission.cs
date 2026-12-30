namespace Cofoundry.Plugins.BackgroundTasks.Hangfire.Admin.Blazor;

/// <summary>
/// Use the dashboard's actions: run, requeue and delete jobs. Also needs <see cref="HangfireDashboardReadPermission"/>.
/// </summary>
public sealed class HangfireJobManagePermission : IEntityPermission
{
    public IEntityDefinition EntityDefinition { get; } = new HangfireDashboardEntityDefinition();

    public PermissionType PermissionType { get; } = new("HNGJOB", "Manage Jobs", "Run, requeue and delete jobs in the Hangfire dashboard");
}

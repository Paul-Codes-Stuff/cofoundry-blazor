namespace Cofoundry.Plugins.BackgroundTasks.Hangfire.Admin.Blazor;

/// <summary>
/// Groups the dashboard's permissions in the role editor.
/// </summary>
public sealed class HangfireDashboardEntityDefinition : IEntityDefinition
{
    public const string DefinitionCode = "HNGDSH";

    public string EntityDefinitionCode => DefinitionCode;

    public string Name => "Hangfire Dashboard";
}

# Cofoundry.Plugins.BackgroundTasks.Hangfire.Admin.Blazor

Puts the [Hangfire](https://www.hangfire.io/) dashboard in the Cofoundry Blazor admin, for sites that use the
`Cofoundry.Plugins.BackgroundTasks.Hangfire` plugin.

Install it next to `Cofoundry.Web.Admin.Blazor` and turn the dashboard on, which is off by default:

```json
{
  "Cofoundry": {
    "Plugins": {
      "Hangfire": { "EnableHangfireDashboard": true }
    }
  }
}
```

The dashboard is then at `/hangfire` under the Blazor admin's directory (`/admin-next/hangfire` by default, or
`/admin/hangfire` if `Cofoundry:AdminBlazor:DirectoryName` is `admin`), with a link in the Settings menu. Its "Back to
site" link returns to the Blazor admin.

## Who can use it

There are two permissions, under "Hangfire Dashboard" in the role editor:

| Permission | |
| --- | --- |
| Read | View the dashboard. Nothing can be changed: Hangfire hides the buttons and refuses the requests. |
| Manage Jobs | Run, requeue and delete jobs as well. |

Super Administrators have both. Other roles have neither until you tick them, **including roles whose users could open the
dashboard before**: without this package the plugin lets in every admin user.

## Without this package

The plugin puts its dashboard at `/{Cofoundry:Admin:DirectoryName}/hangfire` (`/admin/hangfire` by default) and lets in every
admin user, whatever their role. If the Blazor admin is in that directory it answers the address first, so the dashboard
can't be opened. With this package the dashboard is only at the Blazor admin's address.

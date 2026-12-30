# Cofoundry Blazor admin

A Blazor version of the [Cofoundry](https://github.com/cofoundry-cms/cofoundry) CMS admin panel, to replace the
AngularJS one. It installs on a site running a released version of Cofoundry, either beside the AngularJS admin or
instead of it.

This is an unofficial fork, not made or supported by the Cofoundry team. Cofoundry itself is unchanged here: this
repository only adds projects to it. For Cofoundry, see [its readme](../README.md) and
[its documentation](https://www.cofoundry.org/docs).

## Status

Every built-in module of the AngularJS admin has been ported: pages, directories, page templates, images, documents,
custom entities, users, roles, settings and the visual editor. So have the admin parts of the Error Logging, YouTube
and Vimeo plugins, and the Hangfire plugin's dashboard has a place in it. Custom admin modules and other plugins written for the AngularJS admin need their own Blazor
versions. The [known gaps](../src/Cofoundry.Web.Admin.Blazor/README.md#known-gaps) are listed in the admin's readme.

It needs .NET 10 and Cofoundry 0.13.3 or later.

## Installing

The packages are on this repository's GitHub Packages feed, not on nuget.org. GitHub asks for a sign-in even for
public packages, so you need a [personal access token (classic)](https://github.com/settings/tokens) with the
`read:packages` scope:

```
dotnet nuget add source https://nuget.pkg.github.com/Paul-Codes-Stuff/index.json --name cofoundry-blazor --username <your GitHub user name> --password <token>
```

On Linux and macOS add `--store-password-in-clear-text`, as .NET can't encrypt it there. Then follow the guide for your site:

- [beside the AngularJS admin](../src/Cofoundry.Web.Admin.Blazor/README.md#installing-side-by-side)
- [without the AngularJS admin](../src/Cofoundry.Web.Admin.Blazor/README.md#installing-without-the-angularjs-admin)
- [in a new project](../src/Cofoundry.Web.Admin.Blazor/README.md#using-the-blazor-admin-in-a-new-project)

| Package | |
| --- | --- |
| `Cofoundry.Web.Admin.Blazor` | The admin panel |
| `Cofoundry.Web.Admin.Api` | The admin's JSON API without the AngularJS admin, for code that calls it ([readme](../src/Cofoundry.Web.Admin.Api/README.md)) |
| `Cofoundry.Plugins.ErrorLogging.Admin.Blazor`, `Cofoundry.Plugins.YouTube.Admin.Blazor`, `Cofoundry.Plugins.Vimeo.Admin.Blazor` | The plugins' admin parts |
| `Cofoundry.Plugins.BackgroundTasks.Hangfire.Admin.Blazor` | The Hangfire dashboard in the admin, with permissions to view it and to manage jobs ([readme](../src/Cofoundry.Plugins/Cofoundry.Plugins.BackgroundTasks.Hangfire/Cofoundry.Plugins.BackgroundTasks.Hangfire.Admin.Blazor/README.md)) |
| `Cofoundry.Plugins.ErrorLogging.Admin.Api`, `Cofoundry.Plugins.YouTube.Admin.Api` | The plugins' API controllers, for use with `Cofoundry.Web.Admin.Api` |

Package versions start with the Cofoundry version they were built for: 0.13.3.11 is for Cofoundry 0.13.3.

## Problems and contributions

Report problems with the Blazor admin in [this repository's issues](https://github.com/Paul-Codes-Stuff/cofoundry-blazor/issues),
where those labelled [`roadmap`](https://github.com/Paul-Codes-Stuff/cofoundry-blazor/issues?q=is%3Aissue+is%3Aopen+label%3Aroadmap)
are what's planned.

**We currently only accept contributions to the Blazor admin code**, not changes to Cofoundry itself. Please read
[CONTRIBUTING](CONTRIBUTING.md) first.

## Branches

| Branch | |
| --- | --- |
| `main` | The Blazor admin, always releasable. Releases are tagged `blazor-v<version>`. |
| `feature/...`, `fix/...` | Work in progress |
| `upstream-main` | An exact copy of Cofoundry's own `main`, which new Cofoundry releases are merged from |

## Licence

[MIT](../LICENSE), like Cofoundry.

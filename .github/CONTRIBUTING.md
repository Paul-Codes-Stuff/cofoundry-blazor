# Contributing to the Cofoundry Blazor admin

**We currently only accept contributions to the Blazor admin code.** This is a fork of
[Cofoundry](https://github.com/cofoundry-cms/cofoundry), and everything that came from Cofoundry stays exactly as it
was released, so that the Blazor admin keeps working with the official packages.

## What we accept changes to

- `src/Cofoundry.Web.Admin.Blazor`: the admin panel
- `src/Cofoundry.Web.Admin.Api`: the admin's API without the AngularJS admin
- the plugins' `*.Admin.Blazor` and `*.Admin.Api` projects in `src/Cofoundry.Plugins`
- `test/Cofoundry.Web.Admin.Blazor.Tests` and the `samples/src/Dev/Dev.Sandbox.Blazor` test site
- the documentation for any of these

We can't accept changes to anything else, including Cofoundry's core, domain and web projects, the AngularJS admin, the
plugins' other projects, and Cofoundry's own documentation, templates and samples. If the Blazor admin needs something from
Cofoundry, open an issue here and we'll look for a way to do it within the admin.

## Reporting problems

- **The Blazor admin:** [open an issue here](https://github.com/Paul-Codes-Stuff/cofoundry-blazor/issues/new/choose).
- **Cofoundry itself, or the AngularJS admin:** use [Cofoundry's issues](https://github.com/cofoundry-cms/cofoundry/issues). If you
  aren't sure which it is, open it here.

## Sending code

Please open an issue, or comment on one, before you start, so we can agree the approach before you put time into it.
Then send a pull request to `main`. It has to pass the automatic checks, which run the unit tests, confirm that
Cofoundry's core code is unchanged, and build the packages against the released version of Cofoundry.

Contributions are made under this repository's [MIT licence](../LICENSE).

A fuller guide, covering setup and testing, is on the roadmap.

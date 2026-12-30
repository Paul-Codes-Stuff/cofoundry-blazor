#!/usr/bin/env bash
# Fork only. Packs the Blazor admin packages into ./artifacts against a released Cofoundry version.
#   .github/scripts/fork-pack.sh <cofoundry version> <package version>
# Used by fork-pack.yml (releases) and fork-checks.yml (a trial pack). Run it on a clean clone: it restores the
# projects against the released packages (see "Packaging" in the admin's README).
set -euo pipefail
cofoundry_version="$1"
version="$2"
echo "Packing $version against Cofoundry $cofoundry_version"
for project in \
  src/Cofoundry.Web.Admin.Blazor \
  src/Cofoundry.Web.Admin.Api \
  src/Cofoundry.Plugins/Cofoundry.Plugins.ErrorLogging/Cofoundry.Plugins.ErrorLogging.Admin.Blazor \
  src/Cofoundry.Plugins/Cofoundry.Plugins.ErrorLogging/Cofoundry.Plugins.ErrorLogging.Admin.Api \
  src/Cofoundry.Plugins/Cofoundry.Plugins.YouTube/Cofoundry.Plugins.YouTube.Admin.Blazor \
  src/Cofoundry.Plugins/Cofoundry.Plugins.YouTube/Cofoundry.Plugins.YouTube.Admin.Api \
  src/Cofoundry.Plugins/Cofoundry.Plugins.Vimeo/Cofoundry.Plugins.Vimeo.Admin.Blazor \
  src/Cofoundry.Plugins/Cofoundry.Plugins.BackgroundTasks.Hangfire/Cofoundry.Plugins.BackgroundTasks.Hangfire.Admin.Blazor
do
  dotnet pack "$project" --configuration Release --output artifacts --nologo \
    -p:CofoundryPackageVersion="$cofoundry_version" -p:Version="$version"
done

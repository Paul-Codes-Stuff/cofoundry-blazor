using Cofoundry.Web;
using Cofoundry.Web.Admin.Api;
using Microsoft.AspNetCore.Routing;

namespace Cofoundry.Plugins.YouTube.Admin.Api;

public class YouTubeApiRouteRegistration : IRouteRegistration
{
    public void RegisterRoutes(IEndpointRouteBuilder routeBuilder)
    {
        routeBuilder
            .ForAdminApiController<YouTubeSettingsApiController>("plugins/youtube-settings")
            .MapGet();
    }
}

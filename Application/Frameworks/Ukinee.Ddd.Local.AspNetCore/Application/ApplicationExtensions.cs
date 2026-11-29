using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Ukinee.Ddd.Local.AspNetCore.Application;

public static class ApplicationExtensions
{
    public static WebApplication RegisterEndpoints(this WebApplication app)
    {
        var definitions = app.Services.GetServices<IApiServerDefinition>();
        var appLogger = app.Logger;

        foreach (var def in definitions)
        {
            def.RegisterAction(appLogger, app);
        }

        return app;
    }
}

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Ukinee.Ddd.Local.AspNetCore.Application;

public static class ApplicationExtensions
{
    public static WebApplication RegisterEndpoints(this WebApplication app)
    {
        var definitions = app.Services.GetServices<ApiServerDefinition>();

        foreach (var def in definitions)
        {
            def.RegisterAction(app);
        }

        return app;
    }
}

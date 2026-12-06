using MediatR;
using Scalar.AspNetCore;
using Serilog;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Extensions.Versioning.EfCore.Contracts;
using Ukinee.Ddd.Local.AspNetCore;
using Ukinee.Ddd.Local.AspNetCore.ExceptionHandlers;
using Ukinee.Ddd.Local.EfCore.Contracts;
using Ukinee.Ddd.Local.Extensions.Authorization.Tests.Extensions;
using Ukinee.Ddd.SignalR.Client.Contracts;
using Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Server.Services;
using ServerConfig = Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Server.Extensions.ServerConfig;

namespace AspExample;

public static class Program
{
    public static RegistrationPolicy Client => new RegistrationPolicy()
        .Ignore<IDisposable>()
        .AllowMultiple(typeof(IHubConnectionRegisterer<>));

    public static RegistrationPolicy Server => new RegistrationPolicy()
        .Ignore<IDisposable>()
        .AllowMultiple<IApiServerDefinition>()
        .AllowMultiple(typeof(IDatabaseFeature<>))
        .AllowMultiple(typeof(INotificationHandler<>))
        .AllowMultiple(typeof(IEntityVersionSaveChangesInterceptor<>))
    ;

    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Console() // Или .WriteTo.TextWriter(yourTextWriter)
            .CreateBootstrapLogger(); // Ключевой метод

        ConfigureAppBuilder(builder);
        ConfigureAppServices(builder);

        var app = builder.Build();

        ConfigureApp(app);

        app.Run($"https://localhost:{ServerConfig.Port}");
    }

    private static void ConfigureAppBuilder(WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, dServices, loggerConfiguration) =>
            {
                loggerConfiguration
                    .ReadFrom.Configuration(builder.Configuration)
                    .ReadFrom.Services(dServices)
                    .Enrich.FromLogContext();
            }
        );

        if (builder.Environment.IsDevelopment())
        {
            builder.Services.AddProblemDetails();
        }

        builder.Host.UseDefaultServiceProvider(options =>
            {
                options.ValidateOnBuild = true;
                options.ValidateScopes = true;
            }
        );
    }

    private static void ConfigureApp(WebApplication app)
    {
        var definitions = app.Services.GetServices<IApiServerDefinition>();
        var logger = app.Logger;

        foreach (var def in definitions)
        {
            def.RegisterAction(logger, app);
        }

        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.MapOpenApi();

            app.MapScalarApiReference(options =>
                {
                    options
                        .WithTitle("API v1")
                        .WithTheme(ScalarTheme.Saturn)
                        .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
                }
            );
        }

        app.UseExceptionHandler();

        app.UseHttpsRedirection();
        app.UseCors();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
    }

    private static void ConfigureAppServices(WebApplicationBuilder builder)
    {
        var serverOptions = new ServerConfig {
            DatabaseName = "Example.Database",
            ApiBaseRoute = "api/v1",
            ConnectionStringPath = "SecretOptions/supersecretoptions.json",
        };

        builder.Services.AddExceptionHandler<DddExceptionsHandler>();
        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        builder
            .Services
            // .SetupAuthTestingServer<ExampleServerHub>(builder.Configuration, serverOptions)
            .RegisterExampleServer<ExampleServerHub>(builder.Configuration, serverOptions)
            .RegisterExampleClient<ExampleServerHub>(builder.Configuration, serverOptions)
            ;
    }
}

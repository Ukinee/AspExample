using System.Text;
using AspExample.Examples;
using AspExample.Examples.Setups;
using Scalar.AspNetCore;
using Serilog;
using Ukinee.Ddd.Client.SignalR.Contracts;
using Ukinee.Ddd.Common.EventBus.Contracts;
using Ukinee.Ddd.Common.Storage.EfCore.Contracts;
using Ukinee.Ddd.Server.Storage.ApiServer;
using Ukinee.Ddd.Server.Storage.ApiServer.ExceptionHandlers;
using Ukinee.Ddd.Server.Synchronization.Storage.EfCore.Contracts;
using Ukinee.Dsl.Core;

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
        .AllowMultiple(typeof(IDomainEventHandler<>))
        .AllowMultiple(typeof(IEntityVersionSaveChangesInterceptor<>));

    public static void Main(string[] args)
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        var builder = WebApplication.CreateBuilder(args);

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Console()
            .CreateBootstrapLogger();

        ConfigureAppBuilder(builder);
        ConfigureAppServices(builder);

        var app = builder.Build();

        ConfigureApp(app);

        app.Run($"https://localhost:{ExampleConstants.Port}");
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
            DatabaseName = ExampleConstants.DatabaseName,
            ConnectionStringPath = ExampleConstants.ConnectionStringPath,
            ApiBaseRoute = ExampleConstants.ApiBaseRoute,
        };

        builder.Services.AddExceptionHandler<DddExceptionsHandler>();
        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        var registrationContext = new RegistrationContext();

        builder
            .Services
            // .SetupAuthTestingServer<ExampleServerHub>(builder.Configuration, serverOptions)
            .RegisterSynchronizationExampleServer<ExampleServerHub>(registrationContext, builder.Configuration, serverOptions)
            // .RegisterSynchronizationExampleLeaf<ExampleServerHub>(registrationContext, builder.Configuration, new ClientConfig())
            ;
    }
}

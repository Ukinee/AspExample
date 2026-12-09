using AspExample;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Client.SignalR.Contracts;
using Ukinee.Ddd.Common.Storage.Dsl;
using Ukinee.Ddd.Common.Transport.Contracts;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Core;
using Ukinee.Infrastructure.Ddd.Tests.Common.Extensions.ServiceCollectionExtensions;
using Ukinee.Infrastructure.Ddd.Tests.Common.Utils.TestBases;
using Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Client.Services;
using Ukinee.Users.Common.ValueObjects;
using Ukinee.Users.Domain.Models;
using Ukinee.Users.Domain.Models.Contracts;
using Ukinee.Users.Startup;
using User = Ukinee.Users.Domain.Models.User;
using UserIdentifier = Ukinee.Users.Domain.Models.UserIdentifier;

namespace Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Client.Extensions;

public abstract class ClientTestBase : TestBase
{
    protected readonly MediatRConfig MediatRConfig = new MediatRConfig {
        AssembliesToScanHandlers = [typeof(ClientTestBase).Assembly],
    };

    protected readonly ClientConfig Config = new ClientConfig();

    protected readonly UserOptionsConfig UserOptionsConfig = new UserOptionsConfig {
        TokenOptionsSectionName = nameof(TokenOptions),
        TokenOptionsFilePath = "F:\\Files\\Rider\\AspExample\\AspExample\\SecretOptions\\supersecretoptions.json",
    };

    protected readonly RegistrationPolicy RegistrationPolicy = new RegistrationPolicy()
        .AllowMultiple(typeof(IHubConnectionRegisterer<>));

    protected sealed override void ConfigureServices(IServiceCollection services)
    {
        services
            .AddLogging()
            .SetupCommonServices(MediatRConfig);

        services
            .SetupClientTestingServices(Configuration, UserOptionsConfig)
            .AddSingleton<TestingUserContextProvider>()
            .AddSingleton<IUserContextProvider>(sp => sp.GetRequiredService<TestingUserContextProvider>());

        Configure(services);
    }
    
    protected abstract void Configure(IServiceCollection services);


    protected async Task EnsureToken(UserContext userContext)
    {
        var tokenFactory = GetService<IUserTokenFactory>();
        var tokenStore = GetService<IBearerTokenStore>();

        var dummy = User.Dummy;

        var user = dummy with {
            Identifier = UserIdentifier.Create(userContext.Guid),
            Roles = userContext.Roles,
            Account = dummy.Account with {
                Username = userContext.VisibleName,
            },
        };

        var token = tokenFactory.Generate(user);

        tokenStore.SetToken(userContext, token);
    }
}

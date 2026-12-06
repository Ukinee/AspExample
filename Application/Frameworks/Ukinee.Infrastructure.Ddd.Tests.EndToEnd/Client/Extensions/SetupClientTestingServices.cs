using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Transport.Contracts;
using Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Client.Services;
using Ukinee.Infrastructure.Options.Extensions;
using Ukinee.Users.Domain.Models;
using Ukinee.Users.Domain.Models.Contracts;
using Ukinee.Users.Infrastructure.Services;
using Ukinee.Users.Startup;

namespace Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Client.Extensions;

public static class SetupClientTestingServicesExtension
{
    extension(IServiceCollection services)
    {
        public IServiceCollection SetupClientTestingServices(IConfigurationManager configuration, UserOptionsConfig config)
        {
            services.AddSingleton<IUserTokenFactory, TokenFactory>();
            services.AddSingleton<IBearerTokenStore, TestingUserTokenStore>();

            services.ConfigureJson<TokenOptions>(configuration, config.TokenOptionsSectionName, config.TokenOptionsFilePath);

            return services;
        }
    }
}

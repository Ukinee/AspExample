using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Common.Storage.EfCore.Context;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Utils;

namespace Ukinee.Ddd.Common.Storage.EfCore.Dsl;

public class DatabaseDatasourceDefinition<TTag, TContext>(DeclarationPlace declarationPlace) :
    FeatureAggregate<ServiceFeatureDefinition>,
    IExtensionNode, IRegistererNode
where TContext : TaggedDbContext<TTag, TContext>
{
    public DeclarationPlace DeclarationPlace { get; } = declarationPlace;
    
    public List<Action<IServiceProvider, DbContextOptionsBuilder>> Configurations { get; } = [];

    public void Register(IServiceCollection services, RegistrationPolicy registrationPolicy)
    {
        Debug.Assert(!typeof(TContext).IsAbstract, $"!typeof(TContext).IsAbstract TContext cannot be abstract. {DeclarationPlace}");
        Debug.Assert(Configurations.Count != 0, $"Configurations.Count != 0, you might want some configurations in {nameof(Configurations)}. {DeclarationPlace}");

        services.AddDbContextFactory<TContext>((sp, builder) =>
            {
                foreach (var featureConfiguration in Configurations)
                {
                    featureConfiguration.Invoke(sp, builder);
                }
            }
        );
        
        foreach (var feature in Features)
        {
            var declaredServices = feature.Compile();

            PayloadHelper.AddFiltered(services, registrationPolicy, declaredServices.Select(x => x.ServiceDescriptor));
        }
    }

    public DatabaseDatasourceDefinition<TTag, TContext> Configure(Action<IServiceProvider, DbContextOptionsBuilder> configuration)
    {
        Configurations.Add(configuration);

        return this;
    }
}

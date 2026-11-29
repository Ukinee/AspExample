using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.Local.EfCore.Context;

namespace Ukinee.Ddd.Local.EfCore.Dsl;

public class DatabaseDatasourceDefinition<TTag, TContext>(DeclarationPlace declarationPlace) : FeatureAggregate<ServiceFeatureDefinition>(declarationPlace)
where TContext : TaggedDbContext<TTag, TContext>
{
    public List<Action<IServiceProvider, DbContextOptionsBuilder>> Configurations { get; } = [];

    public void Register(IServiceCollection services)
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

        // services
        //     .AddScoped<TaggedDbContext<TTag>>(sp => sp.GetRequiredService<TContext>())
        //     .AddSingleton<IDbContextFactory<TaggedDbContext<TTag>>>(sp =>
        //         new TaggedDbContextFactoryWrapper<TContext>(sp.GetRequiredService<IDbContextFactory<TContext>>())
        //     );
    }

    public DatabaseDatasourceDefinition<TTag, TContext> Configure(Action<IServiceProvider, DbContextOptionsBuilder> configuration)
    {
        Configurations.Add(configuration);

        return this;
    }
}

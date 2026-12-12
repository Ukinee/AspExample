using System.Diagnostics;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.Common.Storage.EfCore.Context;
using Ukinee.Dsl.Core.Core;
using Ukinee.Dsl.Core.Utils;

namespace Ukinee.Ddd.Common.Storage.EfCore.Dsl;

public class DatabaseDatasourceDefinition<TTag, TContext>(DeclarationContext declarationContext) :
    ServiceFeatureAggregate,
    IExtensionNode,
    IRegistererNode
where TContext : TaggedDbContext<TTag, TContext>
{
    public DeclarationContext DeclarationContext { get; } = declarationContext;

    public List<Action<IServiceProvider, DbContextOptionsBuilder>> Configurations { get; } = [];

    public string ToStructuredString(TraversalContext context)
    {
        using (context.ContextScope(DeclarationContext))
        {
            var builder = new StringBuilder();
            context.AddHeader(this, builder);

            using (context.IndentationScope())
            {
                builder.Append(context.Indentation);
                builder.AppendLine($"Source for {nameof(IDbContextFactory<>)}<{typeof(TContext).Name}> and it's configurations");

                context.AddEnumeration(nameof(Features), Features, builder, true);
            }

            return builder.ToString();
        }
    }

    public void Register(IServiceCollection services, RegistrationPolicy registrationPolicy)
    {
        Debug.Assert(!typeof(TContext).IsAbstract, $"!typeof(TContext).IsAbstract TContext cannot be abstract. {DeclarationContext}");
        Debug.Assert(Configurations.Count != 0, $"Configurations.Count != 0, you might want some configurations in {nameof(Configurations)}. {DeclarationContext}");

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

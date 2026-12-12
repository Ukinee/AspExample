using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Common.Transport.HttpClient.Dsl;

public class RemoteDatasourceDefinition(Action<IServiceCollection> action, DeclarationContext declarationContext) : IExtensionNode, IRegistererNode
{
    public Action<IServiceCollection> Action { get; } = action;
    public DeclarationContext DeclarationContext { get; } = declarationContext;

    public void Register(IServiceCollection serviceCollection, RegistrationPolicy policy)
    {
        Action?.Invoke(serviceCollection);
    }

    public string ToStructuredString(TraversalContext context)
    {
        using (context.ContextScope(DeclarationContext))
        {
            var builder = new StringBuilder();

            context.AddHeader(this, builder);

            return builder.ToString();
        }
    }
}

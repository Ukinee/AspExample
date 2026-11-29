using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.SignalR.Server.Dsl;

public class SignalRServerDefinition<THub>(DeclarationPlace declarationPlace) : FeatureAggregate<ServiceFeatureDefinition>(declarationPlace)
{
}

using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.SignalR.Server.Dsl;

public class SignalRNotificationServerDefinition<THub>(DeclarationPlace declarationPlace) : FeatureAggregate<ServiceFeatureDefinition>(declarationPlace)
{
}

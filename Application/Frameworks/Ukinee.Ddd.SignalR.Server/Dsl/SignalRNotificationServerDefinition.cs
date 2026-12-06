using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.SignalR.Server.Dsl;

public class SignalRNotificationServerDefinition<THub>(
    DeclarationPlace declarationPlace,
    IEntityModuleNode entityModuleNode
) : ServiceFeatureAggregateNode(declarationPlace, entityModuleNode);

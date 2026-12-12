using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Core;

namespace Ukinee.Ddd.Server.SignalR.Dsl;

public class SignalRNotificationServerDefinition<THub>(
    DeclarationContext declarationContext,
    IEntityModuleNode entityModuleNode
) : ServiceFeatureAggregateNode(declarationContext, entityModuleNode);

using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Dsl.Core.Declarations;

namespace Ukinee.Ddd.Client.SignalR.Dsl;

public class SignalRClientDefinition(DeclarationContext declarationContext, IEntityModuleNode parent) : ServiceFeatureAggregateNode(declarationContext, parent);

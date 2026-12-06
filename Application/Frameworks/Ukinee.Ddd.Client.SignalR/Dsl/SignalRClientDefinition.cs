using Ukinee.Ddd.Common.Dsl.Core;
using Ukinee.Ddd.DependencyInjection.Core;

namespace Ukinee.Ddd.Client.SignalR.Dsl;

public class SignalRClientDefinition(DeclarationPlace declarationPlace, IEntityModuleNode parent) : ServiceFeatureAggregateNode(declarationPlace, parent);

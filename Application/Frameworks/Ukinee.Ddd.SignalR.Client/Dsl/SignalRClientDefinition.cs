using Microsoft.Extensions.DependencyInjection;
using Ukinee.Ddd.DependencyInjection.Core;
using Ukinee.Ddd.DependencyInjection.Utils;

namespace Ukinee.Ddd.SignalR.Client.Dsl;

public class SignalRClientDefinition(DeclarationPlace declarationPlace) : FeatureAggregate<ServiceFeatureDefinition>(declarationPlace);

using AspExample.Examples;
using AspExample.Examples.Setups;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Ukinee.Infrastructure.Ddd.Tests.Domain.Announcements;
using Ukinee.Infrastructure.Ddd.Tests.EndToEnd.Client.Extensions;

namespace Ukinee.Ddd.Client.Synchronization.Tests;

public class PositiveCatchUpServiceTests : ClientTestBase
{
    protected override void Configure(IServiceCollection services)
    {
        services.RegisterExampleClient<ExampleServerHub>(Configuration, Config);
    }
    
    [Test]
    public void Invariant_Create_DoesNotUpdateStorage()
    {
        var payload = ExampleAnnouncementFactory.CreateRequest1;
    }
}

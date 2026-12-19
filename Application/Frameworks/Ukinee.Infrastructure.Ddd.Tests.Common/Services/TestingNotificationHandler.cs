using Ukinee.Ddd.Common.EventBus.Contracts;
using Ukinee.Ddd.Common.UnitOfWork.Contacts;

namespace Ukinee.Infrastructure.Ddd.Tests.Common.Services;

public record TestingNotification : ITransactionInterceptableDomainEvent
{
    public required Guid Id { get; init; }
}

public class TestingNotificationHandler : IDomainEventHandler<TestingNotification>
{
    public readonly List<TestingNotification> Notifications = [];

    public Task Handle(TestingNotification notification, CancellationToken cancellationToken)
    {
        Notifications.Add(notification);

        return Task.CompletedTask;
    }
}

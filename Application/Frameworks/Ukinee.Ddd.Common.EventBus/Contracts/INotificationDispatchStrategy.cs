namespace Ukinee.Ddd.Common.EventBus.Contracts;

public interface INotificationDispatchStrategy
{
    public Task Dispatch<T>(T domainEvent, IEnumerable<IDomainEventHandler<T>> handlers, CancellationToken cancellationToken)
    where T : IDomainEvent;
}

public class WhenAllNotificationDispatchStrategy : INotificationDispatchStrategy
{
    public async Task Dispatch<T>(T domainEvent, IEnumerable<IDomainEventHandler<T>> handlers, CancellationToken cancellationToken)
    where T : IDomainEvent
    {
        var count = handlers.TryGetNonEnumeratedCount(out var notEnumeratedCount) ? notEnumeratedCount : 4;

        var tasks = new List<Task>(count);

        foreach (var domainEventHandler in handlers)
        {
            tasks.Add(domainEventHandler.Handle(domainEvent, cancellationToken));
        }

        await Task.WhenAll(tasks);
    }
}

public class ForeachNotificationDispatchStrategy : INotificationDispatchStrategy
{
    public async Task Dispatch<T>(T domainEvent, IEnumerable<IDomainEventHandler<T>> handlers, CancellationToken cancellationToken)
    where T : IDomainEvent
    {
        foreach (var domainEventHandler in handlers)
        {
            await domainEventHandler.Handle(domainEvent, cancellationToken);
        }
    }
}

using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace Ukinee.Ddd.Common.EventBus.Contracts;

public interface INotificationDispatcher
{
    public Task Dispatch<T>(T domainEvent, CancellationToken cancellationToken)
    where T : IDomainEvent;

    public Task Dispatch(IDomainEvent domainEvent, CancellationToken cancellationToken);
}

public class NotificationDispatcher(
    IServiceProvider serviceProvider,
    INotificationDispatchStrategy strategy
) : INotificationDispatcher
{
    private readonly ConcurrentDictionary<Type, Executor> _executors = new ConcurrentDictionary<Type, Executor>();

    public Task Dispatch<T>(T domainEvent, CancellationToken cancellationToken)
    where T : IDomainEvent
    {
        Debug.Assert(domainEvent != null);
        Debug.Assert(typeof(T) != typeof(IDomainEvent));

        ArgumentNullException.ThrowIfNull(domainEvent);

        var handlers = serviceProvider.GetServices<IDomainEventHandler<T>>();

        return strategy.Dispatch(domainEvent, handlers, cancellationToken);
    }

    public Task Dispatch(IDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);

        var executor = _executors.GetOrAdd(
            domainEvent.GetType(),
            static (domainEventType, dispatcher) =>
            {
                var openMethod = dispatcher
                                     .GetType()
                                     .GetMethod(nameof(Dispatch), 1, [Type.MakeGenericMethodParameter(0), typeof(CancellationToken)])
                                 ?? throw new InvalidOperationException("Couldn't find method");
                
                var concreteMethod = openMethod.MakeGenericMethod(domainEventType);

                return new Executor(Func);

                Task Func(IDomainEvent innerEvent, CancellationToken token)
                {
                    return (Task)concreteMethod.Invoke(dispatcher, [innerEvent, token])!;
                }
            },
            this
        );

        return executor.Execute(domainEvent, cancellationToken);
    }

    private readonly record struct Executor(Func<IDomainEvent, CancellationToken, Task> Execute);
}

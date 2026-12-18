using Microsoft.Extensions.Logging;
using Ukinee.Ddd.Common.EventBus.Contracts;
using Ukinee.Ddd.Common.UnitOfWork.Contacts;

namespace Ukinee.Ddd.Common.Storage.MediatR;

public class TransactionMediatorDecorator(
    ILogger<TransactionMediatorDecorator> logger,
    IUnitOfWorkProvider ouwProvider,
    INotificationDispatcher inner
) : INotificationDispatcher
{
    public Task Dispatch<T>(T domainEvent, CancellationToken cancellationToken)
    where T : IDomainEvent
    {
        var uow = ouwProvider.Current;
        
        if(uow == null)
            return inner.Dispatch(domainEvent, cancellationToken);

        return Dispatch(domainEvent as IDomainEvent, cancellationToken);
    }

    public async Task Dispatch(IDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        var uow = ouwProvider.Current;

        if (uow == null && domainEvent is not IPostCommitDomainEvent)
        {
            await inner.Dispatch(domainEvent, cancellationToken);

            return;
        }

        if (uow == null && domainEvent is IPostCommitDomainEvent)
        {
            if (logger.IsEnabled(LogLevel.Warning))
                logger.LogWarning(
                    "{DomainEventType} is implementing IPostCommitDomainEvent and not supposed to be used without transaction",
                    domainEvent.GetType().Name
                );

            await inner.Dispatch(domainEvent, cancellationToken);

            return;
        }

        if (uow != null && domainEvent is not IPostCommitDomainEvent)
        {
            await inner.Dispatch(domainEvent, cancellationToken);

            return;
        }

        if (uow != null && domainEvent is IPostCommitDomainEvent concrete)
        {
            uow.RegisterEvent(concrete);

            return;
        }
    }
}

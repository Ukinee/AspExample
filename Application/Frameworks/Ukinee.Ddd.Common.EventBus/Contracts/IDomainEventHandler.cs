namespace Ukinee.Ddd.Common.EventBus.Contracts;

public interface IDomainEventHandler<in TDomainEvent>
{
    public Task Handle(TDomainEvent domainEvent, CancellationToken cancellationToken);
}
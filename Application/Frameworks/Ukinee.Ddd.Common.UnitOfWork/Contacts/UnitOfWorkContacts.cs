using Ukinee.Ddd.Common.EventBus.Contracts;

namespace Ukinee.Ddd.Common.UnitOfWork.Contacts;

public interface IPostCommitDomainEvent : IDomainEvent;
public interface ITransactionDomainEvent : IDomainEvent;

public interface IUnitOfWorkFactory
{
    public IUnitOfWork Create<TTag>();
}

public interface IUnitOfWorkProvider
{
    public IEditableUnitOfWork? Current { get; }
}

public interface IUnitOfWork : IAsyncDisposable
{
    public Type Tag { get; }

    public Task CommitAsync(CancellationToken cancellationToken);
    public Task RollbackAsync(CancellationToken cancellationToken);
}

public interface IEditableUnitOfWork : IUnitOfWork
{
    public void ThrowIfNotAffiliatedWith<TTag>();
    public bool HasAsPart(Type ownerType);

    public void RegisterEvent(IPostCommitDomainEvent domainEvent);
    public void RegisterPart(IUnitOfWorkPart part);
}

public interface IUnitOfWorkPart : IAsyncDisposable
{
    public Type OwnerType { get; }

    public ValueTask PrepareToCommitAsync(CancellationToken cancellationToken);
    public ValueTask CommitAsync(CancellationToken cancellationToken);
    
    public ValueTask RollbackAsync(CancellationToken cancellationToken);
}

using Ukinee.Ddd.Common.EventBus.Contracts;
using Ukinee.Ddd.Common.UnitOfWork.Contacts;

namespace Ukinee.Ddd.Common.UnitOfWork.Domain;

internal sealed class AmbientUnitOfWork : IEditableUnitOfWork
{
    private readonly Func<AmbientUnitOfWork, CancellationToken, Task> _commit;
    private readonly Func<AmbientUnitOfWork, CancellationToken, Task> _rollback;
    private readonly List<IUnitOfWorkPart> _parts = [];
    private readonly List<ITransactionInterceptableDomainEvent> _postCommitEvents = [];

    private bool _isCompleted;

    private AmbientUnitOfWork(
        Type tag,
        Func<AmbientUnitOfWork, CancellationToken, Task> commit,
        Func<AmbientUnitOfWork, CancellationToken, Task> rollback
    )
    {
        Tag = tag;
        _commit = commit;
        _rollback = rollback;
    }

    public Type Tag { get; }

    public IReadOnlyList<ITransactionInterceptableDomainEvent> PostCommitEvents => _postCommitEvents;
    public IReadOnlyList<IUnitOfWorkPart> Parts => _parts;

    public static AmbientUnitOfWork Create<TTag>(
        Func<AmbientUnitOfWork, CancellationToken, Task> commit,
        Func<AmbientUnitOfWork, CancellationToken, Task> rollback
    )
    {
        return new AmbientUnitOfWork(
            typeof(TTag),
            commit,
            rollback
        );
    }

    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        if (_isCompleted)
            throw new InvalidOperationException($"{nameof(AmbientUnitOfWork)} is completed and cannot be commited.)");

        _isCompleted = true;

        try
        {
            await _commit.Invoke(this, cancellationToken);
        }
        finally
        {
            Clear();
        }
    }

    public async Task RollbackAsync(CancellationToken cancellationToken)
    {
        if (_isCompleted)
            throw new InvalidOperationException($"{nameof(AmbientUnitOfWork)} is completed and cannot be rolled back.)");

        _isCompleted = true;

        try
        {
            await _rollback.Invoke(this, cancellationToken);
        }
        finally
        {
            Clear();
        }
    }

    public void ThrowIfNotAffiliatedWith<TTag>()
    {
        if (Tag != typeof(TTag))
            throw new InvalidOperationException($"UnitOfWork is bound to {Tag.Name}, not {typeof(TTag).Name}.");
    }

    public bool HasAsPart(Type ownerType)
    {
        return _parts.Any(x => x.OwnerType == ownerType);
    }

    public void RegisterEvent(ITransactionInterceptableDomainEvent domainEvent)
    {
        if (_isCompleted)
            throw new InvalidOperationException($"{nameof(AmbientUnitOfWork)} is completed and cannot accept notifications.)");

        _postCommitEvents.Add(domainEvent);
    }

    public void RegisterPart(IUnitOfWorkPart part)
    {
        if (_isCompleted)
            throw new InvalidOperationException($"{nameof(AmbientUnitOfWork)} is completed and cannot accept parts.)");

        _parts.Add(part);
    }

    private void Clear()
    {
        _postCommitEvents.Clear();
        _parts.Clear();
    }

    public async ValueTask DisposeAsync()
    {
        if (_isCompleted)
            return;

        await RollbackAsync(CancellationToken.None);
    }
}

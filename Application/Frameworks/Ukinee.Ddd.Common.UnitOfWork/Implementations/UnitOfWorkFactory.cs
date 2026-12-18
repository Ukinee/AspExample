using Ukinee.Ddd.Common.EventBus.Contracts;
using Ukinee.Ddd.Common.UnitOfWork.Contacts;
using Ukinee.Ddd.Common.UnitOfWork.Domain;

namespace Ukinee.Ddd.Common.UnitOfWork.Implementations;

public class UnitOfWorkFactory(INotificationDispatcher dispatcher) : IUnitOfWorkFactory, IUnitOfWorkProvider
{
    public IEditableUnitOfWork? Current { get; private set; }

    public IUnitOfWork Create<TTag>()
    {
        if (Current is not null)
            throw new InvalidOperationException("Active transaction already exists.");

        var unitOfWork = AmbientUnitOfWork.Create<TTag>(Commit, Rollback);

        Current = unitOfWork;

        return unitOfWork;
    }

    private async Task Commit(AmbientUnitOfWork unitOfWork, CancellationToken cancellationToken)
    {
        try
        {
            foreach (var part in unitOfWork.Parts)
                await part.PrepareToCommitAsync(cancellationToken);

            foreach (var part in unitOfWork.Parts)
                await part.CommitAsync(cancellationToken);
        }
        finally
        {
            foreach (var part in unitOfWork.Parts)
            {
                try
                {
                    await part.DisposeAsync();
                }
                catch
                { /* log */
                }
            }

            Current = null;
        }

        //Publish after Current becomes null so it won't be captured by transaction

        var failures = new List<Exception>();

        foreach (var notification in unitOfWork.PostCommitEvents)
        {
            try
            {
                await dispatcher.Dispatch(notification, cancellationToken);
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "Deferred notification handler failed: {Notification}", n.GetType().Name);
                failures.Add(ex);
            }
        }

        if (failures.Count > 0)
            throw new AggregateException("One or more deferred notification handlers failed.", failures);
    }

    private async Task Rollback(AmbientUnitOfWork unitOfWork, CancellationToken cancellationToken)
    {
        try
        {
            foreach (var part in unitOfWork.Parts.Reverse())
            {
                try
                {
                    await part.RollbackAsync(cancellationToken);
                }
                catch
                { /* log */
                }
            }
        }
        finally
        {
            foreach (var part in unitOfWork.Parts)
            {
                try
                {
                    await part.DisposeAsync();
                }
                catch
                { /* log */
                }
            }

            Current = null;
        }
    }
}

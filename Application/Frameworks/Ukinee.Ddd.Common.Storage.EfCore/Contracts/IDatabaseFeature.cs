using Microsoft.EntityFrameworkCore;

namespace Ukinee.Ddd.Common.Storage.EfCore.Contracts;

public interface IDatabaseFeature<TTag>
{
    public void Register(ModelBuilder modelBuilder);
}

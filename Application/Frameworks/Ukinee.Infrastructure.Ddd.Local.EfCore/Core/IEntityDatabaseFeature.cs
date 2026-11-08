using Microsoft.EntityFrameworkCore;

namespace Ukinee.Infrastructure.Ddd.Local.EfCore.Core;

public interface IEntityDatabaseFeature<TTag>
{
    public void Register(ModelBuilder modelBuilder);
}

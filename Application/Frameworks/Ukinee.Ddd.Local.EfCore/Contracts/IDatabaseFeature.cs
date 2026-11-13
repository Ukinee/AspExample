using Microsoft.EntityFrameworkCore;

namespace Ukinee.Ddd.Local.EfCore.Contracts;

public interface IDatabaseFeature<TTag>
{
    public void Register(ModelBuilder modelBuilder);
}

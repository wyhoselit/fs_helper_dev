using System.Data.Entity;

namespace Foreshow.Helper.Repository.Entity
{
    public interface IDbContextFactory
    {
        TDbContext CreateDbContext<TDbContext>() where TDbContext : DbContext;
    }
}
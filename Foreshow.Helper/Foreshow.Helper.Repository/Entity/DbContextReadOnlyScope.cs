using System.Data;

namespace Foreshow.Helper.Repository.Entity
{
    public class DbContextReadOnlyScope : IDbContextReadOnlyScope
    {
        private readonly DbContextScope _internalScope;
        private IDbContextFactory dbContextFactory;
        private object isolationLevel;
        private DbContextScopeOption joiningOption;

        public DbContextReadOnlyScope(IDbContextFactory dbContextFactory = null)
            : this(DbContextScopeOption.JoinExisting, null, dbContextFactory)
        {
        }

        public DbContextReadOnlyScope(IsolationLevel isolationLevel, IDbContextFactory dbContextFactory = null)
            : this(DbContextScopeOption.ForceCreateNew, isolationLevel, dbContextFactory)
        {
        }

        public DbContextReadOnlyScope(DbContextScopeOption joiningOption, IsolationLevel? isolationLevel,
            IDbContextFactory dbContextFactory)
        {
            _internalScope = new DbContextScope(joiningOption, true, isolationLevel, dbContextFactory);
        }

        public IDbContextCollection DbContexts
        {
            get { return _internalScope.DbContexts; }
        }

        public void Dispose()
        {
            _internalScope.Dispose();
        }
    }
}
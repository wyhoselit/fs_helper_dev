using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using log4net;

namespace Foreshow.Helper.Repository.Entity
{
    /// <summary>
    ///     As its name suggests, DbContextCollection maintains a collection of DbContext instances.
    ///     What it does in a nutshell:
    ///     - Lazily instantiates DbContext instances when its Get Of TDbContext () method is called
    ///     (and optionally starts an explicit database transaction).
    ///     - Keeps track of the DbContext instances it created so that it can return the existing
    ///     instance when asked for a DbContext of a specific type.
    ///     - Takes care of committing / rolling back changes and transactions on all the DbContext
    ///     instances it created when its Commit() or Rollback() method is called.
    /// </summary>
    public class DbContextCollection : IDbContextCollection
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IDbContextFactory _dbContextFactory;
        private readonly bool _readOnly;
        private readonly Dictionary<DbContext, DbContextTransaction> _transactions;
        private bool _completed;
        private bool _disposed;
        private IsolationLevel? _isolationLevel;

        public DbContextCollection(bool readOnly = false, IsolationLevel? isolationLevel = null,
            IDbContextFactory dbContextFatctory = null)
        {
            _disposed = false;
            _completed = false;
            InitializedDbContexts = new Dictionary<Type, DbContext>();
            _transactions = new Dictionary<DbContext, DbContextTransaction>();
            _readOnly = readOnly;
            _isolationLevel = isolationLevel;
            _dbContextFactory = dbContextFatctory;
        }

        internal Dictionary<Type, DbContext> InitializedDbContexts { get; }

        public void Dispose()
        {
            if (_disposed) return;

            if (!_completed)
            {
                try
                {
                    if (_readOnly) Commit();
                    else Rollback();
                }
                catch (Exception e)
                {
                    Logger.Debug("Dispose Commit Error", e);
                }
            }
            foreach (var dbContext in InitializedDbContexts.Values)
            {
                try
                {
                    dbContext.Dispose();
                }
                catch (Exception e)
                {
                    Logger.Debug("Dispose Error", e);
                }
            }
            InitializedDbContexts.Clear();
            _disposed = true;
        }

        public TDbContext Get<TDbContext>() where TDbContext : DbContext
        {
            if (_disposed)
            {
                var exp = new ObjectDisposedException("DbContextCollection");
                Logger.Error("DbContextColletion disposed.", exp);
                throw exp;
            }
            var requestedType = typeof (TDbContext);

            if (!InitializedDbContexts.ContainsKey(requestedType))
            {
                //First Time we've been asked for this particular DbContext type.
                // Create one, cache it and start its database transaction if needed.
                var dbContext = _dbContextFactory != null
                    ? _dbContextFactory.CreateDbContext<TDbContext>()
                    : Activator.CreateInstance<TDbContext>();
                InitializedDbContexts.Add(requestedType, dbContext);
                if (_readOnly)
                {
                    dbContext.Configuration.AutoDetectChangesEnabled = false;
                }
                if (_isolationLevel.HasValue)
                {
                    var tran = dbContext.Database.BeginTransaction(_isolationLevel.Value);
                    _transactions.Add(dbContext, tran);
                }
            }
            return InitializedDbContexts[requestedType] as TDbContext;
        }

        public int Commit()
        {
            if (_disposed)
            {
                var exp = new ObjectDisposedException("DbContextCollection");
                Logger.Error("DbContextColletion disposed.", exp);
                throw exp;
            }
            if (_completed)
            {
                var exp =
                    new InvalidOperationException(
                        "You cannot call Commit() or Rollback more than once on DbContextCollection. " +
                        "All the changes in the DbContext instances managed by this collection have already been saved or rollback " +
                        "and all database transactions have been completed and closed. " +
                        "If you wish to make more data changes, create a new DbContextCollection and make your changes there.");
                Logger.Error("DbContextColletion completed.", exp);
                throw exp;
            }
            // Best effort.You'll note that we're not actually implementing an atomic commit
            // here. It entirely possible that one DbContext instance will be committed successfully
            // and another will fail. Implementing an atomic commit would require us to wrap
            // all of this in a TransactionScope. The problem with TransactionScope is that 
            // the database transaction it creates may be automatically promoted to a 
            // distributed transaction if our DbContext instances happen to be using different 
            // databases. And that would require the DTC service (Distributed Transaction Coordinator)
            // to be enabled on all of our live and dev servers as well as on all of our dev workstations.
            // Otherwise the whole thing would blow up at runtime. 

            // In practice, if our services are implemented following a reasonably DDD approach,
            // a business transaction (i.e. a service method) should only modify entities in a single
            // DbContext. So we should never find ourselves in a situation where two DbContext instances
            // contain uncommitted changes here. We should therefore never be in a situation where the below
            // would result in a partial commit. 
            ExceptionDispatchInfo lastError = null;
            var c = 0;
            foreach (var dbContext in InitializedDbContexts.Values)
            {
                try
                {
                    if (!_readOnly)
                    {
                        c += dbContext.SaveChanges();
                    }
                    //If we've started an explicit database transaction, time to commit it now.
                    var tran = GetValueOrDefault(_transactions, dbContext);
                    if (tran != null)
                    {
                        tran.Commit();
                        tran.Dispose();
                    }
                }
                catch (Exception e)
                {
                    lastError = ExceptionDispatchInfo.Capture(e);
                }
            }
            _transactions.Clear();
            _completed = true;

            if (lastError != null)
            {
                Logger.Error("Commit Error.", lastError.SourceException);
                lastError.Throw(); // Re-throw while maintaining the exception's original stack track.
            }
            return c;
        }

        public Task<int> CommitAsync()
        {
            return CommitAsync(CancellationToken.None);
        }

        public async Task<int> CommitAsync(CancellationToken cancelToken)
        {
            if (cancelToken == null)
            {
                var exp = new ArgumentNullException("cancelToken");
                Logger.Error("cancelToken is null", exp);
            }
            if (_disposed)
            {
                var exp = new ObjectDisposedException("DbContextCollection");
                Logger.Error("DbContextColletion disposed.", exp);
                throw exp;
            }
            if (_completed)
            {
                var exp =
                    new InvalidOperationException(
                        "You cannot call Commit() or Rollback more than once on DbContextCollection. " +
                        "All the changes in the DbContext instances managed by this collection have already been saved or rollback " +
                        "and all database transactions have been completed and closed. " +
                        "If you wish to make more data changes, create a new DbContextCollection and make your changes there.");
                Logger.Error("DbContextColletion completed.", exp);
                throw exp;
            }
            ExceptionDispatchInfo lastError = null;
            var c = 0;
            foreach (var dbContext in InitializedDbContexts.Values)
            {
                try
                {
                    if (!_readOnly)
                    {
                        c += await dbContext.SaveChangesAsync(cancelToken).ConfigureAwait(false);
                    }
                    //If we've started an explicit database transaction, time to commit it now.
                    var tran = GetValueOrDefault(_transactions, dbContext);
                    if (tran != null)
                    {
                        tran.Commit();
                        tran.Dispose();
                    }
                }
                catch (Exception e)
                {
                    lastError = ExceptionDispatchInfo.Capture(e);
                }
            }
            _transactions.Clear();
            _completed = true;

            if (lastError != null)
            {
                Logger.Error("Commit Error.", lastError.SourceException);
                lastError.Throw(); // Re-throw while maintaining the exception's original stack track.
            }
            return c;
        }

        public void Rollback()
        {
            if (_disposed)
            {
                var exp = new ObjectDisposedException("DbContextCollection");
                Logger.Error("DbContextColletion disposed.", exp);
                throw exp;
            }
            if (_completed)
            {
                var exp =
                    new InvalidOperationException(
                        "You cannot call Commit() or Rollback more than once on DbContextCollection. " +
                        "All the changes in the DbContext instances managed by this collection have already been saved or rollback " +
                        "and all database transactions have been completed and closed. " +
                        "If you wish to make more data changes, create a new DbContextCollection and make your changes there.");
                Logger.Error("DbContextColletion completed.", exp);
                throw exp;
            }
            ExceptionDispatchInfo lastError = null;
            foreach (var dbContext in InitializedDbContexts.Values)
            {
                // There's no need to explicitly rollback changes in a DbContext as
                // DbContext doesn't save any changes until its SaveChanges() method is called.
                // So "rolling back" for a DbContext simply means not calling its SaveChanges()
                // method. 

                // But if we've started an explicit database transaction, then we must roll it back.
                var tran = GetValueOrDefault(_transactions, dbContext);
                if (tran != null)
                {
                    try
                    {
                        tran.Rollback();
                        tran.Dispose();
                    }
                    catch (Exception e)
                    {
                        lastError = ExceptionDispatchInfo.Capture(e);
                    }
                }
            }
            _transactions.Clear();
            _completed = true;

            if (lastError != null)
            {
                Logger.Error("Commit Error.", lastError.SourceException);
                lastError.Throw(); // Re-throw while maintaining the exception's original stack track.
            }
        }

        private static TValue GetValueOrDefault<TKey, TValue>(IDictionary<TKey, TValue> dictionary, TKey key)
        {
            TValue value;
            return dictionary.TryGetValue(key, out value) ? value : default(TValue);
        }
    }
}
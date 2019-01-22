using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using Foreshow.Helper.Repository;
using Foreshow.Helper.Repository.Entity;
using FsWeb.Models;
using FsWeb.Repository.Configuration;
using log4net;

namespace FsWeb.Repository
{
    public partial class WebAppRepository : RepositoryBase<WebAppDbContext>, IWebAppRepository
    {
        private static readonly object CacheLockObject = new object();

        private static readonly ReaderWriterLockSlim ReaderWriterLock =
            new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);

        private static readonly ICache _cacheData =
            new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache");

        private static WebAppRepositoryConfig _configuration;
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static readonly List<FsModule> _fsModules = new List<FsModule>();
        private readonly IAmbientDbContextLocator _ambientDbContextLocator;
        private SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1);

        #region ctor Init

        public WebAppRepository()
            : this(new WebAppRepositoryConfig())
        {
        }

        public WebAppRepository(string dbPath)
            : this(new WebAppRepositoryConfig {WebAppRepositoryDbPath = dbPath})
        {
        }

        public WebAppRepository(WebAppRepositoryConfig configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("configuration");
            }
            if (configuration.WebAppRepositoryDbPath.IsEmpty())
            {
                //set Default;
                configuration.WebAppRepositoryDbPath = Path.Combine(
                    GetType().Assembly.GetFolder(),
                    "../App_Data",
                    "webappConfig.db");
            }
            Logger.InfoFormat("WebAppRepository Current Version: {0}"
                , Version
                );
            // AutoMapperConfiguration.Configuration();
            _configuration = configuration;
            //_scomConfiguration.PropertyChanged += _scomConfiguration_PropertyChanged;
            _configuration.PropertyChanged += _configuration_PropertyChanged;

            Logger.Debug(
                $"WebAppRepository: cacheMemory={MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache"}");
            //Default current Version
            //DataContext.SchemaInfoes.Add(
            //    new SchemaInfo { Version = WebAppContextHelper.RequiredDatabaseVersion });
            DbMigrate();
        }

        private void _configuration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            //throw new NotImplementedException();
        }

        private void DbMigrate()
        {
            var isbreaked = false;
            try
            {
                ReaderWriterLock.EnterWriteLock();
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"DbMigrate: Waiting Read{ReaderWriterLock.WaitingReadCount}");
                }
                else
                {
                    //http://hintdesk.com/sqlite-with-entity-framework-code-first-and-migration/
                    //Logger.Debug("DbMigrate: Called");

                    var currentVersion = 0;
                    var schemaInfo = DataContext.SchemaInfoes;
                    if (schemaInfo.Any())
                    {
                        currentVersion = schemaInfo.Select(x => x.Version).Max();

                        //Logger.Debug($"DbMigrate: currentVersion: {currentVersion}");
                    }
                    var sqliteHelper = new WebAppContextHelper();
                    Logger.Debug(
                        $"Required Database Version: {WebAppContextHelper.RequiredDatabaseVersion} vs current version {currentVersion}");
                    while (currentVersion < WebAppContextHelper.RequiredDatabaseVersion)
                    {
                        Logger.DebugFormat("DbMigrate: Run current Ver: {0}", currentVersion);
                        currentVersion++;
                        foreach (var migration in sqliteHelper.Migrations[currentVersion])
                        {
                            try
                            {
                                Logger.DebugFormat("DbMigrate: Run Migration: {0}", migration);
                                DataContext.Database.ExecuteSqlCommand(migration);
                            }
                            catch (Exception exp)
                            {
                                Logger.Warn("DbMigrate: Run Migration: Error", exp);
                            }
                        }
                        DataContext.SchemaInfoes.Add(new SchemaInfo {Version = currentVersion});
                        DataContext.SaveChanges();
                        //SaveDbChanges().RecordsAffected;
                    }

                    //var tables = DataContext.Database.SqlQuery<string>("SELECT name FROM sqlite_master WHERE type = 'table'");
                    //Logger.Debug($"All Tables: {tables.ToJson()}");
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"DbMigrate: Error", ex);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }
            if (isbreaked)
            {
                Logger.Error($"DbMigrate: Sleep 10");
                Thread.Sleep(10);
                DbMigrate();
            }
        }

        public OperationStatus SaveDbChanges(bool submitChanges = true)
        {
            var opStatus = new OperationStatus {Status = true};
            var isbreaked = false;
            try
            {
                ReaderWriterLock.EnterWriteLock();
                if (ReaderWriterLock.WaitingReadCount > 0)
                {
                    isbreaked = true;
                    Logger.Debug($"SaveDbChanges: Waiting Read{ReaderWriterLock.WaitingReadCount}");
                }
                else
                {
                    if (null != DataContext && ConnectionState.Closed != DataContext.Database.Connection.State)
                    {
                        //if (DataContext.Database.Connection.State.HasFlag(ConnectionState.Open))
                        //{

                        //}
                        //else
                        //{
                        //    opStatus.Status = false;
                        //    opStatus.Message = "Db Connection not open";
                        //}
                        if (submitChanges)
                        {
                            opStatus.RecordsAffected = DataContext.SaveChanges();
                        }
                        //DataContext.Database.Connection.Close();
                    }


                    return opStatus;
                }
            }
            catch (Exception exp)
            {
                Logger.Error("WebAppRepo.SaveDbChanges: Error", exp);
                return OperationStatus.CreateFromException("SaveDbChanges: Error", exp);
            }
            finally
            {
                ReaderWriterLock.ExitWriteLock();
            }

            if (isbreaked)
            {
                Logger.Error($"SaveDbChanges: Sleep 10");
                Thread.Sleep(10);
                SaveDbChanges(submitChanges);
            }
            return opStatus;
        }

        public List<FsModule> FsModules => _fsModules;
        public WebAppRepositoryConfig Configuration => _configuration;

        public ICache CacheData => _cacheData;

        public static SQLiteConnection GetSqLiteConnection
        {
            get
            {
                //https://stackoverflow.com/questions/31971905/enable-shared-cache-mode-in-system-data-sqlite-net
                var builder = new SQLiteConnectionStringBuilder
                {
                    DataSource =
                        _configuration
                            .WebAppRepositoryDbPath,
                    ForeignKeys = true,
                    DateTimeFormat =
                        SQLiteDateFormats
                            .UnixEpoch,
                    DateTimeKind =
                        DateTimeKind.Utc,
                    JournalMode = SQLiteJournalModeEnum.Wal
                };
                builder.Add("cache", "shared");
                Logger.Debug($"GetSqLiteConnection: {builder.ConnectionString}");
                return new SQLiteConnection
                {
                    ////http://stackoverflow.com/questions/19111064/cannot-use-sqlite-wal-mode
                    /// https://www.sqlite.org/wal.html
                    /// SQLite is pretty performant but in singlethreaded and/or read-mostly environment.
                    /// It starts choking once you have many threads that need to also write data, new WAL mode helps, 
                    /// but it wont be as good as your generic SQL database server. But at that point you probably have either 
                    /// pretty complicated queries or push thousands requests per sec
                    
                    ConnectionString = builder
                        .ConnectionString
                };
            }
        }

        public static readonly Version Version = typeof (WebAppRepository).Assembly.GetName().Version;

        #endregion
    }
}
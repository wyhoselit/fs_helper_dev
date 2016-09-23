using System;
using System.Collections.Generic;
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
        private static readonly InMemoryCache cacheMemory = new InMemoryCache();
        private static WebAppRepositoryConfig _configuration;
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IAmbientDbContextLocator _ambientDbContextLocator;
        private SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1);

        public static int RequiredDatabaseVersion = 1;

        #region ctor Init

        public WebAppRepository()
            : this(new WebAppRepositoryConfig())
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
                    "webappConfig.sqlite");
            }
            Logger.InfoFormat("WebAppRepository Current Version: {0}"
                , WebAppRepository.Version
                );
            // AutoMapperConfiguration.Configuration();
            _configuration = configuration;
            DbMigrate();
        }
         
        private void DbMigrate()
        {
            lock (CacheLockObject)
            {
                //http://hintdesk.com/sqlite-with-entity-framework-code-first-and-migration/
                //Logger.Debug("DbMigrate: Called");
                
                    var currentVersion = 0;
                var schemaInfo = DataContext.SchemaInfoes;
                    if (schemaInfo.Any() )
                    {
                        currentVersion = schemaInfo.Max(x => x.Version);
                    }
                    var sqliteHelper = new WebAppContextHelper();
                    while (currentVersion < RequiredDatabaseVersion)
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
                                Logger.Error("DbMigrate: Run Migration: Error{0}", exp);
                            }

                        }
                    DataContext.SchemaInfoes.Add(new SchemaInfo { Version = currentVersion });
                    DataContext.SaveChanges();
                    }
            }
        }

        public OperationStatus SaveDbChanges()
        {
            lock (CacheLockObject)
            {
                var opStatus = new OperationStatus { Status = true };
                opStatus.RecordsAffected = DataContext.SaveChanges();
                return opStatus;
            }
        }



        public WebAppRepository(string dbPath)
            : this(new WebAppRepositoryConfig {WebAppRepositoryDbPath = dbPath})
        {
        }

        public WebAppRepositoryConfig Configuration => _configuration;

        public static SQLiteConnection GetSqLiteConnection => new SQLiteConnection
        {
            ////http://stackoverflow.com/questions/19111064/cannot-use-sqlite-wal-mode
            /// https://www.sqlite.org/wal.html
            /// SQLite is pretty performant but in singlethreaded and/or read-mostly environment.
            /// It starts choking once you have many threads that need to also write data, new WAL mode helps, 
            /// but it wont be as good as your generic SQL database server. But at that point you probably have either 
            /// pretty complicated queries or push thousands requests per sec

            ConnectionString =
                new SQLiteConnectionStringBuilder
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
                }
                    .ConnectionString
        };

        public static readonly Version Version = Assembly.GetEntryAssembly().GetName().Version;

        #endregion
    }
}
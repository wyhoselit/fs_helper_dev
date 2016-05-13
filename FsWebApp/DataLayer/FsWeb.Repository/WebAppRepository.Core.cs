using System;
using System.Data.SQLite;
using System.IO;
using System.Reflection;
using System.Threading;
using Foreshow.Helper;
using Foreshow.Helper.Repository;
using Foreshow.Helper.Repository.Entity;
using FsWeb.Models;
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
            // AutoMapperConfiguration.Configuration();
            _configuration = configuration;
        }


        public WebAppRepository(string dbPath)
            : this(new WebAppRepositoryConfig {WebAppRepositoryDbPath = dbPath})
        {
        }

        public WebAppRepositoryConfig Configuration => _configuration;

        public static SQLiteConnection GetSqLiteConnection => new SQLiteConnection
        {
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
                        DateTimeKind.Utc
                }
                    .ConnectionString
        };

        #endregion
    }
}
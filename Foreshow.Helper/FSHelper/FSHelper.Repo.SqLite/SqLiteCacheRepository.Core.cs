using System;
using System.Data.SQLite;
using System.Diagnostics;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Repository;
using FSHelper.Repo.SqLite.Model;
using log4net;

namespace FSHelper.Repo.SqLite
{
    public partial class SqLiteCacheRepository : RepositoryBase<SqLiteCacheDbContext>, ISqLiteCacheRepository
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _configuration.
        /// </summary>
        private static SqLiteConfiguration _configuration;

        /// <summary>
        ///     The _cache data.
        /// </summary>
        private ICache _cacheData = new InMemoryCache(MethodBase.GetCurrentMethod().DeclaringType?.Name ?? "DefaultCache");

        /// <summary>
        ///     Initializes a new instance of the <see cref="SqLiteCacheRepository" /> class.
        /// </summary>
        public SqLiteCacheRepository()
            : this(new SqLiteConfiguration())
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SqLiteCacheRepository" /> class.
        /// </summary>
        /// <param name="sqlLitePath">
        ///     The sql lite path.
        /// </param>
        public SqLiteCacheRepository(string sqlLitePath)
            : this(new SqLiteConfiguration(sqlLitePath))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SqLiteCacheRepository" /> class.
        /// </summary>
        /// <param name="configuration">
        ///     The configuration.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// </exception>
        public SqLiteCacheRepository(SqLiteConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("configuration");
            }

            _configuration = configuration;
        }

        /// <summary>
        ///     Gets the get connection string.
        /// </summary>
        public static string GetConnectionString => _configuration.DbPath;

        public static SQLiteConnection GetSQLiteConnection
        {
            get
            {
                var builder = new SQLiteConnectionStringBuilder
                {
                    DataSource =
                        _configuration.DbPath,
                    ForeignKeys = true,
                    DateTimeFormat =
                        SQLiteDateFormats
                            .UnixEpoch,
                    DateTimeKind =
                        DateTimeKind.Utc
                };
                builder.Add("cache", "shared");
                Logger.Debug($"GetSQLiteConnection: { builder.ConnectionString }");
                return 
                new SQLiteConnection
                {
                    ConnectionString =
                    builder.ConnectionString 
                };
            }
        }

        public virtual string AssemblyFileVersion =>
            FileVersionInfo.
                GetVersionInfo(Assembly.GetExecutingAssembly().Location).
                FileVersion;

        public ICache CacheData
        {
            get
            {
                return _cacheData;
            }

            set
            {
                _cacheData = value;
            }
        }

        public ICache CacheData1
        {
            get
            {
                return _cacheData;
            }

            set
            {
                _cacheData = value;
            }
        }


        /// <summary>
        ///     Gets the sq lite configuration.
        /// </summary>
        public virtual SqLiteConfiguration SqLiteConfiguration => _configuration;

        public void Dispose()
        {
            Logger.Debug($"SqLiteCache Dispose:");
            if (CacheData != null)
            {
                CacheData.Dispose();
                CacheData = null;
            }
        }
    }
}
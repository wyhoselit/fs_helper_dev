using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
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
        private ICache _cacheData = new InMemoryCache();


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

        public virtual string AssemblyFileVersion => 
            FileVersionInfo.
            GetVersionInfo(Assembly.GetExecutingAssembly().Location).
            FileVersion;

        /// <summary>
        ///     Gets the sq lite configuration.
        /// </summary>
        public virtual SqLiteConfiguration SqLiteConfiguration => _configuration;

        /// <summary>
        ///     Gets the get connection string.
        /// </summary>
        public static string GetConnectionString => _configuration.DbPath;

        public static SQLiteConnection GetSQLiteConnection => new SQLiteConnection
        {
            ConnectionString =
                new SQLiteConnectionStringBuilder
                {
                    DataSource =
                        _configuration.DbPath,
                    ForeignKeys = true,
                    DateTimeFormat =
                        SQLiteDateFormats
                            .UnixEpoch,
                    DateTimeKind =
                        DateTimeKind.Utc
                }
                    .ConnectionString
        };
    }
}

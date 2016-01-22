namespace FsWeb.Repository
{
    #region

    using System;
    using System.Data.SQLite;
    using System.IO;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository;

    using FsWeb.Models;

    #endregion

    public class WebAppLogRepository : RepositoryBase<WebAppLogDbContext>, IWeAppLogRepository
    {
        private static WebAppRepositoryConfig _configuration;

        public WebAppLogRepository()
            : this(new WebAppRepositoryConfig())
        {
        }
        public WebAppLogRepository(string dbPath)
            : this(new WebAppRepositoryConfig() { WebAppRepositoryDbPath = dbPath })
        {
        }
        public WebAppLogRepository(WebAppRepositoryConfig configuration)
        {
            if (configuration.IsNull())
            {
                throw new ArgumentNullException("configuration");
            }
            if (configuration.WebAppRepositoryDbPath.IsEmpty())
            {
                //set Default;
                configuration.WebAppRepositoryDbPath = Path.Combine(this.GetType().Assembly.GetFolder(), "WebAppLog.db");
            }
            // AutoMapperConfiguration.Configuration();
            _configuration = configuration;
        }

        public static SQLiteConnection GetSQLiteConnection
        {
            get
            {
                return new SQLiteConnection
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
            }
        }

        public WebAppRepositoryConfig GetRepositoryConfig()
        {
            return _configuration;
        }
    }
}
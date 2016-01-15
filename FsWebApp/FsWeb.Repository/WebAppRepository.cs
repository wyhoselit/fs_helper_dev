namespace FsWeb.Repository
{
    using System;
    using System.Data.SQLite;
    using System.Reflection;

    using Foreshow.Helper.Repository;

    using FsWeb.Models;

    using log4net;

    public class WebAppRepository : RepositoryBase<WebAppDbContext>
    {
        private static readonly object CacheLockObject = new object();

        private static WebAppRepositoryConfig _configuration;
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);


        public WebAppRepository(string dbPath)
        {
            _configuration.WebAppRepositoryDbPath = dbPath;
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
                                               _configuration.WebAppRepositoryDbPath,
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
    }
}

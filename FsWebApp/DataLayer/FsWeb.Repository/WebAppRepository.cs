namespace FsWeb.Repository
{
    using System;
    using System.Collections.Generic;
    using System.Data.SQLite;
    using System.IO;
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository;

    using FsWeb.Models;

    using log4net;

    public class WebAppRepository : RepositoryBase<WebAppDbContext>, IWebAppRepository
    {
        private static readonly object CacheLockObject = new object();

        private static WebAppRepositoryConfig _configuration;
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public List<WebAppRepositoryConfig> GetAllRepositoryConfigs()
        {
            try
            {
                var query = DataContext.WebAppRepositoryConfig;
                return query.ToList();
            }
            catch (Exception exp)
            {
                
                Logger.Error("GetAllRepositoryConfigs Error: ".Add(
                    exp.Message
                    ),exp);
                return new List<WebAppRepositoryConfig>();
            }
        }

        public WebAppRepository()
            : this(new WebAppRepositoryConfig())
        {}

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
                configuration.WebAppRepositoryDbPath = Path.Combine(this.GetType().Assembly.GetFolder(),"webappConfig.sqlite");
            }
            // AutoMapperConfiguration.Configuration();
            _configuration = configuration;
        }

        public WebAppRepository(string dbPath)
            : this(new WebAppRepositoryConfig()
                       {
                           WebAppRepositoryDbPath = dbPath
                       })
        {
        }

        public WebAppRepositoryConfig Configuration
        {
            get { return _configuration;}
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

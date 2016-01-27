namespace FsWeb.Repository
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;
    using System.Data.SQLite;
    using System.IO;
    using System.Linq;
    using System.Reflection;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;
    using Foreshow.Helper.Repository;

    using FsWeb.Models;
    using FsWeb.Repository.Helpers.Nagios;

    using log4net;

    public class WebAppRepository : RepositoryBase<WebAppDbContext>, IWebAppRepository
    {
        private static readonly object CacheLockObject = new object();

        private static WebAppRepositoryConfig _configuration;
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);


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
                    this.GetType().Assembly.GetFolder(),
                    "webappConfig.sqlite");
            }
            // AutoMapperConfiguration.Configuration();
            _configuration = configuration;
        }

        public WebAppRepository(string dbPath)
            : this(new WebAppRepositoryConfig() { WebAppRepositoryDbPath = dbPath })
        {
        }



        public WebAppRepositoryConfig Configuration
        {
            get
            {
                return _configuration;
            }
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

        #endregion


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
                    ), exp);
                return new List<WebAppRepositoryConfig>();
            }
        }
        public WebAppRepositoryConfig GetRepositoryConfig()
        {
            try
            {
                var query = DataContext.WebAppRepositoryConfig.FirstOrDefault();
                return query;
            }
            catch (Exception exp)
            {

                Logger.Error("GetRepositoryConfig Error: ".Add(
                    exp.Message
                    ), exp);
                return new WebAppRepositoryConfig();
            }
        }
        public OperationStatus SaveWebAppRepositoryConfig(WebAppRepositoryConfig webAppRepositoryConfig)
        {
            var opStatus = new OperationStatus{Status = true};
            try
            {
                //we have only one config.
                webAppRepositoryConfig.Id = 1;

                DataContext.WebAppRepositoryConfig.AddOrUpdate(
                    k => k.Id,
                    webAppRepositoryConfig);
                DataContext.SaveChanges();
                opStatus.Message = "WebApp Config have been saved.";
                opStatus.Data = webAppRepositoryConfig;
                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("SaveWebAppRepositoryConfig Error.".Add(
                    webAppRepositoryConfig.ToJsonNullIgnore(),
                    exp.Message
                    ), exp);
                

                return OperationStatus.CreateFromException(
                    "Save Configuration Error. ".Add(exp.Message),
                    exp
                    );
            }
        }



        public OperationStatus SaveNagiosConfiguration(NagiosConnectorConfiguration nagiosConfig)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                //we only have one config.?
                //nagiosConfig.WebAppRepositoryConfigId = 1;
                nagiosConfig.Password = nagiosConfig.Password.Encrypt();
                DataContext.NagiosConfigurations.AddOrUpdate(
                    k => k.Id,
                    nagiosConfig
                    );
                opStatus.RecordsAffected = DataContext.SaveChanges();
                opStatus.Data = nagiosConfig;
                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("PutRepositoryConfig Error.".Add(
                    nagiosConfig.ToJsonNullIgnore(),
                    exp.Message
                    ), exp);
                return OperationStatus.CreateFromException(
                    "Save Nagios Error. ".Add(exp.Message),
                    exp
                    );
            }
        }


        public List<NagiosConnectorConfiguration> GetAllNagiosConfigs()
        {
            try
            {
                var query = DataContext.NagiosConfigurations;
                return query.ToList();
            }
            catch (Exception exp)
            {

                Logger.Error("GetAllRepositoryConfigs Error: ".Add(
                    exp.Message
                    ), exp);
                return new List<NagiosConnectorConfiguration>();
            }
        }

        public NagiosConnectorConfiguration GetNagiosConfig(int configId)
        {
            try
            {
                var query = DataContext.NagiosConfigurations.SingleOrDefault(q => q.Id == configId);
                var config = query;
                NagiosEngine engine = new NagiosEngine(query.ToNagiosConfiguration());
                
                    var getDbStatus = engine.GetDatabaseStatus;
                    if (getDbStatus.Status)
                    {
                        config.CanConnect = getDbStatus.Status;
                        config.NumberOfRetry = 0;
                        var data = (dynamic)getDbStatus.Data;
                        
                            config.NumberOfStatus = data.StatusCount;
                            config.NumberOfPerformance = data.PerformanceCount;
                    }
                    else
                    {
                        var dbstatus = engine.DbConnectionStatus;
                        config.CanConnect = dbstatus.Status;

                        if (!dbstatus.Status)
                        {
                            config.NumberOfRetry += 1;
                        }
                        config.NumberOfPerformance = 0;
                        config.NumberOfStatus = 0;
                    }
                
                config.Password = config.Password.Decrypt();
                SaveNagiosConfiguration(config);
                return config;
            }
            catch (Exception ex)
            {
                Logger.Error("Get Nagios Config Error : Id=".Add(configId,
                    ex.Message),ex);
                return new NagiosConnectorConfiguration();
                
            }
        }

        public OperationStatus DeleteNagiosConfig(NagiosConnectorConfiguration nagiosConfig)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                DataContext.NagiosConfigurations.Remove(nagiosConfig);
                
                opStatus.RecordsAffected = DataContext.SaveChanges();
                opStatus.Data = nagiosConfig;
                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("DeleteNagiosConfig Error.".Add(
                    nagiosConfig.ToJsonNullIgnore(),
                    exp.Message
                    ), exp);
                return OperationStatus.CreateFromException(
                    "Delete Nagios Error. ".Add(exp.Message),
                    exp
                    );
            }
        }

        public OperationStatus GetNagiosConfigConnectionState(int configId)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                if (configId.IsNull() || configId < 1)
                {
                    opStatus.Status = false;
                    opStatus.Message = "Invalid Config Id: " + configId;
                    return opStatus;
                }

                var query = DataContext.NagiosConfigurations.SingleOrDefault(q => q.Id == configId);
                var config = query;
                NagiosEngine engine = new NagiosEngine(query.ToNagiosConfiguration());
                
                var dbstatus = engine.DbConnectionStatus;
                config.CanConnect = dbstatus.Status;

                if (!dbstatus.Status)
                {
                    config.NumberOfRetry += 1;
                }
                config.Password = config.Password.Decrypt();
                SaveNagiosConfiguration(config);

                return dbstatus;
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException(
                    "Nagios config Connection Error. ".Add(exp.Message),
                    exp
                    );
            }
        }
    }
}

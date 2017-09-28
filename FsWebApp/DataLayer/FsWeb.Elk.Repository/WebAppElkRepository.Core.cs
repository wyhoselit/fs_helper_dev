using System;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Repository.Entity;
using FsWeb.Elk.Repository.sqLite.Helper;
using FsWeb.Models;
using log4net;

namespace FsWeb.Elk.Repository
{
    public partial class WebAppElkRepository : IWebAppElkRepository
    {
        private static readonly InMemoryCache _cacheMemory = new InMemoryCache(MethodBase.GetCurrentMethod().Name);
        private static WebAppRepositoryConfig _configuration;
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IAmbientDbContextLocator _ambientDbContextLocator;

        public WebAppElkRepository()
            : this(new WebAppRepositoryConfig())
        {
        }

        public WebAppElkRepository(string dbPath)
            : this(new WebAppRepositoryConfig {WebAppRepositoryDbPath = dbPath})
        {
        }

        public WebAppElkRepository(WebAppRepositoryConfig configuration)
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

            //DbMigrate();
            WebAppDbContextMigrate.DbMigrate();
        }

        private void _configuration_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            //throw new NotImplementedException();
        }
    }
}
namespace FsWeb.Repository.Scom.Helpers
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository.Model;

    using FsWeb.Models;
    using FsWeb.Repository.Helpers.FsDashboard;

    using FSHelper.Scom.Model;

    using global::FsDashboard.Model;
    using global::FsDashboard.Repository;

    using log4net;

    #endregion

    public static class ScomExtensions
    {
        public static string ConfigId(this ScomConnectorConfiguration config)
        {
            return "{0}-{1}-{2}".FormatString(
                config.ScomDbDataSource,
                config.ScomDbDatabase,
                config.ScomDbIntegratedSerurity ? "Integrated" : config.ScomDbUsername);
        }

        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static ScomConfiguration ToScomConfiguration(this ScomConnectorConfiguration config)
        {
            if (config.IsNull())
            {
                return null;
            }
            var dbsetting = new DbSetting
            {
                Database = config.ScomDbDatabase,
                DataSource = config.ScomDbDataSource,
                IntegratedSecuity = config.ScomDbIntegratedSerurity,
                UserName = config.ScomDbUsername,
                Password = config.ScomDbPassword.Decrypt()
            };
            return new ScomConfiguration(dbsetting)
            {
                CacheDatabaseTime = TimeSpan.FromMinutes(config.CacheDatabaseMinute),
                CacheFolder = config.CacheFolder,
                ScomWebUrl = config.ScomWebUrl
            };
        }


        public static ScomConfiguration ToScomConfiguration(this FsScomConfiguration fsConfig)
        {
            if (fsConfig.IsNull() || !fsConfig.IsComplete)
            {
                return null;
            }
            var dbsetting = new DbSetting
                                {
                                    Database = fsConfig.ScomDatabase,
                                    DataSource = fsConfig.ScomDataSource,
                                    IntegratedSecuity = fsConfig.ScomIntegratedSerurity,
                                    UserName = fsConfig.ScomUsername,
                                    Password = fsConfig.ScomPassword.Decrypt()
                                };
            return new ScomConfiguration(dbsetting)
                       {
                           CacheDatabaseTime = fsConfig.CacheDatabaseTime,
                           CacheFolder = fsConfig.CacheFolder,
                           ScomWebUrl = fsConfig.ScomWebUrl
                       };
        }
    }
}
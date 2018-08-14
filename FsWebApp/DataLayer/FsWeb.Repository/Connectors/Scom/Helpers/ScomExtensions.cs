using System;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Repository.Model;
using FsDashboard.Repository;
using FsWeb.Models;
using FSHelper.Scom.Model;
using log4net;
using Foreshow.Helper.Model.DB;

namespace FsWeb.Repository.Scom.Helpers
{
    #region

    

    #endregion

    public static class ScomExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static string ConfigId(this ScomConnectorConfiguration config)
        {
            return "{0}-{1}-{2}".FormatString(
                config.ScomDbDataSource,
                config.ScomDbDatabase,
                config.ScomDbIntegratedSerurity ? "Integrated" : config.ScomDbUsername);
        }

        public static ScomConfiguration ToScomConfiguration(this ScomConnectorConfiguration config)
        {
            if (config.IsNull())
            {
                return null;
            }
            var dbsetting = new DBSetting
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

        public static TimeSpan CacheRepoTime(this ScomConnectorConfiguration config)
        {
            return TimeSpan.FromMinutes(config.CacheDatabaseMinute);
        }

        public static ScomConfiguration ToScomConfiguration(this FsScomConfiguration fsConfig)
        {
            if (fsConfig.IsNull() || !fsConfig.IsComplete)
            {
                return null;
            }
            var dbsetting = new DBSetting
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
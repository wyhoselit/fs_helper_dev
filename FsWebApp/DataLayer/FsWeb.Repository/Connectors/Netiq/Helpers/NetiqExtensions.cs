using System;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Repository.Model;
using FsHelper.Netiq.Model;
using FsWeb.Models;
using log4net;

namespace FsWeb.Repository.Netiq.Helpers
{

    #region

    #endregion

    public static class NetiqExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static TimeSpan CacheRepoTime(this NetiqConnectorConfiguration config)
        {
            return TimeSpan.FromMinutes(config.CacheDatabaseMinute);
        }

        public static NetiqConfiguration ToNetiqConfiguration(this NetiqConnectorConfiguration config)
        {
            var dbSetting = new DbSetting
            {
                DataSource = config.NetiqDbDataSource,
                Database = config.NetiqDbDatabase,
                IntegratedSecuity = config.NetiqDbIntegratedSerurity,
                UserName = config.NetiqDbUsername,
                Password = config.NetiqDbPassword.Decrypt()
            };
            return new NetiqConfiguration
            {
                NetiqDb = dbSetting,
                CacheDatabaseTime = TimeSpan.FromMinutes(config.CacheDatabaseMinute),
                OutdateHours = config.OutdateHours
            };
        }

        //public static NetiqConnectorConfiguration ToNetiqConnectorConfiguration(this NetiqConfiguration config)
        //{

        //    return new NetiqConnectorConfiguration()
        //    {
        //        NetiqDbDataSource = config.NetiqDb.DataSource,
        //        NetiqDbPassword = config.NetiqDb.Password.Encrypt(),

        //    };
        //}

        public static string ConfigId(this NetiqConnectorConfiguration config)
        {
            return "{0}-{1}-{2}".FormatString(
                config.NetiqDbDataSource,
                config.NetiqDbDatabase,
                config.NetiqDbIntegratedSerurity ? "Integrated" : config.NetiqDbUsername);
        }

        public static string ConfigId(this NetiqConfiguration config)
        {
            return "{0}-{1}-{2}".FormatString(
                config.NetiqDb.DataSource,
                config.NetiqDb.Database,
                config.NetiqDb.IntegratedSecuity ? "Integrated" : config.NetiqDb.UserName);
        }
    }
}
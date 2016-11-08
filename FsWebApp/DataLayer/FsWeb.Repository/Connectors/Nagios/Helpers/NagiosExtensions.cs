// --------------------------------------------------------------------------------------------------------------------
// <copyright file="NagiosExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   The nagios extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Reflection;
using Foreshow.Helper;
using FsWeb.Models;
using FSHelper.Nagios.Model;
using log4net;

namespace FsWeb.Repository.Nagios.Helpers
{

    #region

    #endregion

    /// <summary>
    ///     The nagios extensions.
    /// </summary>
    public static class NagiosExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static bool IsComplete(this NagiosConnectorConfiguration config)
        {
            return
                !(config.MysqlServer.IsEmpty() || config.MysqlDatabase.IsEmpty() || config.MysqlPort <= 0
                  || config.MysqlUsername.IsEmpty() || config.MysqlPassword.IsEmpty());
        }

        public static TimeSpan CacheRepoTime(this NagiosConnectorConfiguration config)
        {
            return TimeSpan.FromMinutes(config.CacheDatabaseMinute);
        }

        public static NagiosConfiguration ToNagiosConfiguration(this NagiosConnectorConfiguration config)
        {
            if (config.IsNull()) return null;

            return new NagiosConfiguration
            {
                Mysql = new MysqlDbSetting
                {
                    Server = config.MysqlServer,
                    Database = config.MysqlDatabase,
                    Port = config.MysqlPort,
                    UserName = config.MysqlUsername,
                    Password = config.MysqlPassword.Decrypt()
                },
                CacheDatabaseTime = TimeSpan.FromMinutes(config.CacheDatabaseMinute),
                CacheFolder = config.CacheFolder
            };
        }

        /// <summary>
        ///     The get config id.
        /// </summary>
        /// <param name="config">
        ///     The config.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string GetConfigId(this NagiosConfiguration config)
        {
            return "{0}.{1}.{2}".FormatString(config.Mysql.Server, config.Mysql.Port, config.Mysql.Database);
        }
    }
}
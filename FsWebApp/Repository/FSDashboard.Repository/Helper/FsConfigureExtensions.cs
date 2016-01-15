using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsDashboard.Repository.Helper
{
    using Foreshow.Helper;

    using FSHelper.Nagios.Model;

    using global::FsDashboard.Repository.Models;

    public static class FsConfigureExtensions
    {
        public static NagiosConfiguration ToNagiosConfiguration(this FsNagiosConfiguration fsNagiosConfig)
        {
            if (fsNagiosConfig.IsNull() || !fsNagiosConfig.IsComplete) return null;
            return new NagiosConfiguration(
                fsNagiosConfig.MySqlServer,
                fsNagiosConfig.MysqlPort,
                fsNagiosConfig.MysqlDatabase,
                fsNagiosConfig.MySqlUsername,
                fsNagiosConfig.MysqlPassword.Decrypt())
                       {
                           CacheDatabaseTime = fsNagiosConfig.CacheDatabaseTime,
                           CacheFolder = fsNagiosConfig.CacheFolder
                       };
        }
    }
}

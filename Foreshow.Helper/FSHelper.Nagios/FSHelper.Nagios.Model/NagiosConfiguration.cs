using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Repository.Model;

namespace FSHelper.Nagios.Model
{
    public class NagiosConfiguration
    {
        public MySqlDbSetting DbSetting { get; set; }

        public NagiosConfiguration(
            string mysqlServer,
            int port,
            string mysqlDatabase,
            string username,
            string password
            )
        {
            DbSetting = new MySqlDbSetting
            {
                Server = mysqlServer,
                Database = mysqlDatabase,
                UserName = username,
                Password = password,
                Port = port
            };
            CacheDatabaseTime = TimeSpan.FromMinutes(1);

        }

        public TimeSpan CacheDatabaseTime { get; set; }
        public string CacheFolder { get; set; }

    }
}

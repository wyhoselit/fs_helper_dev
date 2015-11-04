using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Repository.Model;

namespace FSHelper.Nagios.Model
{
    public class NagiosConfiguration
    {
        public DbSetting DbSetting { get; set; }

        public NagiosConfiguration(
            string mysqlServer,
            string mysqlDatabase,
            string username,
            string password
            )
        {
            DbSetting = new DbSetting
            {
                DataSource = mysqlServer,
                Database = mysqlDatabase,
                UserName = username,
                Password = password
            };
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FSHelper.Nagios.Model;
using log4net;

namespace FSHelper.Nagios.Repository.Helper
{
    public static class NagiosExtensions
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);


        public static NagiosServiceStateViews ToNagiosServices(this List<NagiosServiceStateView> nagiosServicesList)
        {
            return new NagiosServiceStateViews(nagiosServicesList);
        }

        public static string ToConnectionString(this MySqlDbSetting dbSetting)
        {
            //https://www.connectionstrings.com/mysql/
            return "server={0};port={1};database={2};uid={3};Pwd={4};".FormatString(
                dbSetting.Server, dbSetting.Port, dbSetting.Database, dbSetting.UserName, dbSetting.Password
                );
        }
    }
}

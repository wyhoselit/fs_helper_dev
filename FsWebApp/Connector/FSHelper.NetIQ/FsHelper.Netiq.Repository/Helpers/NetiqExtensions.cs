using System;
using Foreshow.Helper;
using FsHelper.Netiq.Model;

namespace FsHelper.Netiq.Repository.Helpers
{
    #region

    using System.Reflection;

    using log4net;

    #endregion

    public static class NetiqExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static string GetConfigId(this Lazy<NetiqConfiguration> configLazy )
        {
            return "{0}-{1}-{2}".FormatString(
                       configLazy.Value.NetiqDb.DataSource,
                       configLazy.Value.NetiqDb.Database,
                       configLazy.Value.NetiqDb.UserName);
        }

        //public static string GetHost(this string machine, string legend)
        //{
        //    var machineName = machine;

        //    if (legend.Match("PingMachine"))
        //    {
        //        //PingMachine (www.netiq.com.tw)
        //        //PingMachine www.yahoo.com
        //        machineName = legend
        //                    .MultipleReplace(@"PingMachine:\(:\)") //PingMachine:(:) 
        //                    .Trim();
        //        return machineName;
        //    }
        //    if (legend.Match("urlcheck:"))
        //    {
        //        //urlcheck: http://172.16.88.89/netiq/login.asp
        //        machineName = legend
        //                        .RegReplace(@"urlcheck:(.*)", "$1")
        //                .Trim();
        //        return machineName;
        //    }
        //    if (legend.Match(".*Port Check.*Health"))
        //    {
        //        //FS Port Check VM88N210:9998 Health
        //        machineName = legend
        //                .RegReplace(".*Port Check(.*)Health", "$1")
        //                .Trim();
        //        return machineName;
        //    }
        //    if (legend.Match("Availability for URL"))
        //    {
        //        //Availability for URL 薪資所得稅管理資訊系統
        //        machineName = legend
        //                .Replace("Availability for URL", "")
        //                .Replace("Check", "")
        //                .Trim();
        //        return machineName;
        //    }
        //    //Todo: 
        //    //porthealth

        //    return machineName;
        //}


    }
}
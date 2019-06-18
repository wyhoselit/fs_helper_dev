using System;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Repository.Model;
using FsHelper.Netiq.Model;
using FsWeb.Models;
using log4net;
using Foreshow.Helper.Model.DB;

namespace FsWeb.Repository.Connectors.Netiq.Helpers
{

    #region

    #endregion

    public static class NetiqExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static string GetHost(this string machine, string legend)
        {
            //var domain = machine.RegReplace(@"\w+\.(.*)","$1");
            var machineName = machine; //.Replace(domain,"");

            if (legend.Match("PingMachine"))
            {
                //PingMachine (www.netiq.com.tw)
                //PingMachine www.yahoo.com
                //PingMachine Response Time: D02403-NDFT-AP4
                machineName = legend
                            .MultipleReplace(@"PingMachine,\(,\),Response Time:",mainSplit:",",subSplit:"|") //PingMachine:(:) split with :
                            .Trim()
                            ;


                //Logger.Debug($"GetHost: {legend} = {machineName}");
                return machineName;
            }
            if (legend.Match("urlcheck:"))
            {
                //urlcheck: http://172.16.88.89/netiq/login.asp
                machineName = legend
                                .RegReplace(@"urlcheck:(.*)", "$1")
                                .MultipleReplace("Execution time;Status", mainSplit:";",subSplit:"|")
                        .Trim();
                return machineName;
            }
            if (legend.Match(".*Port Check.*Health"))
            {
                //FS Port Check VM88N210:9998 Health
                machineName = legend
                        .RegReplace(".*Port Check(.*)Health", "$1")
                        .Trim();
                return machineName;
            }

            //porthealth
            if (legend.Match(@".*:\d+ Health"))
            {
                //SQL01:1433 Health
                machineName = legend
                       .RegReplace("(.*:.*) Health", "$1")
                       .Trim();
                return machineName;
            }

            if (legend.Match("for URL"))
            {
                //Availability for URL 薪資所得稅管理資訊系統
                //Processing Time for URL 油價資訊管理與分析系統
                //Connection Time for URL 汽電共生網路申報系統
                //Download Time for URL 電價審議資訊接露專區
                machineName = legend
                        .RegReplace(".* for URL(.*)", "$1")
                        .Replace("Check", "")
                        .Trim();
                return machineName;
            }


            if (legend.Match(@"Host .*\[.+\].*"))
            {
                //Host availability [tpi-vm-a8.epa.gov.tw]
                //Host disk reads [tpi-vm-a4.epa.gov.tw\naa.60060e8010568c50056e6ab50000000a]
                machineName = legend
                        .RegReplace(@"Host .*\[(.+)\].*", "$1")
                        .Trim();
                return machineName;
            }


            return machineName;
        }

        public static TimeSpan CacheRepoTime(this NetiqConnectorConfiguration config)
        {
            return TimeSpan.FromMinutes(config.CacheDatabaseMinute);
        }

        public static NetiqConfiguration ToNetiqConfiguration(this NetiqConnectorConfiguration config)
        {
            var dbSetting = new DBSetting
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
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsHelper.Zabbix.Models;
using FsWeb.Models;
using FsWeb.Models.ViewModels;
using log4net;

namespace FsWeb.Repository.Connectors.Zabbix.Helpers
{
    public static class ZabbixExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static  FsConnectorInfo ToFsConnectorInfo(this ZabbixConnectorConfiguration config)
        {
            var dbConfig = FsDashboardRepository.FsDbConfig;
            var alertState = AlertState.Unknown;
            if (config.Active)
            {
                if (config.NumberOfRetry >= 30)
                {
                    alertState = AlertState.OffLine;
                }else if (config.NumberOfRetry > 0)
                {
                    alertState = AlertState.Critical;
                }
                else
                {
                    alertState = AlertState.OnLine;
                }
            }
            return new FsConnectorInfo
            {
                ConnectorId = config.ConfigId(),
                ConfigLink = $"/Admin/config/zabbix#/{config.Id}",
                Connector = "zabbix",
                Id = config.Id,
                LastUpdateTime = config.LastUpdateTime.ToLocalTime(),
                Active = config.Active,
                Stopped = (config.Active && config.NumberOfRetry >=30),
                NumberOfRetry = config.NumberOfRetry,
                AlertState = alertState,
                AlertStateColor = (dbConfig.ContainsKey(alertState +"Color")) ? dbConfig[alertState+"Color"] : Color.Gray.HtmlColor(),
                NumberOfDatas = config.NumberOfStatus + config.NumberOfPerformance,
                Message = $"{config.Message}\n" +
                          $"{config.StatusOperationMessage}\n" +
                          $"{config.PerformanceOperationMessage}",
                ExceptionMessage = config.ExceptionMessage
            };
        }

        public static ZabbixConfiguration ToZabbixConfiguration(this ZabbixConnectorConfiguration config)
        {
            if(config.IsNull()) return null; 

            return new ZabbixConfiguration
            {
                Mysql = new MysqlDbSetting
                {
                    Server = config.MysqlServer,
                    Database = config.MysqlDatabase,
                    Port = config.MysqlPort,
                    UserName = config.MysqlUsername,
                    Password = config.MysqlPassword.Decrypt()
                }
            };

        }
    }
}

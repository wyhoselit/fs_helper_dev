using System.Drawing;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Models;
using FSHelper.Icinga.Model;
using log4net;

namespace FsWeb.Repository.Connectors.Icinga.Helpers
{
    public static class IcingaExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static FsConnectorInfo ToFsConnectorInfo(this IcingaConnectorConfiguration config)
        {
            var dbConfig = FsDashboardRepository.FsDbConfig;
            var alertState = AlertState.Unknown;
            if (config.Active)
            {
                if (config.NumberOfRetry >= 30)
                {
                    alertState = AlertState.OffLine;
                }
                else if (config.NumberOfRetry > 0)
                {
                    alertState = AlertState.Critical;
                }
                else
                {
                    alertState = AlertState.OnLine;
                }
            }
            //Logger.Debug($"ToFsConnectorInfo: Icinga {config.ToJsonNullIgnore()}");
            return new FsConnectorInfo
            {
                ConnectorId = config.ConfigId(),
                ConfigLink = $"/Admin/config/icinga#/{config.Id}",
                Connector = "icinga",
                Id = config.Id,
                LastUpdateTime = config.LastUpdateTime.ToLocalTime(),
                Active = config.Active,
                Stopped = (config.Active && config.NumberOfRetry >= 30),
                NumberOfRetry = config.NumberOfRetry,
                AlertState = alertState,
                AlertStateColor =
                    (dbConfig.ContainsKey(alertState + "Color"))
                        ? dbConfig[alertState + "Color"]
                        : Color.Gray.HtmlColor(),
                NumberOfDatas = config.NumberOfStatus + config.NumberOfPerformance,
                Message = $"{config.Message}\n" +
                          $"{config.StatusOperationMessage}\n" +
                          $"{config.PerformanceOperationMessage}",
                ExceptionMessage = config.ExceptionMessage
            };
        }

        public static GeneralConnectorConfiguation ToGeneralConnectorConfiguation(
            this IcingaConnectorConfiguration config)
        {
            var mysqlConfig = new MysqlDbSetting
            {
                Server = config.MysqlServer,
                Port =(config.MysqlPort > 0 )? config.MysqlPort : 3306,
                Database = config.MysqlDatabase,
                UserName = config.MysqlUsername,
                Password = config.MysqlPassword,
                PerformanceFilterPath = config.MysqlPerformanceFilterPath,
                HealthStateFilterPath = config.MysqlHealthStateFilterPath
            };
            return new GeneralConnectorConfiguation
            {
                Id = config.Id,
                Active = config.Active,
                AlertOperationMessage = config.AlertOperationMessage,
                CacheDataMinute = config.CacheDatabaseMinute,
                CacheAlertTime = config.CacheAlertTime,
                CachePerformanceTime = config.CachePerformanceTime,
                CacheStatusTime = config.CacheStatusTime,
                CanConnect = config.CanConnect,
                CollectHealthState = config.CollectHealthState,
                CollectPerformance = config.CollectPerformance,
                LastUpdateTime = config.LastUpdateTime,
                //LastDataTime = 
                NumberOfRetry = config.NumberOfRetry,
                NumberOfStatus = config.NumberOfStatus,
                NumberOfPerformance = config.NumberOfPerformance,
                NumberOfAlert = config.NumberOfAlert,
                StatusOperationMessage = config.StatusOperationMessage,
                LastAlertTime = config.LastAlertTime,
                LastPerformanceTime = config.LastPerformanceTime,
                LastStatusTime = config.LastStatusTime,
                PerformanceOperationMessage = config.PerformanceOperationMessage,
                ExceptionMessage = config.ExceptionMessage
                ,
                Config = mysqlConfig.ToJson(),
                Type = WebAppRepository.IcingaConnectorType
            };
        }

        public static IcingaConnectorConfiguration ToIcingaConnectorConfiguration(
            this GeneralConnectorConfiguation config)
        {
            var mysqlConfig = config.Config.FromJson<MysqlDbSetting>();

            return new IcingaConnectorConfiguration
            {
                Id = config.Id,
                Active = config.Active,
                AlertOperationMessage = config.AlertOperationMessage,
                CacheDatabaseMinute = config.CacheDataMinute,
                CacheAlertTime =
                    config.CacheAlertTime,
                CachePerformanceTime = config.CachePerformanceTime,
                CacheStatusTime = config.CacheStatusTime,
                CanConnect = config.CanConnect,
                CollectHealthState = config.CollectHealthState,
                CollectPerformance = config.CollectPerformance,
                LastUpdateTime = config.LastUpdateTime,
                //LastDataTime = 
                NumberOfRetry = config.NumberOfRetry,
                NumberOfStatus = config.NumberOfStatus,
                NumberOfPerformance = config.NumberOfPerformance,
                NumberOfAlert = config.NumberOfAlert,
                StatusOperationMessage = config.StatusOperationMessage,
                LastAlertTime = config.LastAlertTime,
                LastPerformanceTime = config.LastPerformanceTime,
                LastStatusTime = config.LastStatusTime,
                PerformanceOperationMessage = config.PerformanceOperationMessage,
                ExceptionMessage = config.ExceptionMessage,
                MysqlServer = mysqlConfig.Server,
                MysqlPort = mysqlConfig.Port,
                MysqlDatabase = mysqlConfig.Database,
                MysqlUsername = mysqlConfig.UserName,
                MysqlPassword = mysqlConfig.Password,
                MysqlHealthStateFilterPath = mysqlConfig.HealthStateFilterPath,
                MysqlPerformanceFilterPath = mysqlConfig.PerformanceFilterPath
            };
        }

        public static IcingaConfiguration ToIcingaConfiguration(this IcingaConnectorConfiguration config)
        {
            return new IcingaConfiguration(
                config.MysqlServer,
                config.MysqlPort,
                config.MysqlDatabase,
                config.MysqlUsername,
                config.MysqlPassword.Decrypt()
                );
        }
    }
}
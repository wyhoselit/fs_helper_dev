using Foreshow.Helper;
using FsWeb.Models;
using FSHelper.Icinga.Model;

namespace FsWeb.Repository.Connectors.Icinga.Helpers
{
    public static class IcingaHelpers
    {
        public static GeneralConnectorConfiguation ToGeneralConnectorConfiguation(this IcingaConnectorConfiguration config)
        {
            var mysqlConfig = new MysqlDbSetting
            {
                Server = config.MysqlServer,
                Port = config.MysqlPort,
                Database = config.MysqlDatabase,
                UserName = config.MysqlUsername,
                Password = config.MysqlPassword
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

        public static IcingaConnectorConfiguration ToIcingaConnectorConfiguration(this GeneralConnectorConfiguation config)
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
                MysqlPassword = mysqlConfig.Password
            };
        }
    }
}
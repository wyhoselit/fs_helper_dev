using System.Drawing;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Models;
using FsWeb.Repository.Connectors.Netiq.Helpers;
using FsWeb.Repository.Scom.Helpers;

namespace FsWeb.Repository.FsConnector
{
    public static class FsConnectorExtensions
    {
        public static FsConnectorInfo ToFsConnectorInfo(this NetiqConnectorConfiguration config)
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
            return new FsConnectorInfo
            {
                ConnectorId = config.ConfigId(),
                ConfigLink = $"/Admin/Configuration#/netiqmanage/{config.Id}",
                Connector = "netiq",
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
                NumberOfDatas = config.NumberOfAlert + config.NumberOfStatus + config.NumberOfPerformance,
                Message = config.Message + "\n" +
                          config.StatusOperationMessage + "\n" +
                          config.PerformanceOperationMessage,
                ExceptionMessage = config.ExceptionMessage
            };
        }

        public static FsConnectorInfo ToFsConnectorInfo(this ScomConnectorConfiguration config)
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
            return new FsConnectorInfo
            {
                ConnectorId = config.ConfigId(),
                ConfigLink = $"/Admin/Configuration#/scommanage/{config.Id}",
                Connector = "scom",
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
                NumberOfDatas = config.NumberOfAlert + config.NumberOfStatus + config.NumberOfPerformance,
                Message = config.Message + "\n" +
                          config.StatusOperationMessage + "\n" +
                          config.PerformanceOperationMessage + "\n" +
                          config.AlertOperationMessage,
                ExceptionMessage = config.ExceptionMessage
            };
        }

        public static FsConnectorInfo ToFsConnectorInfo(this NagiosConnectorConfiguration config)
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

            return new FsConnectorInfo
            {
                ConnectorId = config.ConfigId(),
                ConfigLink = $"/Admin/Configuration#/nagiosmanage/{config.Id}",
                Connector = "nagios",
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
                NumberOfDatas = config.NumberOfAlert + config.NumberOfStatus + config.NumberOfPerformance,
                Message = config.Message + "\n" +
                          config.StatusOperationMessage + "\n" +
                          config.PerformanceOperationMessage,
                ExceptionMessage = config.ExceptionMessage
            };
        }
    }
}
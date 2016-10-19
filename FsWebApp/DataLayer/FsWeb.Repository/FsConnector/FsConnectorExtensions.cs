using System;
using FsDashboard.Model.ViewModel;
using FsWeb.Models;
using FsWeb.Repository.Netiq.Helpers;
using FsWeb.Repository.Scom.Helpers;

namespace FsWeb.Repository.FsConnector
{
    public static class FsConnectorExtensions
    {

        public static FsConnectorInfo ToFsConnectorInfo(this NetiqConnectorConfiguration config)
        {
            return new FsConnectorInfo
            {
                ConnectorId = config.ConfigId(),
                Connector = "netiq",
                Id = config.Id,
                LastUpdateTime = config.LastUpdateTime,
                Active = config.Active,
                Stopped = (config.Active && config.NumberOfRetry >= 30),
                NumberOfRetry = config.NumberOfRetry,
                NumberOfDatas = config.NumberOfAlert + config.NumberOfStatus + config.NumberOfPerformance,
                Message = config.Message,
                ExceptionMessage = config.ExceptionMessage

            };
        }

        public static FsConnectorInfo ToFsConnectorInfo(this ScomConnectorConfiguration config)
        {
            return new FsConnectorInfo
            {
                ConnectorId = config.ConfigId(),
                Connector = "scom",
                Id = config.Id,
                LastUpdateTime = config.LastUpdateTime,
                Active = config.Active,
                Stopped = (config.Active && config.NumberOfRetry >= 30),
                NumberOfRetry = config.NumberOfRetry,
                NumberOfDatas = config.NumberOfAlert + config.NumberOfStatus + config.NumberOfPerformance,
                Message = config.Message,
                ExceptionMessage = config.ExceptionMessage

            };
        }

        public static FsConnectorInfo ToFsConnectorInfo(this NagiosConnectorConfiguration config)
        {
            return new FsConnectorInfo
            {
                ConnectorId = config.ConfigId,
                Connector = "nagios",
                Id= config.Id,
                LastUpdateTime = config.LastUpdateTime,
                Active = config.Active,
                Stopped = (config.Active && config.NumberOfRetry >= 30),
                NumberOfRetry = config.NumberOfRetry,
                NumberOfDatas = config.NumberOfAlert + config.NumberOfStatus + config.NumberOfPerformance,
                Message = config.Message,
                ExceptionMessage = config.ExceptionMessage

            };
        }
    }
}
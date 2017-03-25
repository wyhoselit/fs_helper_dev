using System;

namespace FsWeb.Models
{
    #region

    

    #endregion

    public interface IConnectorStatus
    {
        DateTime LastUpdateTime { get; set; }
        int NumberOfStatus { get; set; }
        DateTime LastStatusTime { get; set; }
        DateTime CacheStatusTime { get; set; }
        string StatusOperationMessage { get; set; }
        int NumberOfPerformance { get; set; }
        DateTime LastPerformanceTime { get; set; }
        DateTime CachePerformanceTime { get; set; }
        string PerformanceOperationMessage { get; set; }
        int NumberOfAlert { get; set; }
        DateTime LastAlertTime { get; set; }
        DateTime CacheAlertTime { get; set; }
        string AlertOperationMessage { get; set; }
        int NumberOfRetry { get; set; }
        bool CanConnect { get; set; }
        string Message { get; set; }
        string ExceptionMessage { get; set; }
    }
}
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
        int NumberOfPerformance { get; set; }
        DateTime LastPerformanceTime { get; set; }
        DateTime CachePerformanceTime { get; set; }
        int NumberOfAlert { get; set; }
        DateTime LastAlertTime { get; set; }
        DateTime CacheAlertTime { get; set; }
        int NumberOfRetry { get; set; }
        bool CanConnect { get; set; }
        string Message { get; set; }
        string ExceptionMessage { get; set; }
    }
}
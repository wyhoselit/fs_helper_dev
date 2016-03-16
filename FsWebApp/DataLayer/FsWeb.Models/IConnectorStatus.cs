namespace FsWeb.Models
{
    #region

    using System;

    #endregion

    public interface IConnectorStatus
    {
        DateTime LastUpdateTime { get; set; }

        int NumberOfStatus { get; set; }

        DateTime LastStatusTime { get; set; }

        int NumberOfPerformance { get; set; }

        DateTime LastPerformanceTime { get; set; }

        int NumberOfAlert { get; set; }

        DateTime LastAlertTime { get; set; }

        int NumberOfRetry { get; set; }

        bool CanConnect { get; set; }

        string Message { get; set; }

        string ExceptionMessage { get; set; }
    }
}
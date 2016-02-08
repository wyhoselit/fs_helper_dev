namespace FsWeb.Models
{
    #region

    using System;

    #endregion

    public interface IConnectorStatus
    {
        DateTime LastUpdateTime { get; set; }

        int NumberOfStatus { get; set; }

        int NumberOfPerformance { get; set; }

        int NumberOfRetry { get; set; }

        bool CanConnect { get; set; }
    }
}
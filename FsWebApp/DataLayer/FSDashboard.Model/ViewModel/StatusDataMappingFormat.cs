// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StatusDataMappingFormat.cs" company="">
//   
// </copyright>
// <summary>
//   The status data mapping format.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Model.ViewModel
{
    #region

    using System;

    #endregion

    /// <summary>
    ///     The status data mapping format.
    /// </summary>
    [Serializable]
    public class StatusDataMappingFormat
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="StatusDataMappingFormat" /> class.
        /// </summary>
        public StatusDataMappingFormat()
        {
            this.MappingMode = "ToServer";
            this.RateServer = TimeSpan.FromSeconds(1);
            this.MonitoringServer = "Disabled";
            this.InitialValue = "DataProvider";
            this.RateDataProvider = TimeSpan.FromSeconds(1);
            this.MonitoringDataProvider = "Reporting";
        }

        /// <summary>
        ///     Gets or sets the mapping mode.
        /// </summary>
        public string MappingMode { get; set; }

        /// <summary>
        ///     Gets or sets the initial value.
        /// </summary>
        public string InitialValue { get; set; }

        /// <summary>
        ///     Gets or sets the monitoring server.
        /// </summary>
        public string MonitoringServer { get; set; }

        /// <summary>
        ///     Gets or sets the rate server.
        /// </summary>
        public TimeSpan RateServer { get; set; }

        /// <summary>
        ///     Gets or sets the server item browse path.
        /// </summary>
        public string ServerItemBrowsePath { get; set; }

        /// <summary>
        ///     Gets or sets the monitoring data provider.
        /// </summary>
        public string MonitoringDataProvider { get; set; }

        /// <summary>
        ///     Gets or sets the rate data provider.
        /// </summary>
        public TimeSpan RateDataProvider { get; set; }

        /// <summary>
        ///     Gets or sets the data provider browse path.
        /// </summary>
        public string DataProviderBrowsePath { get; set; }
    }
}
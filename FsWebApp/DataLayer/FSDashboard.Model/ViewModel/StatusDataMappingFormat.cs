// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StatusDataMappingFormat.cs" company="">
//   
// </copyright>
// <summary>
//   The status data mapping format.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;

namespace FsDashboard.Model.ViewModel
{
    #region

    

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
            MappingMode = "ToServer";
            RateServer = TimeSpan.FromSeconds(1);
            MonitoringServer = "Disabled";
            InitialValue = "DataProvider";
            RateDataProvider = TimeSpan.FromSeconds(1);
            MonitoringDataProvider = "Reporting";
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
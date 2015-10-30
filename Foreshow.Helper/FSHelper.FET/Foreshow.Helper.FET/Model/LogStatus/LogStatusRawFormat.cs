// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogStatusRawFormat.cs" company="">
//   
// </copyright>
// <summary>
//   The log status raw format.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    /// <summary>
    /// The log status raw format.
    /// </summary>
    public class LogStatusRawFormat
    {
        // Log_Type,Network_Type,Host_name,ID,Description_1,Start_Time,End_Time,Description_2,Status
        /// <summary>
        /// Gets or sets the log type.
        /// </summary>
        public string LogType { get; set; }

        /// <summary>
        /// Gets or sets the network type.
        /// </summary>
        public string NetworkType { get; set; }

        /// <summary>
        /// Gets or sets the host name.
        /// </summary>
        public string HostName { get; set; }

        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the start time.
        /// </summary>
        public string StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time.
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// Gets or sets the description 2.
        /// </summary>
        public string Description2 { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        public string Status { get; set; }
    }
}
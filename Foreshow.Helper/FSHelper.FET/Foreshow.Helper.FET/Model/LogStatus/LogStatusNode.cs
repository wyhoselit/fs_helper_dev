// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogStatusNode.cs" company="">
//   
// </copyright>
// <summary>
//   The log status node.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;

    using Foreshow.Helper.Model;

    #endregion

    /// <summary>
    /// The log status node.
    /// </summary>
    [Serializable]
    public class LogStatusNode
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        [Key]
        public string Id { get; set; }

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
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the start time.
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time.
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// Gets the date range.
        /// </summary>
        public virtual DateRange DateRange
        {
            get
            {
                var dateRange = new DateRange(StartTime, EndTime);
                return dateRange;
            }
        }

        /// <summary>
        /// Gets or sets the description 2.
        /// </summary>
        public string Description2 { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Gets the information.
        /// </summary>
        public virtual string Information
        {
            get
            {
                var info = string.Empty.Add(
                    "Id: {0} LogType: {1}\n".FormatString(Id, LogType), 
                    " ===  ===  ===  ===  ===  ===  ===  === ", 
                    "\n\tDateRange: {0}\n".FormatString(DateRange.ToTimeRange()), 
                    "\tNetworkType: {0}\n".FormatString(NetworkType), 
                    "\tHostName: {0}\n".FormatString(HostName), 
                    "\tDescription: {0}\n".FormatString(Description), 
                    "\tDescription2: {0}\n".FormatString(Description2), 
                    "\tStatus: {0}\n".FormatString(Status), 
                    " ===  ===  ===  ===  ===  ===  ===  === ");
                return info;
            }
        }

        /// <summary>
        /// The to string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}
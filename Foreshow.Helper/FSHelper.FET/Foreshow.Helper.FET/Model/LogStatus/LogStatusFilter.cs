// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogStatusFilter.cs" company="">
//   
// </copyright>
// <summary>
//   The log status filter.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System;
    using System.Collections.Generic;

    using Foreshow.Helper.Model;

    #endregion

    /// <summary>
    /// The log status filter.
    /// </summary>
    public class LogStatusFilter
    {
        /// <summary>
        /// The _split by.
        /// </summary>
        private string _splitBy = " ";

        /// <summary>
        /// Initializes a new instance of the <see cref="LogStatusFilter"/> class.
        /// </summary>
        public LogStatusFilter()
        {
            Ids = new List<string>();
            HostNames = new List<string>();
            LogTypes = new List<string>();
            Description2s = new List<string>();
        }

        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the ids.
        /// </summary>
        public List<string> Ids { get; set; }

        /// <summary>
        /// Gets or sets the log type.
        /// </summary>
        public string LogType { get; set; }

        /// <summary>
        /// Gets or sets the log types.
        /// </summary>
        public List<string> LogTypes { get; set; }

        /// <summary>
        /// Gets or sets the network type.
        /// </summary>
        public string NetworkType { get; set; }

        /// <summary>
        /// Gets or sets the host name.
        /// </summary>
        public string HostName { get; set; }

        /// <summary>
        /// Gets or sets the host names.
        /// </summary>
        public List<string> HostNames { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the start time.
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// Gets or sets the end time.
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// Gets or sets the description 2.
        /// </summary>
        public string Description2 { get; set; }

        /// <summary>
        /// Gets or sets the description 2 s.
        /// </summary>
        public List<string> Description2s { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the retrieval date time.
        /// </summary>
        public DateTime? RetrievalDateTime { get; set; }

        /// <summary>
        /// Gets or sets the split by.
        /// </summary>
        public string SplitBy
        {
            get
            {
                return _splitBy;
            }

            set
            {
                _splitBy = value;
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
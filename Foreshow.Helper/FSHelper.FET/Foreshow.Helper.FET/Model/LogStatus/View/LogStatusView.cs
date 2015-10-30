// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogStatusView.cs" company="">
//   
// </copyright>
// <summary>
//   The log status group view.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

// ReSharper disable once CheckNamespace

namespace Foreshow.Helper.FET.Model
{
    #region

    using System.Collections.Generic;

    #endregion

    /// <summary>
    /// The log status group view.
    /// </summary>
    public class LogStatusGroupView
    {
        /// <summary>
        /// Gets or sets the log type.
        /// </summary>
        public string LogType { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the description 2.
        /// </summary>
        public string Description2 { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the hostnames.
        /// </summary>
        public List<string> Hostnames { get; set; }

        /// <summary>
        /// Gets or sets the log status nodes.
        /// </summary>
        public LogStatusNodes LogStatusNodes { get; set; }

        /// <summary>
        /// Gets the information.
        /// </summary>
        public virtual string Information
        {
            get
            {
                return string.Empty.Add(
                    "LogType: {0} Status:{1} Description2: {2}".FormatString(LogType, Status, Description2), 
                    "Count: " + Count, 
                    "Hostnames: " + Hostnames.Join(), 
                    "LogStatusNodes: \n" + LogStatusNodes.Information);
            }
        }
    }
}
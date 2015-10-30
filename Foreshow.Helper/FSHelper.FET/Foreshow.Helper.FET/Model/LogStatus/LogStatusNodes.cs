// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogStatusNodes.cs" company="">
//   
// </copyright>
// <summary>
//   The log status nodes.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper.Model;

    #endregion

    /// <summary>
    /// The log status nodes.
    /// </summary>
    [Serializable]
    public class LogStatusNodes : List<LogStatusNode>
    {
        /// <summary>
        /// Gets the date range.
        /// </summary>
        public virtual DateRange DateRange
        {
            get
            {
                return new DateRange(this.Min(s => s.StartTime), this.Max(s => s.StartTime));
            }
        }

        /// <summary>
        /// Gets the information.
        /// </summary>
        public string Information
        {
            get
            {
                var timeRange = DateRange.ToTimeRange();
                return "Number of LogStatusNode: {0}\n Collection Period: {1}".FormatString(Count, timeRange);
            }
        }
    }
}
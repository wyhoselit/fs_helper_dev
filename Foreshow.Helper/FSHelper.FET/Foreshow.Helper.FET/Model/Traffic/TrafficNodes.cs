// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficNodes.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic nodes.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper.FET.Helpers;
    using Foreshow.Helper.Model;

    using Itenso.TimePeriod;

    #endregion

    /// <summary>
    /// The traffic nodes.
    /// </summary>
    [Serializable]
    public class TrafficNodes : List<TrafficNode>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TrafficNodes"/> class.
        /// </summary>
        public TrafficNodes()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TrafficNodes"/> class.
        /// </summary>
        /// <param name="nodes">
        /// The nodes.
        /// </param>
        public TrafficNodes(params TrafficNode[] nodes)
        {
            // http://programmers.stackexchange.com/questions/266672/is-it-good-practice-to-inherit-from-generic-types
            AddRange(nodes);
        }

        /// <summary>
        /// Gets the information.
        /// </summary>
        public virtual string Information
        {
            get
            {
                try
                {
                    var timeRange = new TimeRange { Start = this.Min(s => s.Time), End = this.Max(s => s.Time) };
                    return "Number of TrafficNodes: {0}\n Collection Period: {1}".FormatString(Count, timeRange);
                }
                catch (Exception exp)
                {
                    return "Exception Message: {0}".FormatString(exp.Message);
                }
            }
        }

        /// <summary>
        /// Gets the date range.
        /// </summary>
        public virtual DateRange DateRange
        {
            get
            {
                return new DateRange(this.Min(s => s.Time), this.Max(s => s.Time));
            }
        }

        /// <summary>
        /// Gets the summary analysis.
        /// </summary>
        public virtual SummaryAnalysis SummaryAnalysis
        {
            get
            {
                return this.GetSummaryAnalysis();
            }
        }
    }
}
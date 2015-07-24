#region

using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.Model;
using Itenso.TimePeriod;

#endregion

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class TrafficNodes : List<TrafficNode>
    {
        public TrafficNodes()
        {
        }

        public TrafficNodes(params TrafficNode[] nodes)
        {
            //http://programmers.stackexchange.com/questions/266672/is-it-good-practice-to-inherit-from-generic-types
            AddRange(nodes);
        }

        public virtual string Information
        {
            get
            {
                try
                {
                    var timeRange = new TimeRange {Start = this.Min(s => s.Time), End = this.Max(s => s.Time)};
                    return "Number of TrafficNodes: {0}\n Collection Period: {1}"
                        .FormatString(
                            Count,
                            timeRange
                        );
                }
                catch (Exception exp)
                {
                    return "Exception Message: {0}".FormatString(exp.Message);
                }
            }
        }

        public virtual DateRange DateRange
        {
            get { return new DateRange(this.Min(s => s.Time), this.Max(s => s.Time)); }
        }

        public virtual SummaryAnalysis SummaryAnalysis
        {
            get { return this.GetSummaryAnalysis(); }
        }
    }
}
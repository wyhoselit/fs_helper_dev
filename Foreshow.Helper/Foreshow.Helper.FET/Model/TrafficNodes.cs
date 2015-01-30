using System;
using System.Collections.Generic;
using System.Linq;
using Itenso.TimePeriod;

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class TrafficNodes : List<TrafficNode>
    {
        public string Summary
        {
            get
            {
                var timeRange = new TimeRange();
                timeRange.Start = this.Min(s => s.Time);
                timeRange.End = this.Max(s => s.Time);
                return "Number of TrafficNodes: {0}\n Collection Period: {1}"
                    .FormatString(
                        this.Count,
                        timeRange
                    );

            }
        }
    }
}
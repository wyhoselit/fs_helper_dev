using System;
using System.Collections.Generic;
using System.Linq;
using Itenso.TimePeriod;

namespace Foreshow.Helper.FET.Model.Traffic
{
    [Serializable]
    public class TrafficNodes : List<TrafficNode>
    {
        public string Infomation
        {
            get
            {
                var timeRange = new TimeRange {Start = this.Min(s => s.Time), End = this.Max(s => s.Time)};
                return "Number of TrafficNodes: {0}\n Collection Period: {1}"
                    .FormatString(
                        Count,
                        timeRange
                    );
            }
        }
    }
}
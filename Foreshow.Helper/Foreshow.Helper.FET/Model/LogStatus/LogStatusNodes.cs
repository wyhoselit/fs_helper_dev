#region

using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper.Model;
using Itenso.TimePeriod;

#endregion

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class LogStatusNodes : List<LogStatusNode>
    {
        public virtual DateRange DateRange
        {
            get { return new DateRange(this.Min(s => s.StartTime), this.Max(s => s.StartTime)); }
        }

        public string Information
        {
            get
            {
                var timeRange = DateRange.ToTimeRange();
                return "Number of LogStatusNode: {0}\n Collection Period: {1}"
                    .FormatString(
                        Count,
                        timeRange
                    );
            }
        }
    }
}
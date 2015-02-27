using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Model;
using Itenso.TimePeriod;

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class LogStatusNodes : List<LogStatusNode>
    {
        public virtual DateRange DateRange
        {
            get
            {
                return new DateRange(this.Min(s => s.StartTime), this.Max(s => s.StartTime));
            }
        }

        public string Information
        {
            get
            {
                var timeRange = new TimeRange { Start = this.Min(s => s.StartTime), End = this.Max(s => s.StartTime) };
                return "Number of LogStatusNode: {0}\n Collection Period: {1}"
                    .FormatString(
                        Count,
                        timeRange
                    );
            }
        }
    }
}

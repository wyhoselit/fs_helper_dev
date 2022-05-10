using System.Collections.Generic;
using FSPSHelper.Helper;

namespace FoglightHelper.Model
{
    public class FoglightMetricData : FoglightItemHostGroup
    {
        public FoglightMetricData()
            : this(new FoglightItemHostGroup())
        {
        }

        public FoglightMetricData(FoglightItemHostGroup item)
        {
            //20 09 26
            this.CopyPropertiesFrom(item);
        }

        public FoglightMetricData(FoglightItemHostGroupCache item)
        {
            //21'01-11
            this.CopyPropertiesFrom(item);
        }

        public string Metric { get; set; }
        public MetricValue AggregateValues { get; set; }
        public MetricValue LastValues { get; set; }
        public List<MetricValue> LastNValues { get; set; } = new List<MetricValue>();
        public List<MetricValue> RawValues { get; set; } = new List<MetricValue>();
    }
}
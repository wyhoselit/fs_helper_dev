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
            //Id = item.Id;
            //Name = item.Name;
            //Type = item.Type;
            //HostId = item.HostId;
            //Host = item.Host;
            //HostType = item.HostType;
            //DetailId = item.DetailId;
            //DetailName = item.DetailName;
            //DetailType = item.DetailType;
            //AlarmTotalCount = item.AlarmTotalCount;
            //AlarmFatalCount = item.AlarmFatalCount;
            //AlarmCriticalCount = item.AlarmCriticalCount;
            //AlarmWarningCount = item.AlarmWarningCount;
            //AlarmAggregateFatalCount = item.AlarmAggregateFatalCount;
            //AlarmAggregateTotalCount = item.AlarmAggregateTotalCount;
            //AlarmAggregateCriticalCount = item.AlarmAggregateCriticalCount;
            //AlarmAggregateWarningCount = item.AlarmAggregateWarningCount;
            //Groups = item.Groups;
        }
        public string Metric { get; set; }
        public MetricValue AggregateValues { get; set; }
        public MetricValue LastValues { get; set; }
        public List<MetricValue> LastNValues { get; set; } = new List<MetricValue>();
        public List<MetricValue> RawValues { get; set; } = new List<MetricValue>();
    }
}
namespace Foreshow.Helper.FET.Model
{
    public class TrafficLogRawFormat
    {
        //group,id,time,
        //"raw(AP~Generic~Interface~Inbound Broadcast (pps))","raw(AP~Generic~Interface~Outbound Broadcast (pps))",
        //"raw(AP~Generic~Universal~Errors~Inbound Errors (PDUs))","raw(AP~Generic~Universal~Errors~Outbound Errors (PDUs))",
        //"raw(AP~Generic~Universal~Throughput~Inbound Throughput (bps))",
        //"raw(AP~Generic~Universal~Throughput~Outbound Throughput (bps))",
        //avg(AP~Generic~Universal~FET~Specific~Juniper_UTIL_CPU)	avg(AP~Generic~Universal~FET~Specific~Juniper_UTIL_MEM)	avg(AP~Generic~Universal~FET~Specific~Juniper_FLOWS_CURRENT)
        //resource[DisplaySpeed]/resource[AP_ifSpeed],resource[AP_ifStatus],resource[AP_ifType],
        //resource[sysName],resource[AP.ifName],resourceName,resourceLabel

        public string Group { get; set; }

        public string Id { get; set; }

        public string Time { get; set; }

        public string CpuLoading { get; set; }
        public string MemoryLoading { get; set; }

        public string InterfaceInboundPPS { get; set; }

        public string InterfaceOutboundPPS { get; set; }

        public string UniversalInboundErrorPDU { get; set; }

        public string UniversalOutboundErrorPDU { get; set; }

        public string UniversalThroughputInboundBPS { get; set; }

        public string UniversalThroughputOutboundBPS { get; set; }

        public string JuniperUtilAvgCpu { get; set; }

        public string JuniperUtilAvgMem { get; set; }

        public string JuniperFlowsAvgCurrent { get; set; }

        public string ResourceDisplaySpeed { get; set; }

        public string ResourceAPIfStatus { get; set; }

        public string ResourceAPIfType { get; set; }

        public string ResourceSysName { get; set; }

        public string ResourceAPIfName { get; set; }

        public string ResourceName { get; set; }

        public string ResourceLabel { get; set; }

        public override string ToString()
        {
            return this.ToJson();
        }
    }
}
#region

using System;

#endregion

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class TrafficNode : TrafficNodeInfo
    {
        private DateTime _retrievalDateTime = DateTime.Now;

        public DateTime Time { get; set; }

        public double? CpuLoading { get; set; }
        public double? MemoryLoading { get; set; }


        public double? InterfaceInboundPPS { get; set; }

        public double? InterfaceOutboundPPS { get; set; }

        public double? UniversalInboundErrorPDU { get; set; }

        public double? UniversalOutboundErrorPDU { get; set; }

        public double? UniversalThroughputInboundBPS { get; set; }

        public double? UniversalThroughputOutboundBPS { get; set; }

        public double? JuniperUtilAvgCpu { get; set; }

        public double? JuniperUtilAvgMem { get; set; }

        public double? JuniperFlowsAvgCurrent { get; set; }

        public DateTime RetrievalDateTime
        {
            get { return _retrievalDateTime; }
            set { _retrievalDateTime = value; }
        }

        public bool ReadyToDelete { get; set; }

        //public virtual List<TrafficNodeData> TrafficNodeDatas { get; set; }

        public virtual string Information
        {
            get
            {
                var info = NodeInfo.Add(
                    "\tTime: {0}".FormatString(Time.ToString("yyy-MM-dd HH:mm:ss")),
                    "\t CPU/MEM: {0}/{1}".FormatString(CpuLoading, MemoryLoading),
                    "\tResource AP If Status: {0}".FormatString(ResourceAPIfStatus),
                    "\tInterfaceIn/OutPPS: {0}/{1}".FormatString(InterfaceInboundPPS, InterfaceOutboundPPS),
                    "\tUniversalIn/OutboundErrorPDU: {0}/{1}".FormatString(UniversalInboundErrorPDU,
                        UniversalOutboundErrorPDU),
                    "\tUniversalThroughputIn/OutboundBPS: {0}/{1}".FormatString(UniversalThroughputInboundBPS,
                        UniversalThroughputOutboundBPS),
                    "\t Juniper Util Avg Cpu/MEM: {0}/{1}".FormatString(JuniperUtilAvgCpu,
                        JuniperUtilAvgMem),
                    "\t Juniper Flow Current Avg: {0}".FormatString(JuniperFlowsAvgCurrent),
                    " ===  ===  ===  ===  ===  ===  ===  === "
                    );
                return info;
            }
        }
    }
}
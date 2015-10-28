#region

using System;
using System.ComponentModel.DataAnnotations;

#endregion

namespace Foreshow.Helper.FET.Model
{
    public class TrafficNodeData
    {
        [Key]
        public string NetworkNodeId { get; set; }

        public string GroupId { get; set; }

        public DateTime Time { get; set; }

        public string ResourceAPIfStatus { get; set; }

        public double CpuLoading { get; set; }
        public double MemoryLoading { get; set; }

        public double InterfaceInboundPPS { get; set; }

        public double InterfaceOutboundPPS { get; set; }

        public double UniversalInboundErrorPDU { get; set; }

        public double UniversalOutboundErrorPDU { get; set; }

        public double UniversalThroughputInboundBPS { get; set; }

        public double UniversalThroughputOutboundBPS { get; set; }
        public double JuniperUtilAvgCpu { get; set; }

        public double JuniperUtilAvgMem { get; set; }

        public double JuniperFlowsAvgCurrent { get; set; }
    }
}
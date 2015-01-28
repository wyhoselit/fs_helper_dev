using System;

namespace Foreshow.Helper.FET.Model
{
    public class TrafficFilter
    {
        public string NetworkNodeId { get; set; }

        public string Group { get; set; }

        public string GroupId { get; set; }

        public double? ResourceAPIfSpeed { get; set; }

        public string ResourceAPIfStatus { get; set; }

        public string ResourceAPIfType { get; set; }

        public string ResourceSysName { get; set; }

        public string ResourceAPIfName { get; set; }

        public string ResourceName { get; set; }

        public string ResourceLabel { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public double? InterfaceInboundPPS { get; set; }

        public double? InterfaceOutboundPPS { get; set; }

        public double? UniversalInboundErrorPDU { get; set; }

        public double? UniversalOutboundErrorPDU { get; set; }

        public double? UniversalThroughputInboundBPS { get; set; }

        public double? UniversalThroughputOutboundBPS { get; set; }

        public DateTime? RetrievalDateTime { get; set; }
    }
}
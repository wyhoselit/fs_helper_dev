using System;
using System.ComponentModel.DataAnnotations;

namespace Foreshow.Helper.FET.Model
{
    public class NetworkNodeData
    {
        [Key]
        public string NetworkNodeId { get; set; }

        public DateTime Time { get; set; }

        public double InterfaceInboundPPS { get; set; }

        public double InterfaceOutboundPPS { get; set; }

        public double UniversalInboundErrorPDU { get; set; }

        public double UniversalOutboundErrorPDU { get; set; }

        public double UniversalThroughputInboundBPS { get; set; }

        public double UniversalThroughputOutboundBPS { get; set; }
    }
}
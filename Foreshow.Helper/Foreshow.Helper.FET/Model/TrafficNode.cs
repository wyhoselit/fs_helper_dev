using System;
using System.ComponentModel.DataAnnotations;

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class TrafficNode : TrafficNodeInfo
    {
        private DateTime _retrievalDateTime = DateTime.Now;
        public DateTime Time { get; set; }

        public double? InterfaceInboundPPS { get; set; }

        public double? InterfaceOutboundPPS { get; set; }

        public double? UniversalInboundErrorPDU { get; set; }

        public double? UniversalOutboundErrorPDU { get; set; }

        public double? UniversalThroughputInboundBPS { get; set; }

        public double? UniversalThroughputOutboundBPS { get; set; }

        public DateTime RetrievalDateTime {
            get
            {
                return _retrievalDateTime;
            }
            set { _retrievalDateTime = value; }
        }

        public bool ReadyToDelete { get; set; }

        //public virtual List<TrafficNodeData> TrafficNodeDatas { get; set; }
    }
}
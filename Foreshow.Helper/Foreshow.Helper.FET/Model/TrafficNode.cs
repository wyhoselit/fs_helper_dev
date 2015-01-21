using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Foreshow.Helper.FET.Model
{
    public class TrafficNode
    {
        private DateTime _retrievalDateTime = DateTime.Now;
        [Key]
        public string NetworkNodeId { get; set; }

        public string Group { get; set; }

        public string GroupId
        {
            get
            {
                return this.Group.GetFileName("~");
            }
        }

        public string GroupLabel
        {
            get
            {
                return this.Group.GetFileName("~").Left(5);
            }
        }

        public double ResourceAPIfSpeed { get; set; }

        public string ResourceAPIfStatus { get; set; }

        public string ResourceAPIfType { get; set; }

        public string ResourceSysName { get; set; }

        public string ResourceAPIfName { get; set; }

        public string ResourceName { get; set; }

        public string ResourceLabel { get; set; }

        public DateTime Time { get; set; }

        public double InterfaceInboundPPS { get; set; }

        public double InterfaceOutboundPPS { get; set; }

        public double UniversalInboundErrorPDU { get; set; }

        public double UniversalOutboundErrorPDU { get; set; }

        public double UniversalThroughputInboundBPS { get; set; }

        public double UniversalThroughputOutboundBPS { get; set; }

        public DateTime RetrievalDateTime {
            get
            {
                return _retrievalDateTime;
            }
            set { _retrievalDateTime = value; }
        }

        public bool ReadyToDelete { get; set; }

        public virtual List<TrafficNodeData> TrafficNodeDatas { get; set; }
    }
}
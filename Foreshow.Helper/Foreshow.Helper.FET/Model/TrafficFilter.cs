using System;
using System.Collections.Generic;
using System.Linq;

namespace Foreshow.Helper.FET.Model
{
    public class TrafficFilter
    {
        private string _groupId = String.Empty;
        private string _networkNodeId = String.Empty;
        private List<string> _groupIds = new List<string>(); 
        private List<string> _networkNodeIds = new List<string>();
        private string _splitBy = ",";

        public string NetworkNodeId { get; set; }

        public List<string> NetworkNodeIds
        {
            get
            {
                return _networkNodeIds;
            }
            set { _networkNodeIds = value; }
        }  


        public string Group { get; set; }

        public string GroupId { get; set; }

        public List<string> GroupIds
        {
            get
            {    
                return _groupIds;
            }
            set { _groupIds = value; }
        }  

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

        public string SplitBy {
            get { return _splitBy; }
            set { _splitBy = value; }
        }
    }
}
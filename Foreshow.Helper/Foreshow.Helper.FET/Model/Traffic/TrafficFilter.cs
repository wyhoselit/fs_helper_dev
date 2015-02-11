using System;
using System.Collections.Generic;
using Foreshow.Helper.Model;

namespace Foreshow.Helper.FET.Model
{
    public class TrafficFilter
    {
        private string _groupId = String.Empty;
        private string _networkNodeId = String.Empty;
        private List<string> _groupIds = new List<string>(); 
        private List<string> _networkNodeIds = new List<string>();
        private string _splitBy = " ";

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

        public DoubleRange ResourceAPIfSpeed { get; set; }

        public string ResourceAPIfStatus { get; set; }

        public string ResourceAPIfType { get; set; }

        public string ResourceSysName { get; set; }

        public string ResourceAPIfName { get; set; }

        public string ResourceName { get; set; }

        public string ResourceLabel { get; set; }

        public DateRange TimeRange { get; set; }

        public DoubleRange InterfaceInboundPPS { get; set; }

        public DoubleRange InterfaceOutboundPPS { get; set; }

        public DoubleRange UniversalInboundErrorPDU { get; set; }

        public DoubleRange UniversalOutboundErrorPDU { get; set; }

        public DoubleRange UniversalThroughputInboundBPS { get; set; }

        public DoubleRange UniversalThroughputOutboundBPS { get; set; }

        public DateRange RetrievalDateTime { get; set; }

        public string SplitBy {
            get { return _splitBy; }
            set { _splitBy = value; }
        }
    }
}
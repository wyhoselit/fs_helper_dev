using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Foreshow.Helper.FET.Model
{
    public class TrafficGroupView
    {
        private List<string> _networkNoteList = new List<string>(); 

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
        public double InterfaceInboundPPS { get; set; }

        public double InterfaceOutboundPPS { get; set; }

        public double UniversalInboundErrorPDU { get; set; }

        public double UniversalOutboundErrorPDU { get; set; }

        public double UniversalThroughputInboundBPS { get; set; }

        public double UniversalThroughputOutboundBPS { get; set; }


        public List<string> NetworkNodeList
        {
            get { return _networkNoteList; }
            set { _networkNoteList = value;  }
        }
    }
}

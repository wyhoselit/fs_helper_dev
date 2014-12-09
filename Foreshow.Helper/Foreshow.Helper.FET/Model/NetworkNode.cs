using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Foreshow.Helper.FET.Model
{
    public class NetworkNode
    {
        public string NetworkNodeId { get; set; }

        public string Group { get; set; }

        public double ResourceAPIfSpeed { get; set; }

        public string ResourceAPIfStatus { get; set; }

        public string ResourceAPIfType { get; set; }

        public string ResourceSysName { get; set; }

        public string ResourceAPIfName { get; set; }

        public string ResourceName { get; set; }

        public string ResourceLabel { get; set; }

        public virtual List<NetworkNodeData> NetworkNodeDatas { get; set; }
    }
}

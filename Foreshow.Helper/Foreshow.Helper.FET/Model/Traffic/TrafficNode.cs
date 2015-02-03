using System;

namespace Foreshow.Helper.FET.Model.Traffic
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

        public DateTime RetrievalDateTime
        {
            get { return _retrievalDateTime; }
            set { _retrievalDateTime = value; }
        }

        public bool ReadyToDelete { get; set; }

        //public virtual List<TrafficNodeData> TrafficNodeDatas { get; set; }

        public string Information
        {
            get
            {
                var info = "";
                
                info = info.Add(
                            "GroupId: {0} \n NodeId: {1}\n".FormatString(GroupId, NetworkNodeId),
                            "Group: {0}\n".FormatString(Group),
                            "=".Repeat(80),
                            "\tTime: {0}\n".FormatString(Time.ToString("yyy-MM-dd HH:mm:ss")),
                            "\tResource AP If Status: {0}\n".FormatString(ResourceAPIfStatus),
                            "\tInterfaceIn/OutPPS: {0}/{1}\n".FormatString(InterfaceInboundPPS, InterfaceOutboundPPS),
                            "\tUniversalIn/OutboundErrorPDU: {0}/{1}\n".FormatString(UniversalInboundErrorPDU,
                    UniversalOutboundErrorPDU),
                    "\tUniversalThroughputIn/OutboundBPS: {0}/{1}\n".FormatString(UniversalThroughputInboundBPS,
                    UniversalThroughputOutboundBPS),
                    "=".Repeat(80)
                    );
                return info;
            }
        }
    }
}
using System.Collections.Generic;
using System.Linq;

namespace Foreshow.Helper.CSVHelper.Test.Helper
{
    public static class NetworkDataExtensions
    {
        public static NetworkNode ToNetworkNode(this NetworkDataFormat obj)
        {
            var networkNode = new NetworkNode()
            {
                NetworkNodeId = obj.Id,
                Group = obj.Group,
                ResourceAPIfName = obj.ResourceAPIfName,
                ResourceAPIfSpeed = obj.ResourceAPIfSpeed,
                ResourceAPIfStatus = obj.ResourceAPIfStatus,
                ResourceAPIfType = obj.ResourceAPIfType,
                ResourceLabel = obj.ResourceLabel,
                ResourceName = obj.ResourceName,
                ResourceSysName = obj.ResourceSysName
                
            };

            return networkNode;
        }

        public static NetworkNodeData ToNetworkNodeData(this NetworkDataFormat obj)
        {
            var nodeData = new NetworkNodeData()
            {
                NetworkNodeId = obj.Id,
                Time = obj.Time,
                InterfaceInboundPPS = obj.InterfaceInboundPPS,
                InterfaceOutboundPPS = obj.InterfaceOutboundPPS,
                UniversalInboundErrorPDU = obj.UniversalInboundErrorPDU,
                UniversalOutboundErrorPDU = obj.UniversalOutboundErrorPDU,
                UniversalThroughputInboundBPS = obj.UniversalThroughputInboundBPS,
                UniversalThroughputOutboundBPS = obj.UniversalThroughputOutboundBPS
            };
            return nodeData;

        }

        public static List<NetworkNode> ToNetworkNodes(this List<NetworkDataFormat> rawDatas)
        {
            return rawDatas.Select(raw => raw.ToNetworkNode()).ToList();
        }

        public static List<NetworkNodeData> ToNetworkNodeDatas(this List<NetworkDataFormat> rawDatas)
        {
            return rawDatas.Select(raw => raw.ToNetworkNodeData()).ToList();
        }
    }
}
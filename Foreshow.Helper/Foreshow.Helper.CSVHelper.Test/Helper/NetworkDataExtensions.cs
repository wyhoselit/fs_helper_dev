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
    }
}
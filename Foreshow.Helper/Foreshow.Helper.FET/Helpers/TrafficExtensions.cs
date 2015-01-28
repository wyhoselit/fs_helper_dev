using Foreshow.Helper.FET.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Foreshow.Helper.FET.Helpers
{
    public static class TrafficExtensions
    {
        public static List<TrafficNode> Filter(this List<TrafficNode> nodeList, TrafficFilter filter)
        {
            return nodeList
                .Where(n =>
                     (filter.NetworkNodeId.IsEmpty() || (n.NetworkNodeId ?? string.Empty).ToLower().Contains((filter.NetworkNodeId ?? string.Empty).ToLower())) &&
                    (filter.Group.IsEmpty() || (n.Group ?? string.Empty).ToLower().Contains((filter.Group ?? string.Empty).ToLower())) &&
                    (filter.GroupId.IsEmpty() || (n.GroupId ?? string.Empty).ToLower().Contains((filter.GroupId ?? string.Empty).ToLower())) &&
                    (filter.ResourceAPIfSpeed.IsNull() || (n.ResourceAPIfSpeed >= filter.ResourceAPIfSpeed)) &&
                    (filter.ResourceAPIfStatus.IsEmpty() || (n.ResourceAPIfStatus ?? string.Empty).ToLower().Contains((filter.ResourceAPIfStatus ?? string.Empty).ToLower())) &&
                    (filter.ResourceAPIfType.IsEmpty() || (n.ResourceAPIfType ?? string.Empty).ToLower().Contains((filter.ResourceAPIfType ?? string.Empty).ToLower())) &&
                    (filter.ResourceSysName.IsEmpty() || (n.ResourceSysName ?? string.Empty).ToLower().Contains((filter.ResourceSysName ?? string.Empty).ToLower())) &&
                    (filter.ResourceAPIfName.IsEmpty() || (n.ResourceAPIfName ?? string.Empty).ToLower().Contains((filter.ResourceAPIfName ?? string.Empty).ToLower())) &&
                    (filter.ResourceName.IsEmpty() || (n.ResourceName ?? string.Empty).ToLower().Contains((filter.ResourceName ?? string.Empty).ToLower())) &&
                    (filter.ResourceLabel.IsEmpty() || (n.ResourceLabel ?? string.Empty).ToLower().Contains((filter.ResourceLabel ?? string.Empty).ToLower())) &&
                    (filter.StartTime.IsNull() || (n.Time >= filter.StartTime)) &&
                    (filter.EndTime.IsNull() || (n.Time <= filter.EndTime)) &&
                    (filter.InterfaceInboundPPS.IsNull() || (n.InterfaceInboundPPS >= filter.InterfaceInboundPPS)) &&
                    (filter.InterfaceOutboundPPS.IsNull() || (n.InterfaceOutboundPPS >= filter.InterfaceOutboundPPS)) &&
                    (filter.UniversalInboundErrorPDU.IsNull() || (n.UniversalInboundErrorPDU >= filter.UniversalInboundErrorPDU)) &&
                    (filter.UniversalOutboundErrorPDU.IsNull() || (n.UniversalOutboundErrorPDU >= filter.UniversalOutboundErrorPDU)) &&
                    (filter.UniversalThroughputInboundBPS.IsNull() || (n.UniversalThroughputInboundBPS >= filter.UniversalThroughputInboundBPS)) &&
                    (filter.UniversalThroughputOutboundBPS.IsNull() || (n.UniversalThroughputOutboundBPS >= filter.UniversalThroughputOutboundBPS))

                    ).ToList();
        }

        public static TrafficNode ToTrafficNode(this TrafficLogRawFormat rawFormat)
        {
            return new TrafficNode()
            {
                NetworkNodeId = rawFormat.Id,
                Group = rawFormat.Group,
                ResourceAPIfName = rawFormat.ResourceAPIfName,
                ResourceAPIfSpeed = rawFormat.ResourceAPIfSpeed.TryGetDouble(),
                ResourceAPIfStatus = rawFormat.ResourceAPIfStatus,
                ResourceAPIfType = rawFormat.ResourceAPIfType,
                ResourceLabel = rawFormat.ResourceLabel,
                ResourceName = rawFormat.ResourceName,
                ResourceSysName = rawFormat.ResourceSysName,
                Time = rawFormat.Time.Convert<DateTime>(),
                InterfaceInboundPPS = rawFormat.InterfaceInboundPPS.TryGetDouble(),
                InterfaceOutboundPPS = rawFormat.InterfaceOutboundPPS.TryGetDouble(),
                UniversalInboundErrorPDU = rawFormat.UniversalInboundErrorPDU.TryGetDouble(),
                UniversalOutboundErrorPDU = rawFormat.UniversalOutboundErrorPDU.TryGetDouble(),
                UniversalThroughputInboundBPS = rawFormat.UniversalThroughputInboundBPS.TryGetDouble(),
                UniversalThroughputOutboundBPS = rawFormat.UniversalThroughputOutboundBPS.TryGetDouble(),
                RetrievalDateTime = DateTime.Now
            };
        }

        public static TrafficNodeData ToTrafficNodeData(this TrafficLogRawFormat rawFormat)
        {
            var nodeData = new TrafficNodeData()
            {
                NetworkNodeId = rawFormat.Id,
                Time = rawFormat.Time.Convert<DateTime>(),
                InterfaceInboundPPS = rawFormat.InterfaceInboundPPS.TryGetDouble(),
                InterfaceOutboundPPS = rawFormat.InterfaceOutboundPPS.TryGetDouble(),
                UniversalInboundErrorPDU = rawFormat.UniversalInboundErrorPDU.TryGetDouble(),
                UniversalOutboundErrorPDU = rawFormat.UniversalOutboundErrorPDU.TryGetDouble(),
                UniversalThroughputInboundBPS = rawFormat.UniversalThroughputInboundBPS.TryGetDouble(),
                UniversalThroughputOutboundBPS = rawFormat.UniversalThroughputOutboundBPS.TryGetDouble()
            };
            return nodeData;
        }

        public static List<TrafficNode> ToTrafficNodes(this List<TrafficLogRawFormat> rawDataList)
        {
            //http://www.prowareness.com/blog/rownumber-with-partition-cool-and-powerful-feature-of-sqllinq/
            //var result =tbl.OrderBy(x => x.ReviewId)
            //                        .GroupBy(x => x.MutationDate)
            //                        .Select(g => new {g, count= g.Count()})
            //                        .SelectMany(t => t.g.Select(b => b)
            //                                                                .Zip(Enumerable.Range(1,t.count),
            //                                                                (j,i) => new {j.Name, j.Category,j.MutationDate,j,ReviewId, rn = i}));
            //http://stackoverflow.com/questions/9980568/row-number-over-partition-by-xxx-in-linq

            //var result = rawDataList.OrderByDescending(o => o.Time.Convert<DateTime>())
            //    .GroupBy(g => g.Id)
            //    .Select(g => new {g, count = g.Count()})
            //    .SelectMany(m => m.g.Select(b => b)
            //        .Zip(Enumerable.Range(1, m.count), (j, i) =>
            //            new
            //            {
            //                NetworkNodeId = j.Id,

            //            }
            //        )
            //    );
            //http://stackoverflow.com/questions/19012986/how-to-get-first-record-in-each-group-using-linq
            //var result = input.GroupBy(x => x.F1, (key, g) => g.OrderBy(e => e.F2).First());
            var result = rawDataList.GroupBy(g => g.Id,
                (key, l) => l.OrderByDescending(e => e.Time.Convert<DateTime>())
                    .First())
                   ;

            return result.Select(raw => raw.ToTrafficNode()).ToList();
        }

        public static List<TrafficNodeData> ToTrafficNodeDatas(this List<TrafficLogRawFormat> rawDataList)
        {
            return rawDataList.Select(raw => raw.ToTrafficNodeData()).ToList();
        }
    }
}
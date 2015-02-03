using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper.FET.Model.Traffic;
using Foreshow.Helper.Model;
using log4net;
using log4net.Repository.Hierarchy;

namespace Foreshow.Helper.FET.Helpers.Traffic
{
    public static class TrafficExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof (TrafficEngine));

        public static List<TrafficGroupView> GroupSummary(this TrafficNodes nodeList)
        {
            return nodeList.GroupSummary(new TrafficFilter());
        }
        public static List<TrafficGroupView> GroupSummary(this TrafficNodes nodeList, TrafficFilter filter)
        {
            return nodeList.Filter(filter)
                    .GroupBy(g => g.GroupId)
                    .Select(g => new TrafficGroupView
                    {
                        GroupId = g.Key,
                        Group = g.Last().Group,
                        InterfaceInboundPPS = g.All(nu => nu.InterfaceInboundPPS == -1) ? -1 : 
                                (g.Where(v => v.InterfaceInboundPPS >= 0)
                                .Sum(x => x.InterfaceInboundPPS)) ?? -1,
                        InterfaceOutboundPPS = g.All(nu => nu.InterfaceOutboundPPS == -1) ? -1 : 
                                    (g.Where(v => v.InterfaceOutboundPPS >= 0)
                            .Sum(x => x.InterfaceOutboundPPS)) ?? -1,
                        UniversalInboundErrorPDU = g.All(nu => nu.UniversalInboundErrorPDU == -1) ? -1 : 
                                (g.Where(v => v.UniversalInboundErrorPDU >= 0)
                            .Sum(x => x.UniversalInboundErrorPDU)) ?? -1,
                        UniversalThroughputInboundBPS = g.All(nu => nu.UniversalThroughputInboundBPS == -1) ? -1 : 
                                (g.Where(v => v.UniversalThroughputInboundBPS >= 0)
                            .Sum(x => x.UniversalThroughputInboundBPS)) ?? -1,
                        UniversalThroughputOutboundBPS = g.All(nu => nu.UniversalThroughputOutboundBPS == -1) ? -1 : 
                                    (g.Where(v => v.UniversalThroughputOutboundBPS >= 0)
                            .Sum(x => x.UniversalThroughputOutboundBPS)) ?? -1,
                        Time = g.Last().Time,
                        NetworkNodeList = g.Select(s => s.NetworkNodeId).ToList()
                    }).ToList(); 
        }
        public static TrafficNodes GetEmptyValue(this TrafficNodes nodeLists)
        {
            return nodeLists.GetEmptyValue(new TrafficFilter());
        }

        public static TrafficNodes GetEmptyValue(this TrafficNodes nodeLists, TrafficFilter filter)
        {
            return nodeLists.Filter(filter)
                .Where(n =>
                    n.InterfaceInboundPPS.IsNull() || n.InterfaceInboundPPS == -1 
                   || n.InterfaceOutboundPPS.IsNull() ||n.InterfaceOutboundPPS == -1
                   || n.UniversalInboundErrorPDU.IsNull() || n.UniversalInboundErrorPDU == -1
                   || n.UniversalOutboundErrorPDU.IsNull() || n.UniversalOutboundErrorPDU == -1
                   || n.UniversalThroughputInboundBPS.IsNull() || n.UniversalThroughputInboundBPS == -1
                   || n.UniversalThroughputOutboundBPS.IsNull() || n.UniversalThroughputOutboundBPS == -1
                ).ToList().ToTrafficNodes();
        }

        public static TrafficNodes Filter(this TrafficNodes nodeList, TrafficFilter filter)
        {
            try
            {
                if (!filter.GroupId.IsEmpty())
                {
                    filter.GroupIds.AddRange(
                        filter.GroupId.Split(filter.SplitBy)
                        );
                }
                if (!filter.NetworkNodeId.IsEmpty())
                {
                    filter.NetworkNodeIds.AddRange(
                        filter.NetworkNodeId.Split(filter.SplitBy)
                        );
                }

                return nodeList
                    .Where(n =>
                        (filter.NetworkNodeIds.Count == 0 ||
                         filter.NetworkNodeIds.Any(f => n.NetworkNodeId.Contains(f))) &&
                        (filter.GroupIds.Count == 0 ||
                         filter.GroupIds.Any(f => n.GroupId.Contains(f))) &&
                        (filter.Group.IsEmpty() ||
                         (n.Group ?? string.Empty).ToLower().Contains((filter.Group ?? string.Empty).ToLower())) &&
                        (filter.ResourceAPIfSpeed.IsNull() || (n.ResourceAPIfSpeed >= filter.ResourceAPIfSpeed)) &&
                        (filter.ResourceAPIfStatus.IsEmpty() ||
                         (n.ResourceAPIfStatus ?? string.Empty).ToLower()
                             .Contains((filter.ResourceAPIfStatus ?? string.Empty).ToLower())) &&
                        (filter.ResourceAPIfType.IsEmpty() ||
                         (n.ResourceAPIfType ?? string.Empty).ToLower()
                             .Contains((filter.ResourceAPIfType ?? string.Empty).ToLower())) &&
                        (filter.ResourceSysName.IsEmpty() ||
                         (n.ResourceSysName ?? string.Empty).ToLower()
                             .Contains((filter.ResourceSysName ?? string.Empty).ToLower())) &&
                        (filter.ResourceAPIfName.IsEmpty() ||
                         (n.ResourceAPIfName ?? string.Empty).ToLower()
                             .Contains((filter.ResourceAPIfName ?? string.Empty).ToLower())) &&
                        (filter.ResourceName.IsEmpty() ||
                         (n.ResourceName ?? string.Empty).ToLower()
                             .Contains((filter.ResourceName ?? string.Empty).ToLower())) &&
                        (filter.ResourceLabel.IsEmpty() ||
                         (n.ResourceLabel ?? string.Empty).ToLower()
                             .Contains((filter.ResourceLabel ?? string.Empty).ToLower())) &&
                        (filter.StartTime.IsNull() || (n.Time >= filter.StartTime)) &&
                        (filter.EndTime.IsNull() || (n.Time <= filter.EndTime)) &&
                        (filter.InterfaceInboundPPS.IsNull() || (n.InterfaceInboundPPS >= filter.InterfaceInboundPPS)) &&
                        (filter.InterfaceOutboundPPS.IsNull() || (n.InterfaceOutboundPPS >= filter.InterfaceOutboundPPS)) &&
                        (filter.UniversalInboundErrorPDU.IsNull() ||
                         (n.UniversalInboundErrorPDU >= filter.UniversalInboundErrorPDU)) &&
                        (filter.UniversalOutboundErrorPDU.IsNull() ||
                         (n.UniversalOutboundErrorPDU >= filter.UniversalOutboundErrorPDU)) &&
                        (filter.UniversalThroughputInboundBPS.IsNull() ||
                         (n.UniversalThroughputInboundBPS >= filter.UniversalThroughputInboundBPS)) &&
                        (filter.UniversalThroughputOutboundBPS.IsNull() ||
                         (n.UniversalThroughputOutboundBPS >= filter.UniversalThroughputOutboundBPS))
                    ).ToList().ToTrafficNodes();
            }
            catch (Exception exp)
            {
                Logger.Error("TrafficNodes Filter Error", exp);
                return new TrafficNodes();
            }
        }

        public static TrafficNodeHistory ToTrafficNoteHistory(this TrafficNodes trafficNodes)
        {
            return new TrafficNodeHistory
            {
                RetrievalDateTime = trafficNodes.Last().RetrievalDateTime,
                TrafficTimeRange = new DateRange(
                    trafficNodes.OrderBy(o => o.Time).First().Time,
                    trafficNodes.OrderByDescending(o => o.Time).First().Time
                    ),
                TrafficNodes = trafficNodes
            };
        }

        public static TrafficNode ToTrafficNode(this TrafficLogRawFormat rawFormat)
        {
            return new TrafficNode
            {
                NetworkNodeId = rawFormat.Id,
                Group = rawFormat.Group,
                GroupId = rawFormat.Group.GetFileName("~"),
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

        public static TrafficNodes ToGroupByNodeId(this List<TrafficNodeHistory> trafficeHistorys)
        {
            var trafficNodes = new TrafficNodes();
            foreach (TrafficNodeHistory trafficNodeHistory in trafficeHistorys)
            {
                trafficNodes.AddRange(trafficNodeHistory.TrafficNodes);
            }
            return trafficNodes.ToGroupByNodeId();
        }

        public static TrafficNodes ToGroupByNodeId(this List<TrafficNodes> trafficNodesList)
        {
            var trafficNodes = new TrafficNodes();
            foreach (TrafficNodes nodes in trafficNodesList)
            {
                trafficNodes.AddRange(nodes);
            }
            return trafficNodes.ToGroupByNodeId();
        }

        public static TrafficNodes ToTrafficNodes(this List<TrafficNode> listNode)
        {
            var trafficNodes = new TrafficNodes();
            trafficNodes.AddRange(listNode);
            return trafficNodes;
        }

        public static TrafficNodes ToGroupByNodeId(this TrafficNodes trafficeNodes)
        {
            try
            {
                if (trafficeNodes.IsNotNull() && trafficeNodes.Count > 0)
                {
                    TrafficNodes groupNodes = trafficeNodes
                        .GroupBy(g => g.NetworkNodeId)
                        .Select(n => new TrafficNode
                        {
                            Group = n.Last().Group,
                            GroupId = n.Last().GroupId,
                            NetworkNodeId = n.Key,
                            InterfaceInboundPPS = n.All(nu => nu.InterfaceInboundPPS == -1) ? -1 : 
                                        (n.Where(v => v.InterfaceInboundPPS >= 0)
                                .Sum(x => x.InterfaceInboundPPS)),
                            InterfaceOutboundPPS = n.All(nu => nu.InterfaceOutboundPPS == -1) ? -1 : 
                                        (n.Where(v => v.InterfaceOutboundPPS >= 0)
                                .Sum(x => x.InterfaceOutboundPPS)),
                            UniversalInboundErrorPDU = n.All(nu => nu.UniversalInboundErrorPDU == -1) ? -1 : 
                                            (n.Where(v => v.UniversalInboundErrorPDU >= 0)
                                .Sum(x => x.UniversalInboundErrorPDU)) ,
                            UniversalOutboundErrorPDU = n.All(nu => nu.UniversalOutboundErrorPDU == -1) ? -1 :
                                       (n.Where(v => v.UniversalOutboundErrorPDU >= 0)
                           .Sum(x => x.UniversalInboundErrorPDU)),
                            UniversalThroughputInboundBPS = n.All(nu => nu.UniversalThroughputInboundBPS == -1) ? -1 : 
                                            (n.Where(v => v.UniversalThroughputInboundBPS >= 0)
                                .Sum(x => x.UniversalThroughputInboundBPS)),
                            UniversalThroughputOutboundBPS = n.All(nu => nu.UniversalThroughputOutboundBPS == -1) ? -1 : 
                                            (n.Where(v => v.UniversalThroughputOutboundBPS >= 0)
                                .Sum(x => x.UniversalThroughputOutboundBPS)),
                            Time = n.Last().Time,
                            ResourceAPIfSpeed = n.Last().ResourceAPIfSpeed,
                            ResourceAPIfStatus = n.Last().ResourceAPIfStatus,
                            ResourceAPIfType = n.Last().ResourceAPIfType,
                            ResourceSysName = n.Last().ResourceSysName,
                            ResourceAPIfName = n.Last().ResourceAPIfName,
                            ResourceName = n.Last().ResourceName,
                            ResourceLabel = n.Last().ResourceLabel
                        }).ToList().ToTrafficNodes();
                    return groupNodes;
                }
            }
            catch (Exception exp)
            {
                Logger.Error("ToGroupByNodeId Error", exp);
                return new TrafficNodes();
            }

            return new TrafficNodes();
        }

        public static TrafficNodes ToTrafficNodeById(this List<TrafficLogRawFormat> rawDataList)
        {
            try
            {
                List<TrafficNode> result = rawDataList
                    .Select(raw => raw.ToTrafficNode())
                    .ToList();
                TrafficNodes nodes = result.GroupBy(g => g.NetworkNodeId)
                    .Select(n => new TrafficNode
                    {
                        Group = n.Last().Group,
                        GroupId = n.Last().GroupId,
                        NetworkNodeId = n.Key,
                        InterfaceInboundPPS = n.All(nu => nu.InterfaceInboundPPS == -1)? -1 : 
                                                            (n.Where(v => v.InterfaceInboundPPS >= 0)
                                                            .Sum(x => x.InterfaceInboundPPS)),
                        InterfaceOutboundPPS = n.All(nu => nu.InterfaceOutboundPPS == -1) ? -1 : 
                                                        (n.Where(v => v.InterfaceOutboundPPS >= 0)
                                                             .Sum(x => x.InterfaceOutboundPPS)),
                        UniversalInboundErrorPDU = n.All(nu => nu.UniversalInboundErrorPDU == -1) ? -1 : 
                                                (n.Where(v => v.UniversalInboundErrorPDU >= 0)
                                                        .Sum(x => x.UniversalInboundErrorPDU)),
                        UniversalOutboundErrorPDU = n.All(nu => nu.UniversalOutboundErrorPDU == -1) ? -1 : 
                                        (n.Where(v => v.UniversalOutboundErrorPDU >= 0)
                                                    .Sum(x => x.UniversalOutboundErrorPDU)),
                        UniversalThroughputInboundBPS = n.All(nu => nu.UniversalThroughputInboundBPS == -1) ? -1 : 
                                        (n.Where(v => v.UniversalThroughputInboundBPS >= 0)
                            .Sum(x => x.UniversalThroughputInboundBPS)),
                        UniversalThroughputOutboundBPS = n.All(nu => nu.UniversalThroughputOutboundBPS == -1) ? -1 : 
                                                (n.Where(v => v.UniversalThroughputOutboundBPS >= 0)
                            .Sum(x => x.UniversalThroughputOutboundBPS)) ,
                        Time = n.Last().Time,
                        ResourceAPIfSpeed = n.Last().ResourceAPIfSpeed,
                        ResourceAPIfStatus = n.Last().ResourceAPIfStatus,
                        ResourceAPIfType = n.Last().ResourceAPIfType,
                        ResourceSysName = n.Last().ResourceSysName,
                        ResourceAPIfName = n.Last().ResourceAPIfName,
                        //duplicate with id.//ResourceName = n.Last().ResourceName,
                        ResourceLabel = n.Last().ResourceLabel
                    }).ToList().ToTrafficNodes();

                return nodes;
            }
            catch (Exception exp)
            {
                Logger.Error("Error Raw to TrafficNodes", exp);
                return new TrafficNodes();
            }
        }

        public static TrafficNodes ToTrafficRawNodes(this List<TrafficLogRawFormat> rawDataList)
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
            //var result = rawDataList
            //            .GroupBy(g => g.Id,
            //            (key, l) => l.OrderByDescending(e => e.Time.Convert<DateTime>()
            //                )
            //        .First())
            //       ;

            Logger.Warn("ToTrafficRawNodes: We dont need to call Raw Data. use ToTrafficNodeById");
            TrafficNodes result = rawDataList
                .Select(raw => raw.ToTrafficNode())
                .ToList().ToTrafficNodes();
            return result;
        }

        #region Obsolate

        public static TrafficNodeData ToTrafficNodeData(this TrafficLogRawFormat rawFormat)
        {
            var nodeData = new TrafficNodeData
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

        public static List<TrafficNodeData> ToTrafficNodeDatas(this List<TrafficLogRawFormat> rawDataList)
        {
            return rawDataList.Select(raw => raw.ToTrafficNodeData()).ToList();
        }

        #endregion Obsolate
    }
}
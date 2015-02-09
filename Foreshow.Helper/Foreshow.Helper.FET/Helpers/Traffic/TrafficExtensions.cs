using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Itenso.TimePeriod;
using log4net;
using log4net.Core;

namespace Foreshow.Helper.FET.Helpers
{
    public static class TrafficExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof (TrafficEngine));

        public static List<LabeledString> LabelTrafficNodeSplit(this List<string> strList,int splitNumber=50)
        {
            //http://stackoverflow.com/questions/21283581/how-to-group-list-and-split-every-n-records
    //        var query =
    //items.GroupBy(item => item.Name)
    //     .SelectMany(g => g.Select((item, index) => new { item, index })
    //                       .GroupBy(x => x.index / 10)
    //                       .Select(batch => new Item
    //                       {
    //                           Name = batch.First().item.Name,
    //                           Quantity = batch.Sum(x => x.item.Quantity)
    //                       })).OrderBy(item => item.Name);
            //http://stackoverflow.com/questions/860305/how-to-use-linq-to-group-every-n-number-of-rows

            var labeledList = strList.OrderBy(o => o.RegReplace(@"<(.*)>", ""))
                        .ThenBy(o => o.RegReplace(@".*?<(.*)>", "$1").ToInteger())
                    .GroupBy(g => g.RegReplace(@"<(.*)>", ""))
                    .SelectMany(sm => sm
                       .Select((v, i) => new { Value = v, Index = i })
                        .GroupBy(x => new
                        {
                            Index = x.Index / splitNumber
                        })
                        .Select(s => new LabeledString
                        {
                            Label = "{0}<{1}-{2}>".FormatString(
                            s.First().Value.RegReplace(@"<(.*)>", ""),
                            s.First().Value.RegReplace(@".*?<(.*)>", "$1"),
                            s.Last().Value.RegReplace(@".*?<(.*)>", "$1")
                            ),
                            Count = s.Count(),
                            Members = s.Select(m => m.Value).ToList()

                        })
                )
                .ToList();

                //.Select(g => new LabeledString
                //{
                //    Label =g.Key,
                //    Count = g.Count(),
                //    Members = g.ToList()
                //})
                //.GroupBy(item => item.Label)
                //.SelectMany(g => g.Select(
                //    item,
                //    ))
                //.SelectMany(
                //    g => g.Select(
                //        (item, index } ) => new {item, index, item.ToList()})
                //    .}GroupBy(x => x.index/20)
                //    .Select(batch => new LabeledString
                //    {
                //        Label = batch.First().item,
                //        Count = batch.Count(),
                //        Members = batch.ToList()
                //    })).ToList();

            return labeledList;
        } 

        public static List<LabeledString> LabelTrafficNode(this List<string> strList)
        {
            var labeledList = strList.GroupBy(
                s => new {
                    node = s.RegReplace(@"<(.*)>", ""),
                    id = s.RegReplace(@".*?<(.*)>", "$1").RegReplace(".", "x")
                     }
                ).Select(g => new LabeledString
                {
                    Label ="{0}<{1}>".FormatString(g.Key.node,g.Key.id),
                    Count = g.Count(),
                    Members = g.ToList()
                }).ToList();
            return labeledList;
        } 
        public static SummaryAnalysis GetSummaryAnalysis(this TrafficNodes trafficNodes)
        {
            return trafficNodes.ToList().GetSummaryAnalysis();
        }

        public static SummaryAnalysis GetSummaryAnalysis(this List<TrafficNode> trafficNodes)
        {
            var summaryAnalysis = new SummaryAnalysis() { };

            summaryAnalysis.TrafficNodeAnalysis = new Analysis
            {
                Count = (uint)trafficNodes.Count,
                CompleteCase = (uint)trafficNodes.GetEmptyValue().Count,
                TimeRange = new TimeRange(trafficNodes.Min(t => t.Time), trafficNodes.Max(t => t.Time))


            };
            summaryAnalysis.InterfaceInboundPPSAnalysis = trafficNodes
                .Select(n => n.InterfaceInboundPPS)
                .ToList()
                .GetAnalysisData();
            summaryAnalysis.InterfaceInboundPPSAnalysis.Count = summaryAnalysis.TrafficNodeAnalysis.Count;
            summaryAnalysis.InterfaceInboundPPSAnalysis.TimeRange = summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            summaryAnalysis.InterfaceOutboundPPSAnalysis = trafficNodes
                .Select(n => n.InterfaceOutboundPPS)
                .ToList()
                .GetAnalysisData();
            summaryAnalysis.InterfaceOutboundPPSAnalysis.Count = summaryAnalysis.TrafficNodeAnalysis.Count;
            summaryAnalysis.InterfaceOutboundPPSAnalysis.TimeRange = summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            summaryAnalysis.UniversalInboundErrorPDUAnalysis = trafficNodes
               .Select(n => n.UniversalInboundErrorPDU)
               .ToList()
               .GetAnalysisData();
            summaryAnalysis.UniversalInboundErrorPDUAnalysis.Count = summaryAnalysis.TrafficNodeAnalysis.Count;
            summaryAnalysis.UniversalInboundErrorPDUAnalysis.TimeRange = summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            summaryAnalysis.UniversalOutboundErrorPDUAnalysis = trafficNodes
               .Select(n => n.UniversalOutboundErrorPDU)
               .ToList()
               .GetAnalysisData();
            summaryAnalysis.UniversalOutboundErrorPDUAnalysis.Count = summaryAnalysis.TrafficNodeAnalysis.Count;
            summaryAnalysis.UniversalOutboundErrorPDUAnalysis.TimeRange = summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            summaryAnalysis.UniversalThroughputInboundBPSAnalysis = trafficNodes
               .Select(n => n.UniversalThroughputInboundBPS)
               .ToList()
               .GetAnalysisData();
            summaryAnalysis.UniversalThroughputInboundBPSAnalysis.Count = summaryAnalysis.TrafficNodeAnalysis.Count;
            summaryAnalysis.UniversalThroughputInboundBPSAnalysis.TimeRange = summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            summaryAnalysis.UniversalThroughputOutboundBPSAnalysis = trafficNodes
               .Select(n => n.UniversalThroughputOutboundBPS)
               .ToList()
               .GetAnalysisData();
            summaryAnalysis.UniversalThroughputOutboundBPSAnalysis.Count = summaryAnalysis.TrafficNodeAnalysis.Count;
            summaryAnalysis.UniversalThroughputOutboundBPSAnalysis.TimeRange = summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            return summaryAnalysis;
        }

        public static Analysis GetAnalysisData(this List<double?> dataset)
        {
            return dataset.Where(n=>n >= 0)
                .Select(s => s.GetValueOrDefault())
                .ToList()
                .GetAnalysisData();
        }

        public static Analysis GetAnalysisData(this List<double> dataset)
        {
            var analysis = new Analysis();
            //Complete only value >=0 in our case.
            List<double> completeSet = dataset.Where(nc => nc >= 0)
                .ToList();
            try
            {
                

                if (completeSet.Count > 0)
                {
                    analysis.CompleteCase = (uint)completeSet.Count;
                    analysis.Min = completeSet.Min();
                    analysis.Max = completeSet.Max();
                    analysis.Avg = completeSet.Average();
                    analysis.Sum = completeSet.Sum();
                    analysis.Mean = completeSet.Mean();
                    analysis.StandardDeviation = completeSet.StandardDeviation();
                    analysis.Median = completeSet.Median();
                    analysis.FirstQuartile = completeSet.FirstQuartile();
                    analysis.ThirdQuartile = completeSet.ThirdQuartile();
                }
            }
            catch (Exception exp)
            {
                Logger.Error("Data : {0}".FormatString(completeSet.ToJson()));
                Logger.Error("GetAnalysisData: Error Get analysis",exp);
                
            }
            
            return analysis;
        }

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
                    InterfaceInboundPPS = g.All(nu => nu.InterfaceInboundPPS == -1)
                        ? -1
                        : (g.Where(v => v.InterfaceInboundPPS >= 0)
                            .Sum(x => x.InterfaceInboundPPS)) ?? -1,
                    InterfaceOutboundPPS = g.All(nu => nu.InterfaceOutboundPPS == -1)
                        ? -1
                        : (g.Where(v => v.InterfaceOutboundPPS >= 0)
                            .Sum(x => x.InterfaceOutboundPPS)) ?? -1,
                    UniversalInboundErrorPDU = g.All(nu => nu.UniversalInboundErrorPDU == -1)
                        ? -1
                        : (g.Where(v => v.UniversalInboundErrorPDU >= 0)
                            .Sum(x => x.UniversalInboundErrorPDU)) ?? -1,
                    UniversalThroughputInboundBPS = g.All(nu => nu.UniversalThroughputInboundBPS == -1)
                        ? -1
                        : (g.Where(v => v.UniversalThroughputInboundBPS >= 0)
                            .Sum(x => x.UniversalThroughputInboundBPS)) ?? -1,
                    UniversalThroughputOutboundBPS = g.All(nu => nu.UniversalThroughputOutboundBPS == -1)
                        ? -1
                        : (g.Where(v => v.UniversalThroughputOutboundBPS >= 0)
                            .Sum(x => x.UniversalThroughputOutboundBPS)) ?? -1,
                    Time = g.Last().Time,
                    SummaryAnalysis = g.Select(n=>n).ToList().GetSummaryAnalysis(),
                    NetworkNodeList = g.Select(s => s.NetworkNodeId).ToList()
                }).ToList();
        }

        public static TrafficNodes GetEmptyValue(this List<TrafficNode> nodeLists)
        {
            return nodeLists.ToTrafficNodes().GetEmptyValue(new TrafficFilter());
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
                    || n.InterfaceOutboundPPS.IsNull() || n.InterfaceOutboundPPS == -1
                    || n.UniversalInboundErrorPDU.IsNull() || n.UniversalInboundErrorPDU == -1
                    || n.UniversalOutboundErrorPDU.IsNull() || n.UniversalOutboundErrorPDU == -1
                    || n.UniversalThroughputInboundBPS.IsNull() || n.UniversalThroughputInboundBPS == -1
                    || n.UniversalThroughputOutboundBPS.IsNull() || n.UniversalThroughputOutboundBPS ==-1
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
                            InterfaceInboundPPS = n.All(nu => nu.InterfaceInboundPPS == double.MinValue)
                                ? -1
                                : (n.Where(v => v.InterfaceInboundPPS >= 0)
                                    .Sum(x => x.InterfaceInboundPPS)),
                            InterfaceOutboundPPS = n.All(nu => nu.InterfaceOutboundPPS == double.MinValue)
                                ? -1
                                : (n.Where(v => v.InterfaceOutboundPPS >= 0)
                                    .Sum(x => x.InterfaceOutboundPPS)),
                            UniversalInboundErrorPDU = n.All(nu => nu.UniversalInboundErrorPDU == double.MinValue)
                                ? -1
                                : (n.Where(v => v.UniversalInboundErrorPDU >= 0)
                                    .Sum(x => x.UniversalInboundErrorPDU)),
                            UniversalOutboundErrorPDU = n.All(nu => nu.UniversalOutboundErrorPDU == double.MinValue)
                                ? -1
                                : (n.Where(v => v.UniversalOutboundErrorPDU >= 0)
                                    .Sum(x => x.UniversalInboundErrorPDU)),
                            UniversalThroughputInboundBPS = n.All(nu => nu.UniversalThroughputInboundBPS == double.MinValue)
                                ? -1
                                : (n.Where(v => v.UniversalThroughputInboundBPS >= 0)
                                    .Sum(x => x.UniversalThroughputInboundBPS)),
                            UniversalThroughputOutboundBPS = n.All(nu => nu.UniversalThroughputOutboundBPS == double.MinValue)
                                ? -1
                                : (n.Where(v => v.UniversalThroughputOutboundBPS >= 0)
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
                return result.ToTrafficNodes().ToGroupByNodeId();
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
#region

using System.IO;
using CsvHelper;

#region

using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Itenso.TimePeriod;
using log4net;

#endregion

#endregion

// ReSharper disable once CheckNamespace

namespace Foreshow.Helper.FET.Helpers
{
    public static class TrafficExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof (TrafficEngine));
//        private static readonly TrafficNodesMemories TrafficNodesMemories = new TrafficNodesMemories();
        private static readonly Random Rand = new Random();

        public static TrafficNode GetTrafficNodeByNodeId(this TrafficNodes trafficNodes, string nodeId)
        {
            var filter = new TrafficFilter
            {
                NetworkNodeId = nodeId
            };
            return trafficNodes.Filter(filter)
                .DefaultIfEmpty(new TrafficNode())
                .First();
        }

        public static TrafficInComplete ToTrafficLogInComplete(this TrafficNode trafficNode)
        {
            return new TrafficInComplete
            {
                Id = trafficNode.NetworkNodeId,
                Time = trafficNode.Time.ToString("O"),
                CpuLoading = trafficNode.CpuLoading.ToString(),
                MemoryLoading = trafficNode.MemoryLoading.ToString(),
                InterfaceInboundPPS = trafficNode.InterfaceInboundPPS.ToString(),
                InterfaceOutboundPPS = trafficNode.InterfaceOutboundPPS.ToString(),
                UniversalInboundErrorPDU = trafficNode.UniversalInboundErrorPDU.ToString(),
                UniversalOutboundErrorPDU = trafficNode.UniversalOutboundErrorPDU.ToString(),
                UniversalThroughputInboundBPS = trafficNode.UniversalThroughputInboundBPS.ToString(),
                UniversalThroughputOutboundBPS = trafficNode.UniversalThroughputOutboundBPS.ToString(),
                JuniperUtilAvgCpu = trafficNode.JuniperUtilAvgCpu.ToString(),
                JuniperUtilAvgMem = trafficNode.JuniperUtilAvgMem.ToString(),
                JuniperFlowsAvgCurrent = trafficNode.JuniperFlowsAvgCurrent.ToString(),
                ResourceDisplaySpeed = trafficNode.ResourceDisplaySpeed,
                ResourceAPIfStatus = trafficNode.ResourceAPIfStatus,
                Group = trafficNode.Group,
                ResourceAPIfType = trafficNode.ResourceAPIfType,
                ResourceSysName = trafficNode.ResourceSysName,
                ResourceAPIfName = trafficNode.ResourceAPIfName,
                ResourceName = trafficNode.ResourceName,
                ResourceLabel = trafficNode.ResourceLabel
            };
        }

        public static void SaveInCompleteCsv(this TrafficNodes trafficNodes, string fileName)
        {
            try
            {
                var emptyList = trafficNodes.GetEmptyValue();
                if (!emptyList.Any())
                {
                    Logger.Debug("No empty List.");
                    return;
                }

                Logger.Debug("SaveUnCompleteCsv: {0},with # rows: {1}".FormatString(
                    fileName,
                    emptyList.Count()
                    ));
                var unComplete = emptyList.ToTrafficLogInComplete();

                using (var writer = new CsvWriter(File.CreateText(fileName)))
                {
                    writer.WriteRecords(unComplete);
                }
            }
            catch (Exception exp)
            {
                Logger.Error("SaveUnCompleteCsv Error ", exp);
            }
        }

        public static List<TrafficInComplete> ToTrafficLogInComplete(this TrafficNodes trafficNodes)
        {
            return trafficNodes.Select(raw => raw.ToTrafficLogInComplete()).ToList();
        }

        public static TrafficLogRawFormat ToTrafficLogRawFormat(this TrafficNode trafficNode)
        {
            return new TrafficLogRawFormat
            {
                Group = trafficNode.Group,
                Id = trafficNode.NetworkNodeId,
                Time = trafficNode.Time.ToString("O"),
                CpuLoading = trafficNode.CpuLoading.ToString(),
                MemoryLoading = trafficNode.MemoryLoading.ToString(),
                InterfaceInboundPPS = trafficNode.InterfaceInboundPPS.ToString(),
                InterfaceOutboundPPS = trafficNode.InterfaceOutboundPPS.ToString(),
                UniversalInboundErrorPDU = trafficNode.UniversalInboundErrorPDU.ToString(),
                UniversalOutboundErrorPDU = trafficNode.UniversalOutboundErrorPDU.ToString(),
                UniversalThroughputInboundBPS = trafficNode.UniversalThroughputInboundBPS.ToString(),
                UniversalThroughputOutboundBPS = trafficNode.UniversalThroughputOutboundBPS.ToString(),
                JuniperUtilAvgCpu = trafficNode.JuniperUtilAvgCpu.ToString(),
                JuniperUtilAvgMem = trafficNode.JuniperUtilAvgMem.ToString(),
                JuniperFlowsAvgCurrent = trafficNode.JuniperFlowsAvgCurrent.ToString(),
                ResourceDisplaySpeed = trafficNode.ResourceDisplaySpeed,
                ResourceAPIfStatus = trafficNode.ResourceAPIfStatus,
                ResourceAPIfType = trafficNode.ResourceAPIfType,
                ResourceSysName = trafficNode.ResourceSysName,
                ResourceAPIfName = trafficNode.ResourceAPIfName,
                ResourceName = trafficNode.ResourceName,
                ResourceLabel = trafficNode.ResourceLabel
            };
        }

        public static TrafficLogRawFormat ToTrafficLogRadomRaw(this TrafficNode trafficNode)
        {
            return new TrafficLogRawFormat
            {
                Group = trafficNode.Group,
                Id = trafficNode.NetworkNodeId,
                Time = DateTime.Now.ToString("O"),
                CpuLoading = Rand.NextDouble(0, 100).ToString(),
                MemoryLoading = Rand.NextDouble(0, 100).ToString(),
                InterfaceInboundPPS = Rand.NextDouble(0, int.MaxValue/2).ToString(),
                InterfaceOutboundPPS = Rand.NextDouble(0, int.MaxValue/2).ToString(),
                UniversalInboundErrorPDU = Rand.NextDouble(0, int.MaxValue/2).ToString(),
                UniversalOutboundErrorPDU = Rand.NextDouble(0, int.MaxValue/2).ToString(),
                UniversalThroughputInboundBPS = Rand.NextDouble(0, int.MaxValue/2).ToString(),
                UniversalThroughputOutboundBPS = Rand.NextDouble(0, int.MaxValue/2).ToString(),
                JuniperUtilAvgCpu = Rand.NextDouble(0, 100).ToString(),
                JuniperUtilAvgMem = Rand.NextDouble(0, 100).ToString(),
                JuniperFlowsAvgCurrent = Rand.NextDouble(0, int.MaxValue/2).ToString(),
                ResourceDisplaySpeed = trafficNode.ResourceDisplaySpeed,
                ResourceAPIfStatus = trafficNode.ResourceAPIfStatus,
                ResourceAPIfType = trafficNode.ResourceAPIfType,
                ResourceSysName = trafficNode.ResourceSysName,
                ResourceAPIfName = trafficNode.ResourceAPIfName,
                ResourceName = trafficNode.ResourceName,
                ResourceLabel = trafficNode.ResourceLabel
            };
        }

        public static void SaveToCsv(this List<TrafficLogRawFormat> rawList, string fileName)
        {
            try
            {
                Logger.Info("SaveToCsv: {0},with # rows: {1}".FormatString(
                    fileName,
                    rawList.Count()
                    ));
                var textWriter = File.CreateText(fileName);
                var csvWriter = new CsvWriter(textWriter);
                csvWriter.WriteRecords(rawList);
            }
            catch (Exception exp)
            {
                Logger.Error("SaveToCsv Error ", exp);
            }
        }

        public static List<TrafficLogRawFormat> ToTrafficLogRawFormats(this TrafficNodes trafficNodes)
        {
            return trafficNodes.Select(raw => raw.ToTrafficLogRawFormat()).ToList();
        }

        public static List<TrafficLogRawFormat> ToTrafficLogRawRandomFormats(this TrafficNodes trafficNodes)
        {
            return trafficNodes.Select(raw => raw.ToTrafficLogRadomRaw()).ToList();
        }

        public static TrafficLogRawFormat GetSimulateTrafficRaw(this TrafficNodes trafficNodes)
        {
            var trafficNode = trafficNodes.ElementAt(Rand.Next(trafficNodes.Count()));

//            "遠傳電信~Major Nodes~F1_Data_MPLS~FKHPE.JRT001",FKHPE.JRT001_If<13>
//            ,2014-03-11T15:00:00.0+0800,,0.0,,0.0,,1075.370049339912,100000000,up:up,propVirtual,"""FKHPE.JRT001.RE0""","""fxp0.0""",FKHPE.JRT001_If<13>,"FKHPE_IF: 13 ""100 Mbps"" ""fxp0.0 """
            var rawTrafficLog = new TrafficLogRawFormat
            {
                Group = trafficNode.Group,
                Id = trafficNode.NetworkNodeId,
                Time = DateTime.Now.ToString("O"),
                CpuLoading = Rand.NextDouble(0, 100).ToString(),
                MemoryLoading = Rand.NextDouble(0, 100).ToString(),
                InterfaceInboundPPS = Rand.NextDouble(0, int.MaxValue/2).ToString(),
                InterfaceOutboundPPS = Rand.NextDouble(0, int.MaxValue/2).ToString(),
                UniversalInboundErrorPDU = Rand.NextDouble(0, int.MaxValue/2).ToString(),
                UniversalOutboundErrorPDU = Rand.NextDouble(0, int.MaxValue/2).ToString(),
                UniversalThroughputInboundBPS = Rand.NextDouble(0, int.MaxValue/2).ToString(),
                UniversalThroughputOutboundBPS = Rand.NextDouble(0, int.MaxValue/2).ToString(),
                JuniperUtilAvgCpu = Rand.NextDouble(0, 100).ToString(),
                JuniperUtilAvgMem = Rand.NextDouble(0, 100).ToString(),
                JuniperFlowsAvgCurrent = Rand.NextDouble(0, int.MaxValue/2).ToString(),
                ResourceDisplaySpeed = trafficNode.ResourceDisplaySpeed,
                ResourceAPIfStatus = trafficNode.ResourceAPIfStatus,
                ResourceAPIfType = trafficNode.ResourceAPIfType,
                ResourceSysName = trafficNode.ResourceSysName,
                ResourceAPIfName = trafficNode.ResourceAPIfName,
                ResourceName = trafficNode.ResourceName,
                ResourceLabel = trafficNode.ResourceLabel
            };
            return rawTrafficLog;
        }

        public static List<string> GetTrafficNodeMembersFromLabel(this TrafficNodes trafficNodes
            , string trafficLabel)
        {
            if (trafficLabel.Match(@".*<\d+-\d+>"))
            {
                var node = trafficLabel.RegReplace("<.*?>", "");
                var fromid = trafficLabel.RegReplace(@".*<(\d+)-.*", "$1").ToInt32();
                var toid = trafficLabel.RegReplace(@".*<.*-(.\d+)>", "$1").ToInt32();
                Logger.Debug("GetTrafficNodeMembersFromLabel: Node: {0}  From: {1} To: {2}".FormatString(
                    node, fromid, toid
                    ));
                var labeledNodes = trafficNodes
                    .Where(s => s.NetworkNodeId.Contains(node) &&
                                s.NetworkNodeId.GetTrafficNodeId() >= fromid
                                && s.NetworkNodeId.GetTrafficNodeId() <= toid
                    )
                    .Select(s => s.NetworkNodeId)
                    .OrderBy(o => o)
                    .ToList();
                return labeledNodes;
            }
            return new List<string>();
        }

        public static int GetTrafficNodeId(this string trafficNodeId)
        {
            return trafficNodeId.RegReplace(@".*<(\d+)>", "$1").Convert<int>();
        }

        public static List<LabeledString> LabelTrafficNodeSplit(this List<string> strList, int splitNumber = 50)
        {
            //http://stackoverflow.com/questions/21283581/how-to-group-list-and-split-every-n-records
            //http://stackoverflow.com/questions/860305/how-to-use-linq-to-group-every-n-number-of-rows
            if (strList.IsNull()) return new List<LabeledString>();

            var labeledList = strList.OrderBy(o => o.RegReplace(@"<(.*)>", ""))
                .ThenBy(o => o.RegReplace(@".*?<(.*)>", "$1").ToInteger())
                .GroupBy(g => g.RegReplace(@"<(.*)>", ""))
                .SelectMany(sm => sm
                    .Select((v, i) => new {Value = v, Index = i})
                    .GroupBy(x => new
                    {
                        Index = x.Index/splitNumber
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

            return labeledList;
        }


        public static SummaryAnalysis GetSummaryAnalysis(this TrafficNodes trafficNodes)
        {
            return trafficNodes.ToList().GetSummaryAnalysis();
        }

        public static SummaryAnalysis GetSummaryAnalysis(this List<TrafficNode> trafficNodes)
        {
            var summaryAnalysis = new SummaryAnalysis();

            summaryAnalysis.TrafficNodeAnalysis = new Analysis
            {
                Count = (uint) trafficNodes.Count,
                CompleteCase = (uint) trafficNodes.GetEmptyValue().Count,
                TimeRange = new TimeRange(trafficNodes.Min(t => t.Time), trafficNodes.Max(t => t.Time))
            };
            summaryAnalysis.CpuLoadingAnalysis = trafficNodes
                .Select(n => n.CpuLoading)
                .ToList()
                .GetAnalysisData();
            summaryAnalysis.MemoryLoadingAnalysis = trafficNodes
                .Select(n => n.MemoryLoading)
                .ToList()
                .GetAnalysisData();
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
            summaryAnalysis.UniversalThroughputInboundBPSAnalysis.TimeRange =
                summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            summaryAnalysis.UniversalThroughputOutboundBPSAnalysis = trafficNodes
                .Select(n => n.UniversalThroughputOutboundBPS)
                .ToList()
                .GetAnalysisData();
            summaryAnalysis.UniversalThroughputOutboundBPSAnalysis.Count = summaryAnalysis.TrafficNodeAnalysis.Count;
            summaryAnalysis.UniversalThroughputOutboundBPSAnalysis.TimeRange =
                summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            summaryAnalysis.JuniperUtilCpuAnalysis = trafficNodes
                .Select(n => n.JuniperUtilAvgCpu)
                .ToList()
                .GetAnalysisData();
            summaryAnalysis.JuniperUtilCpuAnalysis.Count = summaryAnalysis.TrafficNodeAnalysis.Count;
            summaryAnalysis.JuniperUtilCpuAnalysis.TimeRange = summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            summaryAnalysis.JuniperUtilMemAnalysis = trafficNodes
                .Select(n => n.JuniperUtilAvgMem)
                .ToList()
                .GetAnalysisData();
            summaryAnalysis.JuniperUtilMemAnalysis.Count = summaryAnalysis.TrafficNodeAnalysis.Count;
            summaryAnalysis.JuniperUtilMemAnalysis.TimeRange = summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            summaryAnalysis.JuniperFlowsCurrentAnalysis = trafficNodes
                .Select(n => n.JuniperFlowsAvgCurrent)
                .ToList()
                .GetAnalysisData();
            summaryAnalysis.JuniperFlowsCurrentAnalysis.Count = summaryAnalysis.TrafficNodeAnalysis.Count;
            summaryAnalysis.JuniperFlowsCurrentAnalysis.TimeRange = summaryAnalysis.TrafficNodeAnalysis.TimeRange;


            return summaryAnalysis;
        }

        public static Analysis GetAnalysisData(this List<double?> dataset)
        {
            return dataset.Where(n => n >= 0)
                .Select(s => s.GetValueOrDefault())
                .ToList()
                .GetAnalysisData();
        }

        public static Analysis GetAnalysisData(this List<double> dataset)
        {
            var analysis = new Analysis();
            //Complete only value >=0 in our case.
            var completeSet = dataset.Where(nc => nc >= 0)
                .ToList();
            try
            {
                if (completeSet.Count > 0)
                {
                    analysis.CompleteCase = (uint) completeSet.Count;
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
                Logger.Error("GetAnalysisData: Error Get analysis", exp);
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
                    CpuLoading = g.Select(nu => nu.CpuLoading).AvgNodes() ?? -1,
                    MemoryLoading = g.Select(nu => nu.MemoryLoading).AvgNodes() ?? -1,
                    InterfaceInboundPPS = g.Select(nu => nu.InterfaceInboundPPS)
                        .SumNodes() ?? -1,
                    InterfaceOutboundPPS = g.Select(nu => nu.InterfaceOutboundPPS)
                        .SumNodes() ?? -1,
                    UniversalInboundErrorPDU = g.Select(nu => nu.UniversalInboundErrorPDU)
                        .SumNodes() ?? -1,
                    UniversalThroughputInboundBPS = g.Select(nu => nu.UniversalThroughputInboundBPS)
                        .SumNodes() ?? -1,
                    UniversalThroughputOutboundBPS = g.Select(nu => nu.UniversalThroughputOutboundBPS)
                        .SumNodes() ?? -1,
                    JuniperUtilAvgCpu = g.Select(nu => nu.JuniperUtilAvgCpu).AvgNodes() ?? -1,
                    JuniperUtilAvgMem = g.Select(nu => nu.JuniperUtilAvgMem).AvgNodes() ?? -1,
                    JuniperFlowsAvgCurrent = g.Select(nu => nu.JuniperFlowsAvgCurrent).SumNodes() ?? -1,
                    Time = g.Last().Time,
                    SummaryAnalysis = g.Select(n => n).ToList().GetSummaryAnalysis(),
                    NetworkNodeList = g.Select(s => s.NetworkNodeId).ToList()
                })
                .ToList()
                ;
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
                    n.InterfaceInboundPPS.IsNull() || n.InterfaceInboundPPS < 0
                    || n.InterfaceOutboundPPS.IsNull() || n.InterfaceOutboundPPS < 0
                    || n.UniversalInboundErrorPDU.IsNull() || n.UniversalInboundErrorPDU < 0
                    || n.UniversalOutboundErrorPDU.IsNull() || n.UniversalOutboundErrorPDU < 0
                    || n.UniversalThroughputInboundBPS.IsNull() || n.UniversalThroughputInboundBPS < 0
                    || n.UniversalThroughputOutboundBPS.IsNull() || n.UniversalThroughputOutboundBPS < 0
                    || n.CpuLoading.IsNull() || n.CpuLoading < 0
                    || n.MemoryLoading.IsNull() || n.MemoryLoading < 0
                    || n.Group.IsEmpty()
                    || n.ResourceDisplaySpeed.IsEmpty()
                    || n.ResourceAPIfStatus.IsEmpty()
                    || n.ResourceAPIfType.IsEmpty()
                    || n.ResourceSysName.IsEmpty()
                    || n.ResourceAPIfName.IsEmpty()
                    || n.ResourceName.IsEmpty()
                    || n.ResourceLabel.IsEmpty()
                ).ToList().ToTrafficNodes();
        }

        public static TrafficNodes Filter(this TrafficNodes nodeList, TrafficFilter filter)
        {
            try
            {
                if (filter.IsEmpty())
                {
//                    Logger.Debug("Filter: No Filter return All.");
                    //no filter Return all.
                    return nodeList;
                }
//                var searchFilter = filter.Clone();
//                var memoryNodes = TrafficNodesMemories.GetNodes(searchFilter);
//                if (memoryNodes.Any())
//                {
//                    Logger.Debug("Filter: Return from Memory Filter");
//                    return memoryNodes;
//                }

                if (!filter.GroupId.IsEmpty() && !filter.GroupId.Trim().IsEmpty())
                {
                    filter.GroupIds.AddRange(
                        filter.GroupId.Trim().Split(filter.SplitBy)
                        );
                }
                if (!filter.NetworkNodeId.IsEmpty() && !filter.NetworkNodeId.Trim().IsEmpty())
                {
                    filter.NetworkNodeIds.AddRange(
                        filter.NetworkNodeId.Trim().Split(filter.SplitBy)
                        );
                    //Add Label Nodes
                    filter.NetworkNodeIds.AddRange(
                        nodeList.GetTrafficNodeMembersFromLabel(filter.NetworkNodeId)
                        );
                }
                var filterNode = nodeList
                    .Where(n =>
                        (filter.NetworkNodeIds.Count == 0 ||
                         filter.NetworkNodeIds.Any(f => n.NetworkNodeId.Contains(f, StringComparison.OrdinalIgnoreCase))) &&
//                         filter.NetworkNodeIds.Any(f => n.NetworkNodeId.IndexOf(f,StringComparison.OrdinalIgnoreCase) >=0 )) &&
//                         filter.NetworkNodeIds.Any(f => n.NetworkNodeId.ToLower().Contains(f.ToLower()))) &&
                        (!filter.GroupIds.Any() ||
                         filter.GroupIds.Any(f => n.GroupId.Contains(f, StringComparison.OrdinalIgnoreCase))) &&
//                         filter.GroupIds.Any(f => n.GroupId.IndexOf(f, StringComparison.OrdinalIgnoreCase) >=0 )) &&
//                         filter.GroupIds.Any(f => n.GroupId.ToLower().Contains(f.ToLower()))) &&
                        (filter.Group.IsEmpty() ||
                         (n.Group ?? string.Empty).ToLower().Contains((filter.Group ?? string.Empty).ToLower())) &&
                        (filter.ResourceDisplaySpeed.IsEmpty() ||
                         (n.ResourceDisplaySpeed ?? string.Empty).ToLower()
                             .Contains((filter.ResourceDisplaySpeed ?? string.Empty).ToLower())) &&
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
                        (filter.TimeRange.IsNull() || (filter.TimeRange.ToTimeRange().HasInside(n.Time))) &&
                        (filter.RetrievalDateTime.IsNull() ||
                         (filter.RetrievalDateTime.ToTimeRange().HasInside(n.RetrievalDateTime))) &&
                        (filter.CpuLoading.IsNull() ||
                         filter.CpuLoading.Includes(n.CpuLoading)) &&
                        (filter.MemoryLoading.IsNull() ||
                         filter.MemoryLoading.Includes(n.MemoryLoading)) &&
                        (filter.InterfaceInboundPPS.IsNull() ||
                         filter.InterfaceInboundPPS.Includes(n.InterfaceInboundPPS)) &&
                        (filter.InterfaceOutboundPPS.IsNull() ||
                         filter.InterfaceOutboundPPS.Includes(n.InterfaceOutboundPPS)) &&
                        (filter.UniversalInboundErrorPDU.IsNull() ||
                         filter.UniversalInboundErrorPDU.Includes(n.UniversalInboundErrorPDU)) &&
                        (filter.UniversalOutboundErrorPDU.IsNull() ||
                         filter.UniversalOutboundErrorPDU.Includes(n.UniversalOutboundErrorPDU)) &&
                        (filter.UniversalThroughputInboundBPS.IsNull() ||
                         filter.UniversalThroughputInboundBPS.Includes(n.UniversalThroughputInboundBPS)) &&
                        (filter.UniversalThroughputOutboundBPS.IsNull() ||
                         filter.UniversalThroughputOutboundBPS.Includes(n.UniversalThroughputOutboundBPS)) &&
                        (filter.JuniperUtilAvgCpu.IsNull() ||
                         filter.JuniperUtilAvgCpu.Includes(n.JuniperUtilAvgCpu)) &&
                        (filter.JuniperUtilAvgMem.IsNull() ||
                         filter.JuniperUtilAvgMem.Includes(n.JuniperUtilAvgMem)) &&
                        (filter.JuniperFlowsAvgCurrent.IsNull() ||
                         filter.JuniperFlowsAvgCurrent.Includes(n.JuniperFlowsAvgCurrent))
                    ).ToList().ToTrafficNodes();

//                Logger.Debug("Filter: Save to Memory Filter");
//                TrafficNodesMemories.SaveMemory(searchFilter, filterNode);
                return filterNode;
            }
            catch (Exception exp)
            {
                Logger.Error("Filter: TrafficNodes Filter Error", exp);
                return new TrafficNodes();
            }
        }

        public static TrafficNode ToTrafficNode(this TrafficLogRawFormat rawFormat)
        {
            //return Mapper.Map<TrafficLogRawFormat, TrafficNode>(rawFormat);

            return new TrafficNode
            {
                NetworkNodeId = rawFormat.Id,
                Group = rawFormat.Group,
                GroupId = rawFormat.Group.GetFileName("~"),
                ResourceAPIfName = rawFormat.ResourceAPIfName,
                ResourceDisplaySpeed = rawFormat.ResourceDisplaySpeed,
                ResourceAPIfStatus = rawFormat.ResourceAPIfStatus,
                ResourceAPIfType = rawFormat.ResourceAPIfType,
                ResourceLabel = rawFormat.ResourceLabel,
                ResourceName = rawFormat.ResourceName,
                ResourceSysName = rawFormat.ResourceSysName,
                Time = rawFormat.Time.Convert<DateTime>(),
                CpuLoading = rawFormat.CpuLoading.TryGetDouble(),
                MemoryLoading = rawFormat.MemoryLoading.TryGetDouble(),
                InterfaceInboundPPS = rawFormat.InterfaceInboundPPS.TryGetDouble(),
                InterfaceOutboundPPS = rawFormat.InterfaceOutboundPPS.TryGetDouble(),
                UniversalInboundErrorPDU = rawFormat.UniversalInboundErrorPDU.TryGetDouble(),
                UniversalOutboundErrorPDU = rawFormat.UniversalOutboundErrorPDU.TryGetDouble(),
                UniversalThroughputInboundBPS = rawFormat.UniversalThroughputInboundBPS.TryGetDouble(),
                UniversalThroughputOutboundBPS = rawFormat.UniversalThroughputOutboundBPS.TryGetDouble(),
                JuniperUtilAvgCpu = rawFormat.JuniperUtilAvgCpu.TryGetDouble(),
                JuniperUtilAvgMem = rawFormat.JuniperUtilAvgMem.TryGetDouble(),
                JuniperFlowsAvgCurrent = rawFormat.JuniperFlowsAvgCurrent.TryGetDouble(),
                RetrievalDateTime = DateTime.Now
            };
        }

        public static TrafficNodes ToGroupByNodeId(this List<TrafficNodes> trafficNodesList)
        {
            var trafficNodes = new TrafficNodes();
            foreach (var nodes in trafficNodesList)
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

        [Obsolete]
        public static T ToTrafficNode<T>(this IEnumerable<TrafficLogRawFormat> rawFormat)
        {
            return Mapper.Map<List<TrafficLogRawFormat>, T>(rawFormat.ToList());
        }

        public static TrafficNodes ToGroupByNodeId(this List<TrafficNode> trafficNodes)
        {
            try
            {
                //var thisSpan = Stopwatch.StartNew();

                if (trafficNodes.IsNotNull() && trafficNodes.Any())
                {
                    var groupNodes = trafficNodes
                        .GroupBy(g => g.NetworkNodeId)
                        .Select(n => new TrafficNode
                        {
                            Group = n.Last().Group,
                            GroupId = n.Last().GroupId,
                            NetworkNodeId = n.Key,
                            CpuLoading = n.Select(a => a.CpuLoading)
                                .AvgNodes(),
                            MemoryLoading = n.Select(a => a.MemoryLoading)
                                .AvgNodes(),
                            InterfaceInboundPPS =
                                n.Select(a => a.InterfaceInboundPPS)
                                    .SumNodes(),
                            InterfaceOutboundPPS =
                                n.Select(a => a.InterfaceOutboundPPS)
                                    .SumNodes(),
                            UniversalInboundErrorPDU =
                                n.Select(a => a.UniversalInboundErrorPDU)
                                    .SumNodes(),
                            UniversalOutboundErrorPDU = n
                                .Select(x => x.UniversalOutboundErrorPDU)
                                .SumNodes(),
                            UniversalThroughputInboundBPS =
                                n.Select(a => a.UniversalThroughputInboundBPS)
                                    .SumNodes(),
                            UniversalThroughputOutboundBPS =
                                n.Select(a => a.UniversalThroughputOutboundBPS)
                                    .SumNodes(),
                            JuniperUtilAvgCpu =
                                n.Select(a => a.JuniperUtilAvgCpu)
                                    .AvgNodes(),
                            JuniperUtilAvgMem =
                                n.Select(a => a.JuniperUtilAvgMem)
                                    .AvgNodes(),
                            JuniperFlowsAvgCurrent =
                                n.Select(a => a.JuniperFlowsAvgCurrent)
                                    .SumNodes(),
                            Time = n.Last().Time,
                            ResourceDisplaySpeed = n.Last().ResourceDisplaySpeed,
                            ResourceAPIfStatus = n.Last().ResourceAPIfStatus,
                            ResourceAPIfType = n.Last().ResourceAPIfType,
                            ResourceSysName = n.Last().ResourceSysName,
                            ResourceAPIfName = n.Last().ResourceAPIfName,
                            ResourceName = n.Last().ResourceName,
                            ResourceLabel = n.Last().ResourceLabel
                        }).ToList();

                    //thisSpan.Stop();
                    //Logger.Info("ToGroupByNodeId span : {0}".FormatString(thisSpan.Elapsed.ToFriendlyDisplay()));

                    return groupNodes.ToTrafficNodes();
                }
            }
            catch (Exception exp)
            {
                Logger.Error("ToGroupByNodeId Error", exp);
                return new TrafficNodes();
            }

            return new TrafficNodes();
        }

        public static double? AvgNodes(this IEnumerable<double?> list)
        {
            var vals = list.ToList();
            if (vals.All((n => n < 0 || n.IsNull()))) return -1;

            return vals.Where(v => v > 0)
                .Average(x => x);
        }

        public static double? SumNodes(this IEnumerable<double?> list)
        {
            var vals = list.ToList();
            if (vals.All(n => n < 0 || n.IsNull())) return -1;

            return vals.Where(v => v > 0)
                .Sum(x => x) ?? -1;
        }

        [Obsolete]
        public static TrafficNodes ToTrafficNodeById(this IEnumerable<TrafficLogRawFormat> rawDataList)
        {
            try
            {
                //var thisSpan = Stopwatch.StartNew();
                var result = rawDataList
                    .Select(raw => raw.ToTrafficNode())
                    .ToList();
                //thisSpan.Stop();
                //Logger.Info("ToTrafficNodeById span : {0}".FormatString(thisSpan.Elapsed.ToFriendlyDisplay()));
                return result.ToGroupByNodeId();
            }
            catch (Exception exp)
            {
                Logger.Error("Error Raw to TrafficNodes", exp);
                return new TrafficNodes();
            }
        }

        [Obsolete]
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
            var result = rawDataList
                .Select(raw => raw.ToTrafficNode())
                .ToList().ToTrafficNodes();
            return result;
        }

        #region Obsolete

        [Obsolete]
        public static TrafficNodeData ToTrafficNodeData(this TrafficLogRawFormat rawFormat)
        {
            var nodeData = new TrafficNodeData
            {
                NetworkNodeId = rawFormat.Id,
                Time = rawFormat.Time.Convert<DateTime>(),
                CpuLoading = rawFormat.CpuLoading.TryGetDouble(),
                MemoryLoading = rawFormat.MemoryLoading.TryGetDouble(),
                InterfaceInboundPPS = rawFormat.InterfaceInboundPPS.TryGetDouble(),
                InterfaceOutboundPPS = rawFormat.InterfaceOutboundPPS.TryGetDouble(),
                UniversalInboundErrorPDU = rawFormat.UniversalInboundErrorPDU.TryGetDouble(),
                UniversalOutboundErrorPDU = rawFormat.UniversalOutboundErrorPDU.TryGetDouble(),
                UniversalThroughputInboundBPS = rawFormat.UniversalThroughputInboundBPS.TryGetDouble(),
                UniversalThroughputOutboundBPS = rawFormat.UniversalThroughputOutboundBPS.TryGetDouble(),
                JuniperUtilAvgCpu = rawFormat.JuniperUtilAvgCpu.TryGetDouble(),
                JuniperUtilAvgMem = rawFormat.JuniperUtilAvgMem.TryGetDouble(),
                JuniperFlowsAvgCurrent = rawFormat.JuniperFlowsAvgCurrent.TryGetDouble()
            };
            return nodeData;
        }

        [Obsolete]
        public static IEnumerable<TrafficNodeData> ToTrafficNodeDatas(this List<TrafficLogRawFormat> rawDataList)
        {
            return rawDataList.Select(raw => raw.ToTrafficNodeData());
        }

        #endregion Obsolate
    }
}
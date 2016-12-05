// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

#region

#region

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using AutoMapper;

using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Statistics;
using Itenso.TimePeriod;

using log4net;

#endregion

#endregion

// ReSharper disable once CheckNamespace
namespace Foreshow.Helper.FET.Helpers
{
    #region

    using System.IO;

    using CsvHelper;

    #endregion

    /// <summary>
    /// The traffic extensions.
    /// </summary>
    public static class TrafficExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);


        // private static readonly TrafficNodesMemories TrafficNodesMemories = new TrafficNodesMemories();
        /// <summary>
        /// The rand.
        /// </summary>
        private static readonly Random Rand = new Random();

        /// <summary>
        /// The get traffic node by node id.
        /// </summary>
        /// <param name="trafficNodes">
        /// The traffic nodes.
        /// </param>
        /// <param name="nodeId">
        /// The node id.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficNode"/>.
        /// </returns>
        public static TrafficNode GetTrafficNodeByNodeId(this TrafficNodes trafficNodes, string nodeId)
        {
            var filter = new TrafficFilter { NetworkNodeId = nodeId };
            return trafficNodes.Filter(filter).DefaultIfEmpty(new TrafficNode()).First();
        }

        /// <summary>
        /// The to traffic log in complete.
        /// </summary>
        /// <param name="trafficNode">
        /// The traffic node.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficInComplete"/>.
        /// </returns>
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
                           UniversalThroughputInboundBPS =
                               trafficNode.UniversalThroughputInboundBPS.ToString(), 
                           UniversalThroughputOutboundBPS =
                               trafficNode.UniversalThroughputOutboundBPS.ToString(), 
                           JuniperUtilAvgCpu = trafficNode.JuniperUtilAvgCpu.ToString(), 
                           JuniperUtilAvgMem = trafficNode.JuniperUtilAvgMem.ToString(), 
                           JuniperFlowsAvgCurrent = trafficNode.JuniperFlowsAvgCurrent.ToString(), 
                           GenericUptime = trafficNode.GenericUptime,
                           GenericAdminStatus = trafficNode.GenericAdminStatus,
                           SpecificOperStatus = trafficNode.SpecificOperStatus,
                           SpecificJuniperReRole = trafficNode.SpecificJuniperReRole,
                           SpecificCiscoRedunMbrMode = trafficNode.SpecificCiscoRedunMbrMode,
                           ResourceDisplaySpeed = trafficNode.ResourceDisplaySpeed, 
                           ResourceAPIfStatus = trafficNode.ResourceAPIfStatus, 
                           Group = trafficNode.Group, 
                           ResourceAPIfType = trafficNode.ResourceAPIfType, 
                           ResourceSysName = trafficNode.ResourceSysName, 
                           ResourceAPIfName = trafficNode.ResourceAPIfName, 
                           ResourceName = trafficNode.ResourceName, 
                           ResourceLabel = trafficNode.ResourceLabel,
                           NodeType = trafficNode.NodeType
                       };
        }

        /// <summary>
        /// The save in complete csv.
        /// </summary>
        /// <param name="trafficNodes">
        /// The traffic nodes.
        /// </param>
        /// <param name="fileName">
        /// The file name.
        /// </param>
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

                Logger.Debug("SaveUnCompleteCsv: {0},with # rows: {1}".FormatString(fileName, emptyList.Count()));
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

        /// <summary>
        /// The to traffic log in complete.
        /// </summary>
        /// <param name="trafficNodes">
        /// The traffic nodes.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public static List<TrafficInComplete> ToTrafficLogInComplete(this TrafficNodes trafficNodes)
        {
            return trafficNodes.Select(raw => raw.ToTrafficLogInComplete()).ToList();
        }

        /// <summary>
        /// The to traffic log raw format.
        /// </summary>
        /// <param name="trafficNode">
        /// The traffic node.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficLogRawFormat"/>.
        /// </returns>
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
                           UniversalOutboundErrorPDU =
                               trafficNode.UniversalOutboundErrorPDU.ToString(), 
                           UniversalThroughputInboundBPS =
                               trafficNode.UniversalThroughputInboundBPS.ToString(), 
                           UniversalThroughputOutboundBPS =
                               trafficNode.UniversalThroughputOutboundBPS.ToString(), 
                           JuniperUtilAvgCpu = trafficNode.JuniperUtilAvgCpu.ToString(), 
                           JuniperUtilAvgMem = trafficNode.JuniperUtilAvgMem.ToString(), 
                           JuniperFlowsAvgCurrent = trafficNode.JuniperFlowsAvgCurrent.ToString(), 
                           GenericUptime = trafficNode.GenericUptime,
                           GenericAdminStatus = trafficNode.GenericAdminStatus,
                           SpecificOperStatus = trafficNode.SpecificOperStatus,
                           SpecificJuniperReRole = trafficNode.SpecificJuniperReRole,
                           SpecificCiscoRedunMbrMode = trafficNode.SpecificCiscoRedunMbrMode,
                           ResourceDisplaySpeed = trafficNode.ResourceDisplaySpeed, 
                           ResourceAPIfStatus = trafficNode.ResourceAPIfStatus, 
                           ResourceAPIfType = trafficNode.ResourceAPIfType, 
                           ResourceSysName = trafficNode.ResourceSysName, 
                           ResourceAPIfName = trafficNode.ResourceAPIfName, 
                           ResourceName = trafficNode.ResourceName, 
                           ResourceLabel = trafficNode.ResourceLabel,
                           NodeType = trafficNode.NodeType
                       };
        }

        /// <summary>
        /// The to traffic log radom raw.
        /// </summary>
        /// <param name="trafficNode">
        /// The traffic node.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficLogRawFormat"/>.
        /// </returns>
        public static TrafficLogRawFormat ToTrafficLogRadomRaw(this TrafficNode trafficNode)
        {
            return new TrafficLogRawFormat
                       {
                           Group = trafficNode.Group, 
                           Id = trafficNode.NetworkNodeId, 
                           Time = DateTime.Now.ToString("O"), 
                           CpuLoading = Rand.NextDouble(0, 100).ToString(), 
                           MemoryLoading = Rand.NextDouble(0, 100).ToString(), 
                           InterfaceInboundPPS = Rand.NextDouble(0, int.MaxValue / 2).ToString(), 
                           InterfaceOutboundPPS = Rand.NextDouble(0, int.MaxValue / 2).ToString(), 
                           UniversalInboundErrorPDU = Rand.NextDouble(0, int.MaxValue / 2).ToString(), 
                           UniversalOutboundErrorPDU = Rand.NextDouble(0, int.MaxValue / 2).ToString(), 
                           UniversalThroughputInboundBPS =
                               Rand.NextDouble(0, int.MaxValue / 2).ToString(), 
                           UniversalThroughputOutboundBPS =
                               Rand.NextDouble(0, int.MaxValue / 2).ToString(), 
                           JuniperUtilAvgCpu = Rand.NextDouble(0, 100).ToString(), 
                           JuniperUtilAvgMem = Rand.NextDouble(0, 100).ToString(), 
                           JuniperFlowsAvgCurrent = Rand.NextDouble(0, int.MaxValue / 2).ToString(), 
                           GenericUptime = trafficNode.GenericUptime,
                           GenericAdminStatus = trafficNode.GenericAdminStatus,
                           SpecificOperStatus = trafficNode.SpecificOperStatus,
                           SpecificJuniperReRole = trafficNode.SpecificJuniperReRole,
                           SpecificCiscoRedunMbrMode = trafficNode.SpecificCiscoRedunMbrMode,
                           ResourceDisplaySpeed = trafficNode.ResourceDisplaySpeed, 
                           ResourceAPIfStatus = trafficNode.ResourceAPIfStatus, 
                           ResourceAPIfType = trafficNode.ResourceAPIfType, 
                           ResourceSysName = trafficNode.ResourceSysName, 
                           ResourceAPIfName = trafficNode.ResourceAPIfName, 
                           ResourceName = trafficNode.ResourceName, 
                           ResourceLabel = trafficNode.ResourceLabel
                       };
        }

        /// <summary>
        /// The save to csv.
        /// </summary>
        /// <param name="rawList">
        /// The raw list.
        /// </param>
        /// <param name="fileName">
        /// The file name.
        /// </param>
        public static void SaveToCsv(this List<TrafficLogRawFormat> rawList, string fileName)
        {
            try
            {
                Logger.Info("SaveToCsv: {0},with # rows: {1}".FormatString(fileName, rawList.Count()));
                var textWriter = File.CreateText(fileName);
                var csvWriter = new CsvWriter(textWriter);
                csvWriter.WriteRecords(rawList);
            }
            catch (Exception exp)
            {
                Logger.Error("SaveToCsv Error ", exp);
            }
        }

        /// <summary>
        /// The to traffic log raw formats.
        /// </summary>
        /// <param name="trafficNodes">
        /// The traffic nodes.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public static List<TrafficLogRawFormat> ToTrafficLogRawFormats(this TrafficNodes trafficNodes)
        {
            return trafficNodes.Select(raw => raw.ToTrafficLogRawFormat()).ToList();
        }

        /// <summary>
        /// The to traffic log raw random formats.
        /// </summary>
        /// <param name="trafficNodes">
        /// The traffic nodes.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public static List<TrafficLogRawFormat> ToTrafficLogRawRandomFormats(this TrafficNodes trafficNodes)
        {
            return trafficNodes.Select(raw => raw.ToTrafficLogRadomRaw()).ToList();
        }

        /// <summary>
        /// The get simulate traffic raw.
        /// </summary>
        /// <param name="trafficNodes">
        /// The traffic nodes.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficLogRawFormat"/>.
        /// </returns>
        public static TrafficLogRawFormat GetSimulateTrafficRaw(this TrafficNodes trafficNodes)
        {
            var trafficNode = trafficNodes.ElementAt(Rand.Next(trafficNodes.Count()));

            // "遠傳電信~Major Nodes~F1_Data_MPLS~FKHPE.JRT001",FKHPE.JRT001_If<13>
            // ,2014-03-11T15:00:00.0+0800,,0.0,,0.0,,1075.370049339912,100000000,up:up,propVirtual,"""FKHPE.JRT001.RE0""","""fxp0.0""",FKHPE.JRT001_If<13>,"FKHPE_IF: 13 ""100 Mbps"" ""fxp0.0 """
            var rawTrafficLog = new TrafficLogRawFormat
                                    {
                                        Group = trafficNode.Group, 
                                        Id = trafficNode.NetworkNodeId, 
                                        Time = DateTime.Now.ToString("O"), 
                                        CpuLoading = Rand.NextDouble(0, 100).ToString(), 
                                        MemoryLoading = Rand.NextDouble(0, 100).ToString(), 
                                        InterfaceInboundPPS =
                                            Rand.NextDouble(0, int.MaxValue / 2).ToString(), 
                                        InterfaceOutboundPPS =
                                            Rand.NextDouble(0, int.MaxValue / 2).ToString(), 
                                        UniversalInboundErrorPDU =
                                            Rand.NextDouble(0, int.MaxValue / 2).ToString(), 
                                        UniversalOutboundErrorPDU =
                                            Rand.NextDouble(0, int.MaxValue / 2).ToString(), 
                                        UniversalThroughputInboundBPS =
                                            Rand.NextDouble(0, int.MaxValue / 2).ToString(), 
                                        UniversalThroughputOutboundBPS =
                                            Rand.NextDouble(0, int.MaxValue / 2).ToString(), 
                                        JuniperUtilAvgCpu = Rand.NextDouble(0, 100).ToString(), 
                                        JuniperUtilAvgMem = Rand.NextDouble(0, 100).ToString(), 
                                        JuniperFlowsAvgCurrent =
                                            Rand.NextDouble(0, int.MaxValue / 2).ToString(), 
                                        GenericUptime =  trafficNode.GenericUptime,
                                        GenericAdminStatus = trafficNode.GenericAdminStatus,
                                        SpecificOperStatus = trafficNode.SpecificOperStatus,
                                        SpecificJuniperReRole = trafficNode.SpecificJuniperReRole,
                                        SpecificCiscoRedunMbrMode = trafficNode.SpecificCiscoRedunMbrMode,
                                        ResourceDisplaySpeed = trafficNode.ResourceDisplaySpeed, 
                                        ResourceAPIfStatus = trafficNode.ResourceAPIfStatus, 
                                        ResourceAPIfType = trafficNode.ResourceAPIfType, 
                                        ResourceSysName = trafficNode.ResourceSysName, 
                                        ResourceAPIfName = trafficNode.ResourceAPIfName, 
                                        ResourceName = trafficNode.ResourceName, 
                                        ResourceLabel = trafficNode.ResourceLabel,
                                        NodeType = trafficNode.NodeType
                                    };
            return rawTrafficLog;
        }

        /// <summary>
        /// The get traffic node members from label.
        /// </summary>
        /// <param name="trafficNodes">
        /// The traffic nodes.
        /// </param>
        /// <param name="trafficLabel">
        /// The traffic label.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public static List<string> GetTrafficNodeMembersFromLabel(this TrafficNodes trafficNodes, string trafficLabel)
        {
            if (trafficLabel.Match(@".*<\d+-\d+>"))
            {
                var node = trafficLabel.RegReplace("<.*?>", string.Empty);
                var fromid = trafficLabel.RegReplace(@".*<(\d+)-.*", "$1").ToInt32();
                var toid = trafficLabel.RegReplace(@".*<.*-(.\d+)>", "$1").ToInt32();
                Logger.Debug(
                    "GetTrafficNodeMembersFromLabel: Node: {0}  From: {1} To: {2}".FormatString(node, fromid, toid));
                var labeledNodes =
                    trafficNodes.Where(
                        s =>
                        s.NetworkNodeId.Contains(node) && s.NetworkNodeId.GetTrafficNodeId() >= fromid
                        && s.NetworkNodeId.GetTrafficNodeId() <= toid)
                        .Select(s => s.NetworkNodeId)
                        .OrderBy(o => o)
                        .ToList();
                return labeledNodes;
            }

            return new List<string>();
        }

        /// <summary>
        /// The get traffic node id.
        /// </summary>
        /// <param name="trafficNodeId">
        /// The traffic node id.
        /// </param>
        /// <returns>
        /// The <see cref="int"/>.
        /// </returns>
        public static int GetTrafficNodeId(this string trafficNodeId)
        {
            return trafficNodeId.RegReplace(@".*<(\d+)>", "$1").Convert<int>();
        }

        /// <summary>
        /// The label traffic node split.
        /// </summary>
        /// <param name="strList">
        /// The str list.
        /// </param>
        /// <param name="splitNumber">
        /// The split number.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public static List<LabeledString> LabelTrafficNodeSplit(this List<string> strList, int splitNumber = 50)
        {
            // http://stackoverflow.com/questions/21283581/how-to-group-list-and-split-every-n-records
            // http://stackoverflow.com/questions/860305/how-to-use-linq-to-group-every-n-number-of-rows
            if (strList.IsNull())
            {
                return new List<LabeledString>();
            }

            var labeledList =
                strList.OrderBy(o => o.RegReplace(@"<(.*)>", string.Empty))
                    .ThenBy(o => o.RegReplace(@".*?<(.*)>", "$1").ToInteger())
                    .GroupBy(g => g.RegReplace(@"<(.*)>", string.Empty))
                    .SelectMany(
                        sm =>
                        sm.Select((v, i) => new { Value = v, Index = i })
                            .GroupBy(x => new { Index = x.Index / splitNumber })
                            .Select(
                                s =>
                                new LabeledString
                                    {
                                        Label =
                                            "{0}<{1}-{2}>".FormatString(
                                                s.First().Value.RegReplace(@"<(.*)>", string.Empty), 
                                                s.First().Value.RegReplace(@".*?<(.*)>", "$1"), 
                                                s.Last().Value.RegReplace(@".*?<(.*)>", "$1")), 
                                        Count = s.Count(), 
                                        Members = s.Select(m => m.Value).ToList()
                                    }))
                    .ToList();

            return labeledList;
        }

        /// <summary>
        /// The get summary analysis.
        /// </summary>
        /// <param name="trafficNodes">
        /// The traffic nodes.
        /// </param>
        /// <returns>
        /// The <see cref="SummaryAnalysis"/>.
        /// </returns>
        public static SummaryAnalysis GetSummaryAnalysis(this TrafficNodes trafficNodes)
        {
            return trafficNodes.ToList().GetSummaryAnalysis();
        }

        /// <summary>
        /// The get summary analysis.
        /// </summary>
        /// <param name="trafficNodes">
        /// The traffic nodes.
        /// </param>
        /// <returns>
        /// The <see cref="SummaryAnalysis"/>.
        /// </returns>
        public static SummaryAnalysis GetSummaryAnalysis(this List<TrafficNode> trafficNodes)
        {
            var summaryAnalysis = new SummaryAnalysis();

            summaryAnalysis.TrafficNodeAnalysis = new AnalysisValue
                                                      {
                                                          SampleCount = (uint)trafficNodes.Count, 
                                                          CompleteCase = (uint)trafficNodes.GetEmptyValue().Count, 
                                                          TimeRange =
                                                              new DateRange(
                                                              trafficNodes.Min(t => t.Time), 
                                                              trafficNodes.Max(t => t.Time))
                                                      };
            summaryAnalysis.CpuLoadingAnalysis = trafficNodes.Select(n => n.CpuLoading).ToList().GetAnalysisData();
            summaryAnalysis.MemoryLoadingAnalysis = trafficNodes.Select(n => n.MemoryLoading).ToList().GetAnalysisData();
            summaryAnalysis.InterfaceInboundPPSAnalysis =
                trafficNodes.Select(n => n.InterfaceInboundPPS).ToList().GetAnalysisData();
            summaryAnalysis.InterfaceInboundPPSAnalysis.SampleCount = summaryAnalysis.TrafficNodeAnalysis.SampleCount;
            summaryAnalysis.InterfaceInboundPPSAnalysis.TimeRange = summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            summaryAnalysis.InterfaceOutboundPPSAnalysis =
                trafficNodes.Select(n => n.InterfaceOutboundPPS).ToList().GetAnalysisData();
            summaryAnalysis.InterfaceOutboundPPSAnalysis.SampleCount = summaryAnalysis.TrafficNodeAnalysis.SampleCount;
            summaryAnalysis.InterfaceOutboundPPSAnalysis.TimeRange = summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            summaryAnalysis.UniversalInboundErrorPDUAnalysis =
                trafficNodes.Select(n => n.UniversalInboundErrorPDU).ToList().GetAnalysisData();
            summaryAnalysis.UniversalInboundErrorPDUAnalysis.SampleCount = summaryAnalysis.TrafficNodeAnalysis.SampleCount;
            summaryAnalysis.UniversalInboundErrorPDUAnalysis.TimeRange = summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            summaryAnalysis.UniversalOutboundErrorPDUAnalysis =
                trafficNodes.Select(n => n.UniversalOutboundErrorPDU).ToList().GetAnalysisData();
            summaryAnalysis.UniversalOutboundErrorPDUAnalysis.SampleCount = summaryAnalysis.TrafficNodeAnalysis.SampleCount;
            summaryAnalysis.UniversalOutboundErrorPDUAnalysis.TimeRange = summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            summaryAnalysis.UniversalThroughputInboundBPSAnalysis =
                trafficNodes.Select(n => n.UniversalThroughputInboundBPS).ToList().GetAnalysisData();
            summaryAnalysis.UniversalThroughputInboundBPSAnalysis.SampleCount = summaryAnalysis.TrafficNodeAnalysis.SampleCount;
            summaryAnalysis.UniversalThroughputInboundBPSAnalysis.TimeRange =
                summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            summaryAnalysis.UniversalThroughputOutboundBPSAnalysis =
                trafficNodes.Select(n => n.UniversalThroughputOutboundBPS).ToList().GetAnalysisData();
            summaryAnalysis.UniversalThroughputOutboundBPSAnalysis.SampleCount = summaryAnalysis.TrafficNodeAnalysis.SampleCount;
            summaryAnalysis.UniversalThroughputOutboundBPSAnalysis.TimeRange =
                summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            summaryAnalysis.JuniperUtilCpuAnalysis =
                trafficNodes.Select(n => n.JuniperUtilAvgCpu).ToList().GetAnalysisData();
            summaryAnalysis.JuniperUtilCpuAnalysis.SampleCount = summaryAnalysis.TrafficNodeAnalysis.SampleCount;
            summaryAnalysis.JuniperUtilCpuAnalysis.TimeRange = summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            summaryAnalysis.JuniperUtilMemAnalysis =
                trafficNodes.Select(n => n.JuniperUtilAvgMem).ToList().GetAnalysisData();
            summaryAnalysis.JuniperUtilMemAnalysis.SampleCount = summaryAnalysis.TrafficNodeAnalysis.SampleCount;
            summaryAnalysis.JuniperUtilMemAnalysis.TimeRange = summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            summaryAnalysis.JuniperFlowsCurrentAnalysis =
                trafficNodes.Select(n => n.JuniperFlowsAvgCurrent).ToList().GetAnalysisData();
            summaryAnalysis.JuniperFlowsCurrentAnalysis.SampleCount = summaryAnalysis.TrafficNodeAnalysis.SampleCount;
            summaryAnalysis.JuniperFlowsCurrentAnalysis.TimeRange = summaryAnalysis.TrafficNodeAnalysis.TimeRange;

            return summaryAnalysis;
        }

        /// <summary>
        /// The group summary.
        /// </summary>
        /// <param name="nodeList">
        /// The node list.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public static List<TrafficGroupView> GroupSummary(this TrafficNodes nodeList)
        {
            return nodeList.GroupSummary(new TrafficFilter());
        }

        /// <summary>
        /// The group summary.
        /// </summary>
        /// <param name="nodeList">
        /// The node list.
        /// </param>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public static List<TrafficGroupView> GroupSummary(this TrafficNodes nodeList, TrafficFilter filter)
        {
            return
                nodeList.Filter(filter)
                    .GroupBy(g => g.GroupId)
                    .Select(
                        g =>
                        new TrafficGroupView
                            {
                                GroupId = g.Key, 
                                Group = g.Last().Group, 
                                CpuLoading = g.Select(nu => nu.CpuLoading).AvgNodes() ?? -1, 
                                MemoryLoading = g.Select(nu => nu.MemoryLoading).AvgNodes() ?? -1, 
                                InterfaceInboundPPS =
                                    g.Select(nu => nu.InterfaceInboundPPS).SumNodes() ?? -1, 
                                InterfaceOutboundPPS =
                                    g.Select(nu => nu.InterfaceOutboundPPS).SumNodes() ?? -1, 
                                UniversalInboundErrorPDU =
                                    g.Select(nu => nu.UniversalInboundErrorPDU).SumNodes() ?? -1, 
                                UniversalThroughputInboundBPS =
                                    g.Select(nu => nu.UniversalThroughputInboundBPS).SumNodes() ?? -1, 
                                UniversalThroughputOutboundBPS =
                                    g.Select(nu => nu.UniversalThroughputOutboundBPS).SumNodes() ?? -1, 
                                JuniperUtilAvgCpu = g.Select(nu => nu.JuniperUtilAvgCpu).AvgNodes() ?? -1, 
                                JuniperUtilAvgMem = g.Select(nu => nu.JuniperUtilAvgMem).AvgNodes() ?? -1, 
                                JuniperFlowsAvgCurrent =
                                    g.Select(nu => nu.JuniperFlowsAvgCurrent).SumNodes() ?? -1, 
                                Time = g.Last().Time, 
                                SummaryAnalysis = g.Select(n => n).ToList().GetSummaryAnalysis(), 
                                NetworkNodeList = g.Select(s => s.NetworkNodeId).ToList()
                            })
                    .ToList();
        }

        /// <summary>
        /// The get empty value.
        /// </summary>
        /// <param name="nodeLists">
        /// The node lists.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficNodes"/>.
        /// </returns>
        public static TrafficNodes GetEmptyValue(this List<TrafficNode> nodeLists)
        {
            return nodeLists.ToTrafficNodes().GetEmptyValue(new TrafficFilter());
        }

        /// <summary>
        /// The get empty value.
        /// </summary>
        /// <param name="nodeLists">
        /// The node lists.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficNodes"/>.
        /// </returns>
        public static TrafficNodes GetEmptyValue(this TrafficNodes nodeLists)
        {
            return nodeLists.GetEmptyValue(new TrafficFilter());
        }

        /// <summary>
        /// The get empty value.
        /// </summary>
        /// <param name="nodeLists">
        /// The node lists.
        /// </param>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficNodes"/>.
        /// </returns>
        public static TrafficNodes GetEmptyValue(this TrafficNodes nodeLists, TrafficFilter filter)
        {
            return
                nodeLists.Filter(filter)
                    .Where(
                        n =>
                        n.InterfaceInboundPPS.IsNull() || n.InterfaceInboundPPS < 0 
                        || n.InterfaceOutboundPPS.IsNull() || n.InterfaceOutboundPPS < 0 
                        || n.UniversalInboundErrorPDU.IsNull() || n.UniversalInboundErrorPDU < 0 
                        || n.UniversalOutboundErrorPDU.IsNull() || n.UniversalOutboundErrorPDU < 0 
                        || n.UniversalThroughputInboundBPS.IsNull() || n.UniversalThroughputInboundBPS < 0 
                        || n.UniversalThroughputOutboundBPS.IsNull() || n.UniversalThroughputOutboundBPS < 0 
                        || n.CpuLoading.IsNull() || n.CpuLoading < 0
                        || n.MemoryLoading.IsNull() || n.MemoryLoading < 0 || n.Group.IsEmpty()
                        || n.JuniperFlowsAvgCurrent.IsNull()|| n.JuniperFlowsAvgCurrent < 0 
                        || n.JuniperFlowsAvgCurrent.IsNull() || n.JuniperFlowsAvgCurrent <0 
                        || n.JuniperUtilAvgCpu.IsNull() || n.JuniperUtilAvgCpu < 0 
                        || n.JuniperUtilAvgMem.IsNull() || n.JuniperUtilAvgMem <0
                        || n.GenericUptime.IsEmpty() || n.GenericAdminStatus.IsEmpty()
                        || n.SpecificOperStatus.IsEmpty() || n.SpecificJuniperReRole.IsEmpty() || n.SpecificCiscoRedunMbrMode.IsEmpty()
                        || n.ResourceDisplaySpeed.IsEmpty() || n.ResourceAPIfStatus.IsEmpty()
                        || n.ResourceAPIfType.IsEmpty() || n.ResourceSysName.IsEmpty() || n.ResourceAPIfName.IsEmpty()
                        || n.ResourceName.IsEmpty() || n.ResourceLabel.IsEmpty()
                        || n.NodeType.IsEmpty()
                        )
                    .ToList()
                    .ToTrafficNodes();
        }

        /// <summary>
        /// The filter.
        /// </summary>
        /// <param name="nodeList">
        /// The node list.
        /// </param>
        /// <param name="filter">
        /// The filter.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficNodes"/>.
        /// </returns>
        public static TrafficNodes Filter(this TrafficNodes nodeList, TrafficFilter filter)
        {
            try
            {
                if (filter.IsEmpty())
                {
                    // Logger.Debug("Filter: No Filter return All.");
                    // no filter Return all.
                    return nodeList;
                }

                // var searchFilter = filter.Clone();
                // var memoryNodes = TrafficNodesMemories.GetNodes(searchFilter);
                // if (memoryNodes.Any())
                // {
                // Logger.Debug("Filter: Return from Memory Filter");
                // return memoryNodes;
                // }
                if (!filter.GroupId.IsEmpty() && !filter.GroupId.Trim().IsEmpty())
                {
                    filter.GroupIds.AddRange(filter.GroupId.Trim().Split(filter.SplitBy));
                }

                if (!filter.NetworkNodeId.IsEmpty() && !filter.NetworkNodeId.Trim().IsEmpty())
                {
                    filter.NetworkNodeIds.AddRange(filter.NetworkNodeId.Trim().Split(filter.SplitBy));

                    // Add Label Nodes
                    filter.NetworkNodeIds.AddRange(nodeList.GetTrafficNodeMembersFromLabel(filter.NetworkNodeId));
                }

                var filterNode =
                    nodeList.Where(
                        n =>
                        (!filter.NetworkNodeIds.Any()
                         || filter.NetworkNodeIds.Any(
                             f => n.NetworkNodeId.Contains(f, StringComparison.OrdinalIgnoreCase))) &&

                        // filter.NetworkNodeIds.Any(f => n.NetworkNodeId.IndexOf(f,StringComparison.OrdinalIgnoreCase) >=0 )) &&
                        // filter.NetworkNodeIds.Any(f => n.NetworkNodeId.ToLower().Contains(f.ToLower()))) &&
                        (!filter.GroupIds.Any()
                         || filter.GroupIds.Any(f => n.GroupId.Contains(f, StringComparison.OrdinalIgnoreCase))) &&

                        // filter.GroupIds.Any(f => n.GroupId.IndexOf(f, StringComparison.OrdinalIgnoreCase) >=0 )) &&
                        // filter.GroupIds.Any(f => n.GroupId.ToLower().Contains(f.ToLower()))) &&
                        (filter.Group.IsEmpty()
                         || (n.Group ?? string.Empty).ToLower().Contains((filter.Group ?? string.Empty).ToLower()))
                        && (filter.ResourceDisplaySpeed.IsEmpty()
                            || (n.ResourceDisplaySpeed ?? string.Empty).ToLower()
                                   .Contains((filter.ResourceDisplaySpeed ?? string.Empty).ToLower()))
                        && (filter.ResourceAPIfStatus.IsEmpty()
                            || (n.ResourceAPIfStatus ?? string.Empty).ToLower()
                                   .Contains((filter.ResourceAPIfStatus ?? string.Empty).ToLower()))
                        && (filter.ResourceAPIfType.IsEmpty()
                            || (n.ResourceAPIfType ?? string.Empty).ToLower()
                                   .Contains((filter.ResourceAPIfType ?? string.Empty).ToLower()))
                        && (filter.ResourceSysName.IsEmpty()
                            || (n.ResourceSysName ?? string.Empty).ToLower()
                                   .Contains((filter.ResourceSysName ?? string.Empty).ToLower()))
                        && (filter.ResourceAPIfName.IsEmpty()
                            || (n.ResourceAPIfName ?? string.Empty).ToLower()
                                   .Contains((filter.ResourceAPIfName ?? string.Empty).ToLower()))
                        && (filter.ResourceName.IsEmpty()
                            || (n.ResourceName ?? string.Empty).ToLower()
                                   .Contains((filter.ResourceName ?? string.Empty).ToLower()))
                        && (filter.ResourceLabel.IsEmpty()
                            || (n.ResourceLabel ?? string.Empty).ToLower()
                                   .Contains((filter.ResourceLabel ?? string.Empty).ToLower()))
                        && (filter.GenericUptime.IsEmpty()
                            || (n.GenericUptime ?? string.Empty).ToLower()
                                   .Contains((filter.GenericUptime ?? string.Empty).ToLower()))
                        && (filter.GenericAdminStatus.IsEmpty()
                            || (n.GenericAdminStatus ?? string.Empty).ToLower()
                                   .Contains((filter.GenericAdminStatus ?? string.Empty).ToLower()))
                        && (filter.SpecificOperStatus.IsEmpty()
                            || (n.SpecificOperStatus ?? string.Empty).ToLower()
                                   .Contains((filter.SpecificOperStatus ?? string.Empty).ToLower()))
                        && (filter.SpecificJuniperReRole.IsEmpty()
                            || (n.SpecificJuniperReRole ?? string.Empty).ToLower()
                                   .Contains((filter.SpecificJuniperReRole ?? string.Empty).ToLower()))
                        && (filter.SpecificCiscoRedunMbrMode.IsEmpty()
                            || (n.SpecificCiscoRedunMbrMode ?? string.Empty).ToLower()
                                   .Contains((filter.SpecificCiscoRedunMbrMode ?? string.Empty).ToLower()))
                        && (filter.NodeType.IsEmpty()
                            || (n.NodeType ?? string.Empty).ToLower()
                                   .Contains((filter.NodeType ?? string.Empty).ToLower()))
                        && (filter.TimeRange.IsNull() || filter.TimeRange.ToTimeRange().HasInside(n.Time))
                        && (filter.RetrievalDateTimeRange.IsNull()
                            || filter.RetrievalDateTimeRange.ToTimeRange().HasInside(n.RetrievalDateTime))
                        && (filter.CpuLoadingRange.IsNull() || filter.CpuLoadingRange.Includes(n.CpuLoading))
                        && (filter.MemoryLoadingRange.IsNull() || filter.MemoryLoadingRange.Includes(n.MemoryLoading))
                        && (filter.InterfaceInboundPPSRange.IsNull()
                            || filter.InterfaceInboundPPSRange.Includes(n.InterfaceInboundPPS))
                        && (filter.InterfaceOutboundPPSRange.IsNull()
                            || filter.InterfaceOutboundPPSRange.Includes(n.InterfaceOutboundPPS))
                        && (filter.UniversalInboundErrorPDURange.IsNull()
                            || filter.UniversalInboundErrorPDURange.Includes(n.UniversalInboundErrorPDU))
                        && (filter.UniversalOutboundErrorPDURange.IsNull()
                            || filter.UniversalOutboundErrorPDURange.Includes(n.UniversalOutboundErrorPDU))
                        && (filter.UniversalThroughputInboundBPSRange.IsNull()
                            || filter.UniversalThroughputInboundBPSRange.Includes(n.UniversalThroughputInboundBPS))
                        && (filter.UniversalThroughputOutboundBPSRange.IsNull()
                            || filter.UniversalThroughputOutboundBPSRange.Includes(n.UniversalThroughputOutboundBPS))
                        && (filter.JuniperUtilAvgCpuRange.IsNull() || filter.JuniperUtilAvgCpuRange.Includes(n.JuniperUtilAvgCpu))
                        && (filter.JuniperUtilAvgMemRange.IsNull() || filter.JuniperUtilAvgMemRange.Includes(n.JuniperUtilAvgMem))
                        && (filter.JuniperFlowsAvgCurrentRange.IsNull()
                            || filter.JuniperFlowsAvgCurrentRange.Includes(n.JuniperFlowsAvgCurrent)))
                        .ToList()
                        .ToTrafficNodes();

                // Logger.Debug("Filter: Save to Memory Filter");
                // TrafficNodesMemories.SaveMemory(searchFilter, filterNode);
                return filterNode;
            }
            catch (Exception exp)
            {
                Logger.Error("Filter: TrafficNodes Filter Error", exp);
                return new TrafficNodes();
            }
        }

        /// <summary>
        /// The to traffic node.
        /// </summary>
        /// <param name="rawFormat">
        /// The raw format.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficNode"/>.
        /// </returns>
        public static TrafficNode ToTrafficNode(this TrafficLogRawFormat rawFormat)
        {
            // return Mapper.Map<TrafficLogRawFormat, TrafficNode>(rawFormat);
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
                           UniversalThroughputInboundBPS =
                               rawFormat.UniversalThroughputInboundBPS.TryGetDouble(), 
                           UniversalThroughputOutboundBPS =
                               rawFormat.UniversalThroughputOutboundBPS.TryGetDouble(), 
                           JuniperUtilAvgCpu = rawFormat.JuniperUtilAvgCpu.TryGetDouble(), 
                           JuniperUtilAvgMem = rawFormat.JuniperUtilAvgMem.TryGetDouble(), 
                           JuniperFlowsAvgCurrent = rawFormat.JuniperFlowsAvgCurrent.TryGetDouble(), 
                           GenericUptime = rawFormat.GenericUptime,
                           GenericAdminStatus = rawFormat.GenericAdminStatus,
                           SpecificJuniperReRole = rawFormat.SpecificJuniperReRole,
                           SpecificCiscoRedunMbrMode = rawFormat.SpecificCiscoRedunMbrMode,
                           SpecificOperStatus = rawFormat.SpecificOperStatus,
                           NodeType = rawFormat.NodeType,
                           RetrievalDateTime = DateTime.Now
                       };
        }

        /// <summary>
        /// The to group by node id.
        /// </summary>
        /// <param name="trafficNodesList">
        /// The traffic nodes list.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficNodes"/>.
        /// </returns>
        public static TrafficNodes ToGroupByNodeId(this List<TrafficNodes> trafficNodesList)
        {
            var trafficNodes = new TrafficNodes();
            foreach (var nodes in trafficNodesList)
            {
                trafficNodes.AddRange(nodes);
            }

            return trafficNodes.ToGroupByNodeId();
        }

        /// <summary>
        /// The to traffic nodes.
        /// </summary>
        /// <param name="listNode">
        /// The list node.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficNodes"/>.
        /// </returns>
        public static TrafficNodes ToTrafficNodes(this List<TrafficNode> listNode)
        {
            var trafficNodes = new TrafficNodes();
            trafficNodes.AddRange(listNode);
            return trafficNodes;
        }

        /// <summary>
        /// The to traffic node.
        /// </summary>
        /// <param name="rawFormat">
        /// The raw format.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="T"/>.
        /// </returns>
        [Obsolete]
        public static T ToTrafficNode<T>(this IEnumerable<TrafficLogRawFormat> rawFormat)
        {
            return Mapper.Map<List<TrafficLogRawFormat>, T>(rawFormat.ToList());
        }

        /// <summary>
        /// The to group by node id.
        /// </summary>
        /// <param name="trafficNodes">
        /// The traffic nodes.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficNodes"/>.
        /// </returns>
        public static TrafficNodes ToGroupByNodeId(this List<TrafficNode> trafficNodes)
        {
            try
            {
                // var thisSpan = Stopwatch.StartNew();
                if (trafficNodes.IsNotNull() && trafficNodes.Any())
                {
                    var groupNodes =
                        trafficNodes.GroupBy(g => g.NetworkNodeId)
                            .Select(
                                n =>
                                new TrafficNode
                                    {
                                        Group = n.Last().Group, 
                                        GroupId = n.Last().GroupId, 
                                        NetworkNodeId = n.Key, 
                                        CpuLoading = n.Select(a => a.CpuLoading).AvgNodes(), 
                                        MemoryLoading = n.Select(a => a.MemoryLoading).AvgNodes(), 
                                        InterfaceInboundPPS = n.Select(a => a.InterfaceInboundPPS).SumNodes(), 
                                        InterfaceOutboundPPS =
                                            n.Select(a => a.InterfaceOutboundPPS).SumNodes(), 
                                        UniversalInboundErrorPDU =
                                            n.Select(a => a.UniversalInboundErrorPDU).SumNodes(), 
                                        UniversalOutboundErrorPDU =
                                            n.Select(x => x.UniversalOutboundErrorPDU).SumNodes(), 
                                        UniversalThroughputInboundBPS =
                                            n.Select(a => a.UniversalThroughputInboundBPS).SumNodes(), 
                                        UniversalThroughputOutboundBPS =
                                            n.Select(a => a.UniversalThroughputOutboundBPS).SumNodes(), 
                                        JuniperUtilAvgCpu = n.Select(a => a.JuniperUtilAvgCpu).AvgNodes(), 
                                        JuniperUtilAvgMem = n.Select(a => a.JuniperUtilAvgMem).AvgNodes(), 
                                        JuniperFlowsAvgCurrent =
                                            n.Select(a => a.JuniperFlowsAvgCurrent).SumNodes(), 
                                        GenericUptime = n.Last().GenericUptime,
                                        GenericAdminStatus = n.Last().GenericAdminStatus,
                                        SpecificOperStatus = n.Last().SpecificOperStatus,
                                        SpecificJuniperReRole = n.Last().SpecificJuniperReRole,
                                        SpecificCiscoRedunMbrMode = n.Last().SpecificCiscoRedunMbrMode,
                                        Time = n.Last().Time, 
                                        ResourceDisplaySpeed = n.Last().ResourceDisplaySpeed, 
                                        ResourceAPIfStatus = n.Last().ResourceAPIfStatus, 
                                        ResourceAPIfType = n.Last().ResourceAPIfType, 
                                        ResourceSysName = n.Last().ResourceSysName, 
                                        ResourceAPIfName = n.Last().ResourceAPIfName, 
                                        ResourceName = n.Last().ResourceName, 
                                        ResourceLabel = n.Last().ResourceLabel,
                                        NodeType = n.Last().NodeType
                                    })
                            .ToList();

                    // thisSpan.Stop();
                    // Logger.Info("ToGroupByNodeId span : {0}".FormatString(thisSpan.Elapsed.ToFriendlyDisplay()));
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

        /// <summary>
        /// The avg nodes.
        /// </summary>
        /// <param name="list">
        /// The list.
        /// </param>
        /// <returns>
        /// The <see cref="double?"/>.
        /// </returns>
        public static double? AvgNodes(this IEnumerable<double?> list)
        {
            var vals = list.ToList();
            if (vals.All(n => n < 0 || n.IsNull()))
            {
                return -1;
            }
            var avg = vals.Where(v => v > -1).Average(x => x);
            if (avg < 0)
            {
                
            }
            return avg;
        }

        /// <summary>
        /// The sum nodes.
        /// </summary>
        /// <param name="list">
        /// The list.
        /// </param>
        /// <returns>
        /// The <see cref="double?"/>.
        /// </returns>
        public static double? SumNodes(this IEnumerable<double?> list)
        {
            var vals = list.ToList();
            if (vals.All(n => n < 0 || n.IsNull()))
            {
                return -1;
            }

            return vals.Where(v => v > -1).Sum(x => x) ?? -1;
        }

        /// <summary>
        /// The to traffic node by id.
        /// </summary>
        /// <param name="rawDataList">
        /// The raw data list.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficNodes"/>.
        /// </returns>
        [Obsolete("Use ")]
        public static TrafficNodes ToTrafficNodeById(this IEnumerable<TrafficLogRawFormat> rawDataList)
        {
            try
            {
                // var thisSpan = Stopwatch.StartNew();
                var result = rawDataList.Select(raw => raw.ToTrafficNode()).ToList();

                // thisSpan.Stop();
                // Logger.Info("ToTrafficNodeById span : {0}".FormatString(thisSpan.Elapsed.ToFriendlyDisplay()));
                return result.ToGroupByNodeId();
            }
            catch (Exception exp)
            {
                Logger.Error("Error Raw to TrafficNodes", exp);
                return new TrafficNodes();
            }
        }

        /// <summary>
        /// The to traffic raw nodes.
        /// </summary>
        /// <param name="rawDataList">
        /// The raw data list.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficNodes"/>.
        /// </returns>
        [Obsolete]
        public static TrafficNodes ToTrafficRawNodes(this List<TrafficLogRawFormat> rawDataList)
        {
            // http://www.prowareness.com/blog/rownumber-with-partition-cool-and-powerful-feature-of-sqllinq/
            // var result =tbl.OrderBy(x => x.ReviewId)
            // .GroupBy(x => x.MutationDate)
            // .Select(g => new {g, count= g.Count()})
            // .SelectMany(t => t.g.Select(b => b)
            // .Zip(Enumerable.Range(1,t.count),
            // (j,i) => new {j.Name, j.Category,j.MutationDate,j,ReviewId, rn = i}));
            // http://stackoverflow.com/questions/9980568/row-number-over-partition-by-xxx-in-linq

            // var result = rawDataList.OrderByDescending(o => o.Time.Convert<DateTime>())
            // .GroupBy(g => g.Id)
            // .Select(g => new {g, count = g.Count()})
            // .SelectMany(m => m.g.Select(b => b)
            // .Zip(Enumerable.Range(1, m.count), (j, i) =>
            // new
            // {
            // NetworkNodeId = j.Id,

            // }
            // )
            // );
            // http://stackoverflow.com/questions/19012986/how-to-get-first-record-in-each-group-using-linq
            // var result = input.GroupBy(x => x.F1, (key, g) => g.OrderBy(e => e.F2).First());
            // var result = rawDataList
            // .GroupBy(g => g.Id,
            // (key, l) => l.OrderByDescending(e => e.Time.Convert<DateTime>()
            // )
            // .First())
            // ;
            Logger.Warn("ToTrafficRawNodes: We dont need to call Raw Data. use ToTrafficNodeById");
            var result = rawDataList.Select(raw => raw.ToTrafficNode()).ToList().ToTrafficNodes();
            return result;
        }

        #region Obsolete

        /// <summary>
        /// The to traffic node data.
        /// </summary>
        /// <param name="rawFormat">
        /// The raw format.
        /// </param>
        /// <returns>
        /// The <see cref="TrafficNodeData"/>.
        /// </returns>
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
                                   UniversalInboundErrorPDU =
                                       rawFormat.UniversalInboundErrorPDU.TryGetDouble(), 
                                   UniversalOutboundErrorPDU =
                                       rawFormat.UniversalOutboundErrorPDU.TryGetDouble(), 
                                   UniversalThroughputInboundBPS =
                                       rawFormat.UniversalThroughputInboundBPS.TryGetDouble(), 
                                   UniversalThroughputOutboundBPS =
                                       rawFormat.UniversalThroughputOutboundBPS.TryGetDouble(), 
                                   JuniperUtilAvgCpu = rawFormat.JuniperUtilAvgCpu.TryGetDouble(), 
                                   JuniperUtilAvgMem = rawFormat.JuniperUtilAvgMem.TryGetDouble(), 
                                   JuniperFlowsAvgCurrent =
                                       rawFormat.JuniperFlowsAvgCurrent.TryGetDouble(),
                                  GenericUptime = rawFormat.GenericUptime,
                                  GenericAdminStatus = rawFormat.GenericAdminStatus,
                                  SpecificOperStatus = rawFormat.SpecificOperStatus,
                                  SpecificJuniperReRole = rawFormat.SpecificJuniperReRole,
                                  SpecificCiscoRedunMbrMode = rawFormat.SpecificCiscoRedunMbrMode
                               };
            return nodeData;
        }

        /// <summary>
        /// The to traffic node datas.
        /// </summary>
        /// <param name="rawDataList">
        /// The raw data list.
        /// </param>
        /// <returns>
        /// The <see cref="IEnumerable"/>.
        /// </returns>
        [Obsolete]
        public static IEnumerable<TrafficNodeData> ToTrafficNodeDatas(this List<TrafficLogRawFormat> rawDataList)
        {
            return rawDataList.Select(raw => raw.ToTrafficNodeData());
        }

        #endregion Obsolate
    }
}
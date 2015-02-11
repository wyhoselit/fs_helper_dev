using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Foreshow.Helper.FET;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FET.TrafficLog.Test
{
    [TestClass]
    public class TrafficLogGroupTest
    {
        //Define Log File Folder.
        private static readonly LogFileConfiguration Config = new LogFileConfiguration
        {
            LogFolder = @"SampleLog\Traffic"
        };

        private readonly ITrafficRepository _trafficRepo = new TrafficRepository(Config);

        /// <summary>
        ///     Gets the traffic group identifier list test.
        ///     this method is return only groupid and nodes list name, not for the value
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Group")]
        public void GetTrafficGroupIdListTest()
        {
            //arrange
            int totalGroup = 112;
            List<TrafficGroupIdListView> trafficGroupList = _trafficRepo.GetTrafficGroupIdList();
            Debug.WriteLine("Number of GroupIdList {0}", trafficGroupList.Count);
            //Assert
            Assert.AreNotEqual(0, trafficGroupList.Count);
            //Total Group is 112
            Assert.AreEqual(totalGroup, trafficGroupList.Count);
            trafficGroupList.DebugPrintGroupIdList();
        }

        /// <summary>
        ///     Gets the traffic group identifier list filter test.
        ///     this method is return only groupid and nodes list name, not for the value
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Group")]
        public void GetTrafficGroupIdListFilterTest()
        {
            //arrange
            int totalGroup = 112;
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE",
                GroupIds = new List<string> {"NH220-"}
            };
            List<TrafficGroupIdListView> trafficFilterList = _trafficRepo.GetTrafficGroupIdList(filter);
            Debug.WriteLine("Number of GroupIdList {0}", trafficFilterList.Count);

            //Assert
            Assert.AreNotEqual(0, trafficFilterList.Count);
            //Total Group is 112
            Assert.AreNotEqual(totalGroup, trafficFilterList.Count);
            trafficFilterList.DebugPrintGroupIdList();
        }

        /// <summary>
        ///     Gets the traffic group summary test.
        ///     this method is return groupid with summary value and nodes value
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Group")]
        public void GetTrafficGroupSummaryTest()
        {
            int totalGroup = 112;
            var config = new LogFileConfiguration
            {
                LogFolder = @"SampleLog\Traffic"
            };
            ITrafficRepository trafficRepo = new TrafficRepository(config);
            List<TrafficGroupView> groupSummary = trafficRepo.GetTrafficGroupSummary();
            Assert.AreEqual(totalGroup, groupSummary.Count);

            Console.WriteLine("Total Group: {0}", groupSummary.Count);
            foreach (TrafficGroupView trafficGroupView in groupSummary
                .OrderByDescending(o => o.NetworkNodeList.Count)
                .Take(10))
            {
                Console.WriteLine("GroupID: {0} - NodeCount:{1}",
                    trafficGroupView.GroupId,
                    trafficGroupView.NetworkNodeList.Count);
                Console.WriteLine("Total InterfaceIn/OutboundPPS:{0}/{1}",
                    trafficGroupView.InterfaceInboundPPS
                    , trafficGroupView.InterfaceOutboundPPS);
                Console.WriteLine("Total UniversalIn/OutboundErrorPDU: {0}/{1}",
                    trafficGroupView.UniversalInboundErrorPDU,
                    trafficGroupView.UniversalOutboundErrorPDU);
                Console.WriteLine("Total UniversalThroughputIn/OutboundBPS: {0}/{1}",
                    trafficGroupView.UniversalThroughputInboundBPS,
                    trafficGroupView.UniversalThroughputOutboundBPS);

                Console.WriteLine("Summary of InterfaceInboundPPSAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.InterfaceInboundPPSAnalysis.Infomation);
                Console.WriteLine(" =====  =====  =====  ===== " + "\n\n");
                Console.WriteLine("Summary of InterfaceOutboundPPSAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.InterfaceOutboundPPSAnalysis.Infomation);
                Console.WriteLine(" =====  =====  =====  ===== " + "\n\n");
                Console.WriteLine("Summary of UniversalInboundErrorPDUAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.UniversalInboundErrorPDUAnalysis.Infomation);
                Console.WriteLine(" =====  =====  =====  ===== " + "\n\n");
                Console.WriteLine("Summary of UniversalOutboundErrorPDUAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.UniversalOutboundErrorPDUAnalysis.Infomation);
                Console.WriteLine(" =====  =====  =====  ===== " + "\n\n");
                Console.WriteLine("Summary of UniversalThroughputInboundBPSAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.UniversalThroughputInboundBPSAnalysis.Infomation);
                Console.WriteLine(" =====  =====  =====  ===== " + "\n\n");
                Console.WriteLine("Summary of UniversalThroughputOutboundBPSAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.UniversalThroughputOutboundBPSAnalysis.Infomation);
                Console.WriteLine(" =====  =====  =====  ===== " + "\n\n");
            }
        }

        /// <summary>
        ///     Gets the traffic group summary filter test.
        ///     this method is return groupid with summary value and nodes value
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Group")]
        public void GetTrafficGroupSummaryFilterTest()
        {
            int totalGroup = 1;
            var config = new LogFileConfiguration
            {
                LogFolder = @"SampleLog\Traffic"
            };
            ITrafficRepository trafficRepo = new TrafficRepository(config);
            var filter = new TrafficFilter
            {
                GroupId = "NH220-RT-ASR1K-1"
            };

            List<TrafficGroupView> groupSummary = trafficRepo.GetTrafficGroupSummary(filter);
            Assert.AreEqual(totalGroup, groupSummary.Count);

            Console.WriteLine("Total Group: {0}", groupSummary.Count);
            foreach (TrafficGroupView trafficGroupView in groupSummary
                .OrderByDescending(o => o.NetworkNodeList.Count)
                .Take(10))
            {
                Console.WriteLine("GroupID: {0} - NodeCount:{1}",
                    trafficGroupView.GroupId,
                    trafficGroupView.NetworkNodeList.Count);
                Console.WriteLine("Total InterfaceIn/OutboundPPS:{0}/{1}",
                    trafficGroupView.InterfaceInboundPPS
                    , trafficGroupView.InterfaceOutboundPPS);
                Console.WriteLine("Total UniversalIn/OutboundErrorPDU: {0}/{1}",
                    trafficGroupView.UniversalInboundErrorPDU,
                    trafficGroupView.UniversalOutboundErrorPDU);
                Console.WriteLine("Total UniversalThroughputIn/OutboundBPS: {0}/{1}",
                    trafficGroupView.UniversalThroughputInboundBPS,
                    trafficGroupView.UniversalThroughputOutboundBPS);

                Console.WriteLine("Summary of InterfaceInboundPPSAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.InterfaceInboundPPSAnalysis.Infomation);
                Console.WriteLine(" =====  =====  =====  ===== " + "\n\n");
                Console.WriteLine("Summary of InterfaceOutboundPPSAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.InterfaceOutboundPPSAnalysis.Infomation);
                Console.WriteLine(" =====  =====  =====  ===== " + "\n\n");
                Console.WriteLine("Summary of UniversalInboundErrorPDUAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.UniversalInboundErrorPDUAnalysis.Infomation);
                Console.WriteLine(" =====  =====  =====  ===== " + "\n\n");
                Console.WriteLine("Summary of UniversalOutboundErrorPDUAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.UniversalOutboundErrorPDUAnalysis.Infomation);
                Console.WriteLine(" =====  =====  =====  ===== " + "\n\n");
                Console.WriteLine("Summary of UniversalThroughputInboundBPSAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.UniversalThroughputInboundBPSAnalysis.Infomation);
                Console.WriteLine(" =====  =====  =====  ===== " + "\n\n");
                Console.WriteLine("Summary of UniversalThroughputOutboundBPSAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.UniversalThroughputOutboundBPSAnalysis.Infomation);
                Console.WriteLine(" =====  =====  =====  ===== " + "\n\n");
            }
        }
    }

    public static class PrintExtensions
    {
        /// <summary>
        ///     Debugs the print groupId list.
        /// </summary>
        /// <param name="groupIdList">The groupid list to print.</param>
        /// <param name="numPrint">The number print row.</param>
        public static void DebugPrintGroupIdList(this List<TrafficGroupIdListView> groupIdList, int numPrint = 10)
        {
            Debug.WriteLine("Top {0} Nodes Groups", numPrint);
            foreach (TrafficGroupIdListView groupView in groupIdList.OrderByDescending(o => o.Count).Take(numPrint))
            {
                Debug.WriteLine(groupView.Information);
                Debug.WriteLine("\n\n");

                //groupView.TrafficNodeList return all Node in this group.
                string sampleNodes = String.Join(", ", groupView.TrafficNodeList.Take(10));
                Debug.WriteLine(" Sample Node List: " + sampleNodes);
                Debug.WriteLine("\n\n");


                //Here is sample of Traffic Node Group by 100 Interface <> (Max Nodes have  3817 Interface).
                foreach (LabeledString nodeLabel in groupView.TrafficNodeLabel(100))
                {
                    Debug.WriteLine("NodeLabel: {0} ({1})", nodeLabel.Label, nodeLabel.Count);
                }
                Debug.WriteLine("==================================");

                Debug.WriteLine("\n\n");
            }
        }
    }
}
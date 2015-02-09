using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Foreshow.Helper.FET.Test
{
    [TestClass]
    public class TrafficNotesTest
    {


        public void UpdateTrafficFromRawAsyncTest()
        {
            var tasks = new List<Task>();

        }

        [TestMethod]
        [Priority(0)]
        [TestCategory("Traffic.FirstTime")]
        //[Ignore]
        public void TrafficRepoFirstTimeTest()
        {
            //arrange
            int totalNodes = 15967;
            var config = new LogFileConfiguration
            {
                LogFolder = @"SampleLog\Traffic"
            };
            ITrafficRepository trafficRepo = new TrafficRepository(config);
            var fileHelper = new FileHelper();
            // Clear History
            foreach (string histFile in fileHelper.GetAllFiles(trafficRepo.Configuration.HistoryFolder, ".bin"))
            {
                Console.WriteLine("Moving {0} => {1}", histFile,
                    histFile + ".bk"
                    );

                OperationStatus opStatus = fileHelper.MoveFile(histFile, histFile + ".bk");
                Console.WriteLine("History Move Result: {0}", opStatus.Message);
                Assert.AreEqual(true, opStatus.Status);
            }

            Console.WriteLine("=====".Repeat(4) + "\n\n");
            // Clear Cache
            foreach (string cacheFile in fileHelper.GetAllFiles(trafficRepo.Configuration.CacheFolder, ".bin"))
            {
                Console.WriteLine("Moving {0} => {1}", cacheFile,
                    cacheFile + ".bk"
                    );
                OperationStatus opStatus = fileHelper.MoveFile(cacheFile, cacheFile + ".bk");
                Console.WriteLine("Cache Move Result: {0}", opStatus.Message);
                Assert.AreEqual(true, opStatus.Status);
            }
            Console.WriteLine("=====".Repeat(4));
            // mv backup to Log Folder.
            foreach (string bkFile in fileHelper.GetAllFiles(trafficRepo.Configuration.BackupFolder, ".saved"))
            {
                string logFile = Path.Combine(trafficRepo.Configuration.LogFolder,
                    bkFile.GetFileName()
                        .Replace(".saved", ""));
                Console.WriteLine("Moving {0} => {1}", bkFile,
                    logFile
                    );
                OperationStatus opStatus = fileHelper.MoveFile(bkFile, logFile);
                Console.WriteLine("backup Move Result: {0}", opStatus.Message);
                Assert.AreEqual(true, opStatus.Status);
            }
            Console.WriteLine("=====".Repeat(4) + "\n\n");
            //Call Repo

            // All Files Cleaned.
            Console.WriteLine("All Files Cleaned. and Ready to start");

            Console.WriteLine("=====".Repeat(4) + "\n\n");

            TrafficNodes allNodes = trafficRepo.GetTrafficNodes();
            Console.WriteLine("We have {0} Nodes in Log File. vs {1} Nodes Found."
                , totalNodes
                , allNodes.Count);
            Assert.AreEqual(totalNodes, allNodes.Count);


            Console.WriteLine("=====".Repeat(4) + "\n\n");
            List<string> historyCount = fileHelper.GetAllFiles(trafficRepo.Configuration.HistoryFolder, ".bin");
            Console.WriteLine("We save 1 history file in {0}. and we found {1} file",
                trafficRepo.Configuration.HistoryFolder,
                historyCount.FirstOrDefault().GetFileName());
            Assert.AreEqual(1, historyCount.Count);

            List<string> cacheCount = fileHelper.GetAllFiles(trafficRepo.Configuration.CacheFolder, ".bin");
            Console.WriteLine("We save 1 cache file in {0}. and we found {1} file",
                trafficRepo.Configuration.CacheFolder,
                cacheCount.FirstOrDefault().GetFileName());
            Assert.AreEqual(1, cacheCount.Count);

            List<string> bkCount = fileHelper.GetAllFiles(trafficRepo.Configuration.BackupFolder, ".saved");
            Console.WriteLine("We save 1 backup file in {0}. and we found {1} file",
                trafficRepo.Configuration.BackupFolder,
                bkCount.FirstOrDefault().GetFileName());
            Assert.AreEqual(1, bkCount.Count);

            List<string> logCount = fileHelper.GetAllFiles(trafficRepo.Configuration.LogFolder, ".csv");

            Assert.AreEqual(0, logCount.Count);
            if (logCount.Count > 0)
            {
                Console.WriteLine("All Log file need to be saved in {0}. and we found {1} file : {2}",
                    trafficRepo.Configuration.LogFolder,
                    logCount.Count,
                    logCount.FirstOrDefault().GetFileName());
            }
        }

        [TestMethod]
        [TestCategory("FuntionTest")]
        public void TestRegReplaceTest()
        {
            var t= Enumerable.Range(0, 100).GroupBy(x => x / 5);
            Console.WriteLine(t.ToJson());
            List<string> stringlist = new List<string>();
            for (int i = 0; i < 28; i++)
            {
                stringlist.Add("NH220-RT-ASR1K-1_If<{0}>".FormatString(i));
            }
            for (int i = 0; i < 28; i++)
            {
                stringlist.Add("NH221-RT-ASR1K-1_If<{0}>".FormatString(i));
            }

            var labelSplit = stringlist.LabelTrafficNodeSplit(10);
            foreach (var labeledString in labelSplit)
            {
                Console.WriteLine("Print:{0}({1}): {2}",labeledString.Label,
                    labeledString.Count
                    ,labeledString.Members.Join(", ")
                    );
            }
            
            string sample = "NH220-RT-ASR1K-1_If<1002>";
            var test = sample.RegReplace("<.*?>", "");
            Console.WriteLine("1. {0}",test);
            test = sample.RegReplace(".*<(.*)>", "$1").RegReplace(".", "x");
            Console.WriteLine("2. {0}",test);
        }

        [TestMethod]
        [TestCategory("Traffic.Group")]
        public void GetTrafficGroupIdListTest()
        {
            //arrange
            int totalGroup = 112;

            //act
            var config = new LogFileConfiguration
            {
                LogFolder = @"SampleLog\Traffic"
            };
            ITrafficRepository trafficRepo = new TrafficRepository(config);


            List<TrafficGroupIdListView> trafficGroupList = trafficRepo.GetTrafficGroupIdList();
            Console.WriteLine("Number of GroupIdList {0}".FormatString(trafficGroupList.Count));

            Console.WriteLine("=====".Repeat(4) + "\n\n");
            //Assert
            Assert.AreNotEqual(0, trafficGroupList.Count);
            //Total Group is 112
            Assert.AreEqual(totalGroup, trafficGroupList.Count);

            Console.WriteLine("Top 10 Nodes Groups");
            Console.WriteLine("=====".Repeat(4) + "\n\n");
            foreach (TrafficGroupIdListView view in trafficGroupList.OrderByDescending(o => o.Count).Take(10))
            {
                Console.WriteLine(view.Information);
            }
            Console.WriteLine("=====".Repeat(4) + "\n\n");

            Console.WriteLine("Bottom 10 Nodes Groups");
            foreach (TrafficGroupIdListView view in trafficGroupList.OrderBy(o => o.Count).Take(10))
            {
                Console.WriteLine(view.Information);
            }
            Console.WriteLine("=====".Repeat(4) + "\n\n");
        }

        [TestMethod]
        [TestCategory("Traffic.Group")]
        public void GetTrafficGroupIdListFilterTest()
        {
            //arrange
            int totalGroup = 112;
            //var totalNodes = 15967;

            //act
            var config = new LogFileConfiguration
            {
                LogFolder = @"SampleLog\Traffic"
            };
            var trafficRepo = new TrafficRepository(config);
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE",
                GroupIds = new List<string> {"NH220-"}
            };
            List<TrafficGroupIdListView> trafficFilterList = trafficRepo.GetTrafficGroupIdList(filter);
            Console.WriteLine("Number of GroupIdList {0}".FormatString(trafficFilterList.Count));

            Console.WriteLine("=====".Repeat(4) + "\n\n");
            //Assert
            Assert.AreNotEqual(0, trafficFilterList.Count);
            //Total Group is 112
            Assert.AreNotEqual(totalGroup, trafficFilterList.Count);

            Console.WriteLine("Top 10 Nodes Groups");
            foreach (TrafficGroupIdListView view in trafficFilterList.OrderByDescending(o => o.Count).Take(10))
            {
                Console.WriteLine(view.Information);
            }
            Console.WriteLine("=====".Repeat(4) + "\n\n");

            if (trafficFilterList.Count > 10)
            {
                Console.WriteLine("Bottom 10 Nodes Groups");
                foreach (TrafficGroupIdListView view in trafficFilterList.OrderBy(o => o.Count).Take(10))
                {
                    Console.WriteLine(view.Information);
                }
                Console.WriteLine("=====".Repeat(4) + "\n\n");
            }
        }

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
                Console.WriteLine(" ===== ".Repeat(4) + "\n\n");
                Console.WriteLine("Summary of InterfaceOutboundPPSAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.InterfaceOutboundPPSAnalysis.Infomation);
                Console.WriteLine(" ===== ".Repeat(4) + "\n\n");
                Console.WriteLine("Summary of UniversalInboundErrorPDUAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.UniversalInboundErrorPDUAnalysis.Infomation);
                Console.WriteLine(" ===== ".Repeat(4) + "\n\n");
                Console.WriteLine("Summary of UniversalOutboundErrorPDUAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.UniversalOutboundErrorPDUAnalysis.Infomation);
                Console.WriteLine(" ===== ".Repeat(4) + "\n\n");
                Console.WriteLine("Summary of UniversalThroughputInboundBPSAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.UniversalThroughputInboundBPSAnalysis.Infomation);
                Console.WriteLine(" ===== ".Repeat(4) + "\n\n");

                Console.WriteLine("Summary of UniversalThroughputOutboundBPSAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.UniversalThroughputOutboundBPSAnalysis.Infomation);
                Console.WriteLine(" ===== ".Repeat(4) + "\n\n");
            }
        }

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
                Console.WriteLine(" ===== ".Repeat(4) + "\n\n");
                Console.WriteLine("Summary of InterfaceOutboundPPSAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.InterfaceOutboundPPSAnalysis.Infomation);
                Console.WriteLine(" ===== ".Repeat(4) + "\n\n");
                Console.WriteLine("Summary of UniversalInboundErrorPDUAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.UniversalInboundErrorPDUAnalysis.Infomation);
                Console.WriteLine(" ===== ".Repeat(4) + "\n\n");
                Console.WriteLine("Summary of UniversalOutboundErrorPDUAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.UniversalOutboundErrorPDUAnalysis.Infomation);
                Console.WriteLine(" ===== ".Repeat(4) + "\n\n");
                Console.WriteLine("Summary of UniversalThroughputInboundBPSAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.UniversalThroughputInboundBPSAnalysis.Infomation);
                Console.WriteLine(" ===== ".Repeat(4) + "\n\n");

                Console.WriteLine("Summary of UniversalThroughputOutboundBPSAnalysis Node.");
                Console.WriteLine(trafficGroupView.SummaryAnalysis.UniversalThroughputOutboundBPSAnalysis.Infomation);
                Console.WriteLine(" ===== ".Repeat(4) + "\n\n");
            }
        }

        [TestMethod]
        [TestCategory("Traffic.Node")]
        public void GetEmptyValueTest()
        {
            const int totalNodes = 15967;

            var config = new LogFileConfiguration
            {
                LogFolder = @"SampleLog\Traffic"
            };
            ITrafficRepository trafficRepo = new TrafficRepository(config);
            TrafficNodes emptyNodes = trafficRepo.GetTrafficNodes().GetEmptyValue();

            Console.WriteLine("There are {0} non Complete Nodes", emptyNodes.Count);
            Console.WriteLine("=====".Repeat(4) + "\n\n");
            Assert.AreNotEqual(0, emptyNodes.Count);
            Assert.AreNotEqual(totalNodes, emptyNodes.Count);

            Console.WriteLine("Sample 10 nodes.");
            PrintTrafficeNote(emptyNodes.Take(10), 10);

            Console.WriteLine("Sample 5 interfaceInbound nodes.");
            PrintTrafficeNote(emptyNodes
                .OrderBy(o => o.InterfaceInboundPPS)
                .Take(5));

            Console.WriteLine("Sample 5 InterfaceOutboundPPS nodes.");
            PrintTrafficeNote(emptyNodes
                .OrderBy(o => o.InterfaceOutboundPPS)
                .Take(5));

            Console.WriteLine("Sample 5 UniversalInboundErrorPDU nodes.");
            PrintTrafficeNote(emptyNodes
                .OrderBy(o => o.UniversalInboundErrorPDU)
                .Take(5));


            Console.WriteLine("Sample 5 UniversalOutboundErrorPDU nodes.");
            PrintTrafficeNote(emptyNodes
                .OrderBy(o => o.UniversalOutboundErrorPDU)
                .Take(5));

            Console.WriteLine("Sample 5 UniversalThroughputInboundBPS nodes.");
            PrintTrafficeNote(emptyNodes
                .OrderBy(o => o.UniversalThroughputInboundBPS)
                .Take(5));

            Console.WriteLine("Sample 5 UniversalThroughputOutboundBPS nodes.");
            PrintTrafficeNote(emptyNodes
                .OrderBy(o => o.UniversalThroughputOutboundBPS)
                .Take(5));
        }

        private void PrintTrafficeNote(IEnumerable<TrafficNode> trafficNodes, int limit = 5)
        {
            Console.WriteLine("=== === ".Repeat(4) + "\n\n");
            foreach (TrafficNode trafficNode in trafficNodes
                .Take(limit))
            {
                Console.WriteLine(trafficNode.Information);
            }

            Console.WriteLine("  =====  ".Repeat(4) + "\n\n");
        }

        [TestMethod]
        [TestCategory("Traffic.Node")]
        public void GetTrafficNodesTest()
        {
            var config = new LogFileConfiguration
            {
                LogFolder = @"SampleLog\Traffic"
            };
            ITrafficRepository trafficRepo = new TrafficRepository(config);
            const int totalNodes = 15967;
            TrafficNodes allNodes = trafficRepo.GetTrafficNodes();

            Assert.AreEqual(totalNodes, allNodes.Count);


            Console.WriteLine("Empty interfaceInbound: {0}",
                (allNodes.Select(n => n.InterfaceInboundPPS).Count(x => x < 0))
                );
            Console.WriteLine("Empty interfaceInbound: {0}",
                (allNodes.Select(n => n.InterfaceInboundPPS).Count(x => x < 0))
                );
            Console.WriteLine(" ===== ".Repeat(4) + "\n\n");

            Console.WriteLine("Summary of Traffic Node.");
            Console.WriteLine(allNodes.SummaryAnalysis.TrafficNodeAnalysis.Infomation);
            Console.WriteLine(" ===== ".Repeat(4) + "\n\n");

            Console.WriteLine("Summary of InterfaceInboundPPS.");
            Console.WriteLine(allNodes.SummaryAnalysis.InterfaceInboundPPSAnalysis.Infomation);
            Console.WriteLine(" ===== ".Repeat(4) + "\n\n");

            PrintTrafficeNote(allNodes.OrderBy(o => o.InterfaceInboundPPS).Take(5));

            Console.WriteLine("Summary of InterfaceOutboundPPS.");
            Console.WriteLine(allNodes.SummaryAnalysis.InterfaceOutboundPPSAnalysis.Infomation);
            Console.WriteLine(" ===== ".Repeat(4) + "\n\n");
            PrintTrafficeNote(allNodes.OrderBy(o => o.InterfaceOutboundPPS).Take(5));

            Console.WriteLine("Summary of UniversalInboundErrorPDU.");
            Console.WriteLine(allNodes.SummaryAnalysis.UniversalInboundErrorPDUAnalysis.Infomation);
            Console.WriteLine(" ===== ".Repeat(4) + "\n\n");

            PrintTrafficeNote(allNodes.OrderBy(o => o.UniversalInboundErrorPDU).Take(5));


            Console.WriteLine("Summary of UniversalOutboundErrorPDU.");
            Console.WriteLine(allNodes.SummaryAnalysis.UniversalOutboundErrorPDUAnalysis.Infomation);
            Console.WriteLine(" ===== ".Repeat(4) + "\n\n");
            PrintTrafficeNote(allNodes.OrderBy(o => o.UniversalOutboundErrorPDU).Take(5));

            Console.WriteLine("Summary of UniversalThroughputInboundBPS.");
            Console.WriteLine(allNodes.SummaryAnalysis.UniversalThroughputInboundBPSAnalysis.Infomation);
            Console.WriteLine(" ===== ".Repeat(4) + "\n\n");
            PrintTrafficeNote(allNodes.OrderBy(o => o.UniversalThroughputInboundBPS).Take(5));

            Console.WriteLine("Summary of UniversalThroughputOutboundBPS.");
            Console.WriteLine(allNodes.SummaryAnalysis.UniversalThroughputOutboundBPSAnalysis.Infomation);
            Console.WriteLine(" ===== ".Repeat(4) + "\n\n");
            PrintTrafficeNote(allNodes.OrderBy(o => o.UniversalThroughputOutboundBPS).Take(5));
        }
    }
}
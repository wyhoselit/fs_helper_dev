using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Foreshow.Helper.FET.Test
{
    [TestClass]
    public class TrafficNotesTest
    {
        [TestMethod]
        [Priority(0)]
        [TestCategory("Traffic.FirstTime")]
        //[Ignore]
        public void TrafficRepoFirstTimeTest()
        {
            //arrange
            var totalNodes = 15967;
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

                var opStatus = fileHelper.MoveFile(histFile, histFile + ".bk");
                Console.WriteLine("History Move Result: {0}",opStatus.Message);
                Assert.AreEqual(true, opStatus.Status);
            }
            
            Console.WriteLine("=====".Repeat(4) + "\n\n");
            // Clear Cache
            foreach (string cacheFile in fileHelper.GetAllFiles(trafficRepo.Configuration.CacheFolder, ".bin"))
            {
                Console.WriteLine("Moving {0} => {1}", cacheFile,
                    cacheFile + ".bk"
                    );
                var opStatus = fileHelper.MoveFile(cacheFile, cacheFile + ".bk");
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
                var opStatus = fileHelper.MoveFile(bkFile, logFile);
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
        [TestCategory("Traffic.Group")]
        public void GetTrafficGroupIdListTest()
        {
            //arrange
            var totalGroup = 112;

            //act
            var config = new LogFileConfiguration
            {
                LogFolder = @"SampleLog\Traffic"
            };
            ITrafficRepository trafficRepo = new TrafficRepository(config);


            var trafficGroupList = trafficRepo.GetTrafficGroupIdList();
            Console.WriteLine("Number of GroupIdList {0}".FormatString(trafficGroupList.Count));

            Console.WriteLine("=====".Repeat(4) + "\n\n");
            //Assert
            Assert.AreNotEqual(0, trafficGroupList.Count);
            //Total Group is 112
            Assert.AreEqual(totalGroup, trafficGroupList.Count);

            Console.WriteLine("Top 10 Nodes Groups");
            Console.WriteLine("=====".Repeat(4) + "\n\n");
            foreach (TrafficGroupIDListView view in trafficGroupList.OrderByDescending(o => o.Count).Take(10))
            {
                Console.WriteLine("GroupID : {0} \n Interface NetworkNode: {1}".FormatString(
                    view.GroupID,
                    view.Count
                    ));
            }
            Console.WriteLine("=====".Repeat(4) + "\n\n");

            Console.WriteLine("Bottom 10 Nodes Groups");
            foreach (TrafficGroupIDListView view in trafficGroupList.OrderBy(o => o.Count).Take(10))
            {
                Console.WriteLine("GroupID : {0} \n Interface NetworkNode: {1}".FormatString(
                    view.GroupID,
                    view.Count
                    ));
            }
            Console.WriteLine("=====".Repeat(4) + "\n\n");
        }

        [TestMethod]
        [TestCategory("Traffic.Group")]
        public void GetTrafficGroupIdListFilterTest()
        {
            //arrange
            var totalGroup = 112;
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
            var trafficFilterList = trafficRepo.GetTrafficGroupIdList(filter);
            Console.WriteLine("Number of GroupIdList {0}".FormatString(trafficFilterList.Count));

            Console.WriteLine("=====".Repeat(4) + "\n\n");
            //Assert
            Assert.AreNotEqual(0, trafficFilterList.Count);
            //Total Group is 112
            Assert.AreNotEqual(totalGroup, trafficFilterList.Count);

            Console.WriteLine("Top 10 Nodes Groups");
            foreach (TrafficGroupIDListView view in trafficFilterList.OrderByDescending(o => o.Count).Take(10))
            {
                Console.WriteLine("GroupID : {0} \n Interface NetworkNode: {1}".FormatString(
                    view.GroupID,
                    view.Count
                    ));
            }
            Console.WriteLine("=====".Repeat(4) + "\n\n");

            if (trafficFilterList.Count > 10)
            {
                Console.WriteLine("Bottom 10 Nodes Groups");
                foreach (TrafficGroupIDListView view in trafficFilterList.OrderBy(o => o.Count).Take(10))
                {
                    Console.WriteLine("GroupID : {0} \n Interface NetworkNode: {1}".FormatString(
                        view.GroupID,
                        view.Count
                        ));
                }
                Console.WriteLine("=====".Repeat(4) + "\n\n");
            }
        }

        public void GetTrafficGroupSummaryTest()
        {
            LogFileConfiguration config = new LogFileConfiguration
            {
                LogFolder = @"SampleLog\Traffic"
            };
            ITrafficRepository trafficRepo = new TrafficRepository(config);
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
            var emptyNodes = trafficRepo.GetTrafficNodes().GetEmptyValue();

            Console.WriteLine("There are {0} non Complete Nodes", emptyNodes.Count);
            Console.WriteLine("=====".Repeat(4) + "\n\n");
            Assert.AreNotEqual(0, emptyNodes.Count);
            Assert.AreNotEqual(totalNodes, emptyNodes.Count);

            Console.WriteLine("Sample 10 nodes.");
            PrintTrafficeNote(emptyNodes.Take(10),10);

            Console.WriteLine("Sample 5 interfaceInbound nodes.");
            PrintTrafficeNote(emptyNodes
                .OrderBy(o => o.InterfaceInboundPPS)
                .Take(5)) ;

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
            foreach (var trafficNode in trafficNodes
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
            LogFileConfiguration config = new LogFileConfiguration
            {
                LogFolder = @"SampleLog\Traffic"
            };
            ITrafficRepository trafficRepo = new TrafficRepository(config);
            const int totalNodes = 15967;
            var allNodes = trafficRepo.GetTrafficNodes();

            Assert.AreEqual(expected: totalNodes,actual: allNodes.Count);

            
            Console.WriteLine("Empty interfaceInbound: {0}",
                
                (allNodes.Select(n=>n.InterfaceInboundPPS).Count(x => x<0))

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

            PrintTrafficeNote(allNodes.OrderBy(o=> o.InterfaceInboundPPS).Take(5));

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
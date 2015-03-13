using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Foreshow.Helper.FET.Tests
{
    [TestClass]
    public class TrafficRepositoryTests
    {
        private static readonly LogFileConfiguration CONFIG = new LogFileConfiguration
        {
            LogFolder = @"SampleLog\Traffic"
        };

        /// <summary>
        ///     The _traffic repo we call in this class.
        /// </summary>
        private readonly TrafficRepository _trafficRepo = new TrafficRepository(CONFIG);
        #region  TrafficRepo

        [TestCategory("Traffic.Repo.FirstTime")]
        [TestMethod]
        //[Ignore]
        public void SimulateTrafficRepoNotCompleteUpdateTest()
        {
            LogStateChangeInComplete();
            _trafficRepo.UpdateTrafficRawLog();
            var index = _trafficRepo.Configuration.GetIndexFile();
            Console.WriteLine("index: \n {0}",index.ToJson(JsonFormatting.Indented));

        }

        public void LogStateChangeInComplete()
        {

            var index = _trafficRepo.Configuration.GetIndexFile();
            foreach (var logFileIndex in index.Where(w => 
                w.State != LogProcessState.Add ||
                w.State != LogProcessState.Lock
                ))
            {

                if (File.Exists(logFileIndex.CurrentFileName))
                {
                    _trafficRepo.Configuration.LogFileProcess(logFileIndex.CurrentFileName, LogProcessState.Lock);
                }

            }
        }


        [TestCategory("Traffic.Repo.FirstTime")]
        [TestMethod]
        //[Ignore]
        public void FirstTimeRunTrafficRepoAndGetDataTest()
        {
//            Backup IndexFile
            InitTestLogReset();

//            Delete all Files in Log Folder;
            InitTestCleanLogFolder();
            Stopwatch thisTimer = Stopwatch.StartNew();
            _trafficRepo.Configuration.LogFileFilter.Add("delme");
            TrafficNode trafficNode = _trafficRepo.GetTrafficNodeSingle("FKHPE.JRT001_If<13>");
            Assert.AreEqual("FKHPE.JRT001_If<13>", trafficNode.NetworkNodeId);

            Console.WriteLine("FKHPE.JRT001_If<13> Node Info: \n {0}",
                trafficNode.Information);
            thisTimer.Stop();
            Console.WriteLine("Span Time: {0}", thisTimer.Elapsed.ToFriendlyDisplay());
        }

        public void InitTestLogReset()
        {

            var index = _trafficRepo.Configuration.GetIndexFile();
            foreach (var logFileIndex in index)
            {
                var currentFile = Path.Combine(_trafficRepo.Configuration.LogFolder, logFileIndex.CurrentFileName);
                Console.WriteLine("CurrentFile: {0}",currentFile);
                if (File.Exists(currentFile))
                {
                    var logFile = Path.Combine(_trafficRepo.Configuration.LogFolder, logFileIndex.FileName);
                    File.Move(logFileIndex.CurrentFileName, logFile);
                }
                
            }
        }

        public void InitTestCleanLogFolder()
        {
            

            File.Delete(_trafficRepo.Configuration.IndexFile);
            Console.WriteLine("{0} File", _trafficRepo.Configuration.IndexFile);
            Assert.AreEqual(false, File.Exists(_trafficRepo.Configuration.IndexFile));


            Console.WriteLine("{0} Folder Delete", _trafficRepo.Configuration.HistoryFolder);
            Directory.Delete(_trafficRepo.Configuration.HistoryFolder, true);

            Console.WriteLine("{0} Folder Delete", _trafficRepo.Configuration.CacheFolder);
            Directory.Delete(_trafficRepo.Configuration.CacheFolder, true);

            Console.WriteLine("{0} Folder Delete", _trafficRepo.Configuration.BackupFolder);
            Directory.Delete(_trafficRepo.Configuration.BackupFolder, true);
        }



        [TestMethod]
        [TestCategory("Traffic.Repo.Empty")]
        public void ItShouldEmptyWhenNoLogFolder()
        {
            //own Repo
            ITrafficRepository trafficEmptyRepo = new TrafficRepository();

            trafficEmptyRepo.Configuration.LogFolder = @"NoLogFolder";
            Console.WriteLine("{0} Directory exist? : {1}"
                , trafficEmptyRepo.Configuration.LogFolder
                , Directory.Exists(trafficEmptyRepo.Configuration.LogFolder));
            TrafficNode trafficNode = trafficEmptyRepo.GetTrafficNodeSingle("FKHPE.JRT001_If<13>");
            Assert.AreNotEqual("FKHPE.JRT001_If<13>", trafficNode.NetworkNodeId);

            Console.WriteLine("Nodes Raw: {0}", trafficNode.ToJson(JsonFormatting.Indented));

            //Delete All
            if (Directory.Exists(trafficEmptyRepo.Configuration.LogFolder))
            Directory.Delete(trafficEmptyRepo.Configuration.LogFolder, true);

            Assert.AreEqual(false, Directory.Exists(trafficEmptyRepo.Configuration.LogFolder));

        }

        [TestMethod]
        [TestCategory("Traffic.Repo.Empty")]
        public void ItShouldEmptyWhenNoDataAndLogFileInLogFolder()
        {
            //own Repo
            ITrafficRepository trafficEmptyRepo = new TrafficRepository();

            trafficEmptyRepo.Configuration.LogFileFilter = ".wrong".Split().ToList();
            TrafficNode trafficNode = trafficEmptyRepo.GetTrafficNodeSingle("FKHPE.JRT001_If<13>");
            Assert.AreNotEqual("FKHPE.JRT001_If<13>", trafficNode.NetworkNodeId);

            Console.WriteLine("Nodes Raw: {0}", trafficNode.ToJson(JsonFormatting.Indented));

            if (Directory.Exists(trafficEmptyRepo.Configuration.LogFolder))
                Directory.Delete(trafficEmptyRepo.Configuration.LogFolder, true);
        }

        #endregion


        #region LogFolder

        [TestMethod]
        [TestCategory("Traffic.Repo.LogFolder")]
        public void CleanLogFolderTest()
        {
            string info = _trafficRepo.CleanLogFolder();
            Console.WriteLine("Log Folder information: \n {0}", info);
        }

        #endregion
        #region Update
        [TestMethod]
        [TestCategory("Traffic.Repo.Update")]
        public void UpdateTrafficLogsAsyncTest()
        {
            var trafficRepo = new TrafficRepository(CONFIG);

            trafficRepo.Configuration.LogFileFilter = "delme".Split().ToList();

            var tasks = new List<Task<TrafficNodes>>
            {
                trafficRepo.UpdateTrafficLogsAsync()
            };
            //Do other work


            List<TrafficGroupIdListView> trafficGroup = trafficRepo.GetTrafficGroupIdList();
            Console.WriteLine("Number of GroupId: {0}", trafficGroup.Count);


            //Finally wait for all task
            Task.WhenAll(tasks).Wait();
            //Done
            Console.WriteLine("After Update, Call Again.");
            trafficGroup = trafficRepo.GetTrafficGroupIdList();
            Assert.AreEqual(112, trafficGroup.Count);
            Console.WriteLine("Number of GroupId: {0}", trafficGroup.Count);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.Update")]
        public void UpdateTrafficRawLogTest()
        {
            _trafficRepo.UpdateTrafficRawLog();
        }

        #endregion
        #region TrafficNode

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodeSingleTest()
        {
            TrafficNode trafficNode = _trafficRepo.GetTrafficNodeSingle("FKHPE.JRT001_If<13>");
            Assert.AreEqual("FKHPE.JRT001_If<13>", trafficNode.NetworkNodeId);

            Console.WriteLine("FKHPE.JRT001_If<13> Node Info: \n {0}",
                trafficNode.Information);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodeSingleIgnoreCaseTest()
        {
            TrafficNode trafficNode = _trafficRepo.GetTrafficNodeSingle("fkhpe.jrt001_If<13>");
            Assert.AreEqual("FKHPE.JRT001_If<13>", trafficNode.NetworkNodeId);

            Console.WriteLine("FKHPE.JRT001_If<13> Node Info: \n {0}",
                trafficNode.Information);
        }


        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodeSingleFilterTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT001"
            };
            TrafficNode trafficNode = _trafficRepo.GetTrafficNodeSingle(filter);
            Assert.AreEqual(filter.GroupId, trafficNode.GroupId);

            Console.WriteLine("GroupId: {0} Filter Single Node Info: \n {1}",
                filter.GroupId,
                trafficNode.Information);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodeSingleFilterShouldEmptyWhenNotFoundTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT001",
                NetworkNodeId = "NONExist"
            };
            TrafficNode trafficNode = _trafficRepo.GetTrafficNodeSingle(filter);
            Assert.AreEqual(null, trafficNode.GroupId);

            Console.WriteLine("NotFound Single Node Info: \n {0}",
                trafficNode.Information);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesAllTest()
        {
            const int totalNodes = 15967;

            TrafficNodes trafficNodes = _trafficRepo.GetTrafficNodes();
            Assert.AreNotEqual(0, trafficNodes.Count);
            Assert.AreEqual(totalNodes, trafficNodes.Count);
            Console.WriteLine("TrafficNodes Info: \n {0}",
                trafficNodes.Information);

            trafficNodes.PrintTrafficNode("Sample of All Nodes");
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesFilterTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT001"
            };
            TrafficNodes trafficNodes = _trafficRepo.GetTrafficNodes(filter);
            Assert.AreNotEqual(0, trafficNodes.Count);
            Console.WriteLine("TrafficNodes Info: \n {0}",
                trafficNodes.Information);
            trafficNodes.PrintTrafficNode("Sample In Group Filter " + filter.GroupId);

        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesEmptyFilterTest()
        {
            var filter = new TrafficFilter();
            TrafficNodes trafficNodes = _trafficRepo.GetTrafficNodes(filter);
            Assert.AreNotEqual(0, trafficNodes.Count);
            var filter2 = new TrafficFilter
            {
                GroupId = "",
                NetworkNodeId = ""
            };
            trafficNodes = _trafficRepo.GetTrafficNodes(filter2);
            Assert.AreNotEqual(0, trafficNodes.Count);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesFilterMemoryTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT001"
            };
            TrafficNodes trafficNodes = _trafficRepo.GetTrafficNodes(filter);
            Assert.AreNotEqual(0, trafficNodes.Count);
            Console.WriteLine("TrafficNodes Info: \n {0}",
                trafficNodes.Information);
            trafficNodes.PrintTrafficNode("Sample In Group Filter " + filter.GroupId);

            for (int i = 0; i < 20; i++)
            {
                var filter2 = new TrafficFilter();
                filter2.GroupId = "FKHPE.JRT001";
                trafficNodes = _trafficRepo.GetTrafficNodes(filter2);
                Assert.AreNotEqual(0, trafficNodes.Count);
                Console.WriteLine("TrafficNodes Info: \n {0}",
                    trafficNodes.Information);
                trafficNodes.PrintTrafficNode("Sample In Group Filter " + filter.GroupId);
 
            }
           
        }


        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesFilterSplitTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "fkh fnh "
            };
            TrafficNodes trafficNodes = _trafficRepo.GetTrafficNodes(filter);
            Assert.AreNotEqual(0, trafficNodes.Count);
            Console.WriteLine("TrafficNodes Info: \n {0}",
                trafficNodes.Information);
            trafficNodes.PrintTrafficNode("Sample In Group Filter " + filter.GroupId);

        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesFilterShouldEmptyWhenNotFoundTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT001",
                NetworkNodeId = "NONExist"

            };
            TrafficNodes trafficNodesEmpty = _trafficRepo.GetTrafficNodes(filter);
            Assert.AreEqual(0, trafficNodesEmpty.Count);
            Console.WriteLine("TrafficNodes Info: \n {0}",
                trafficNodesEmpty.Information);
        }

        /// <summary>
        ///     Gets the empty value test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Node.NonComplete")]
        public void GetEmptyValueTest()
        {
            const int totalNodes = 15967;

            TrafficNodes emptyNodes = _trafficRepo.GetTrafficNodes().GetEmptyValue();

            Console.WriteLine("There are {0} non Complete Nodes", emptyNodes.Count);
            Console.WriteLine("===== ===== ===== =====" + "\n\n");
            Assert.AreNotEqual(0, emptyNodes.Count);
            Assert.AreNotEqual(totalNodes, emptyNodes.Count);

            Console.WriteLine();
            emptyNodes.PrintTrafficNode("Sample Empty 10 nodes.", 10);

            Console.WriteLine();
            emptyNodes
                .OrderBy(o => o.InterfaceInboundPPS)
                .PrintTrafficNode("Sample 5 interfaceInbound nodes.");

            emptyNodes
                .OrderBy(o => o.InterfaceOutboundPPS)
                .PrintTrafficNode("Sample 5 InterfaceOutboundPPS nodes.");

            emptyNodes
                .OrderBy(o => o.UniversalInboundErrorPDU)
                .PrintTrafficNode("Sample 5 UniversalInboundErrorPDU nodes.");


            emptyNodes
                .OrderBy(o => o.UniversalOutboundErrorPDU)
                .PrintTrafficNode("Sample 5 UniversalOutboundErrorPDU nodes.");

            emptyNodes
                .OrderBy(o => o.UniversalThroughputInboundBPS)
                .PrintTrafficNode("Sample 5 UniversalThroughputInboundBPS nodes.");

            emptyNodes
                .OrderBy(o => o.UniversalThroughputOutboundBPS)
                .PrintTrafficNode("Sample 5 UniversalThroughputOutboundBPS nodes.")
                ;
        }

        
        #endregion


        #region TrafficGroup
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupSummarySingleTest()
        {
            TrafficGroupView groupView = _trafficRepo.GetTrafficGroupSummarySingle("FKHPE.JRT001");
            Assert.AreEqual("FKHPE.JRT001", groupView.GroupId);
            Console.WriteLine("FKHPE.JRT001 Summary: \n {0}", groupView);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupSummarySingleFilterTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT001"
            };
            TrafficGroupView groupView = _trafficRepo.GetTrafficGroupSummarySingle(filter);
            Assert.AreEqual(filter.GroupId, groupView.GroupId);
            Console.WriteLine("{0} Summary: \n {1}",
                groupView.GroupId,
                groupView);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupSummarySingleFilterShouldEmpltyWhenNotFoundTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT001"
                ,
                NetworkNodeId = "NONExist"
            };
            TrafficGroupView groupView = _trafficRepo.GetTrafficGroupSummarySingle(filter);
            Assert.AreNotEqual(filter.GroupId, groupView.GroupId);
            Console.WriteLine("{0} Summary: \n {1}",
                groupView.GroupId,
                groupView);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupSummaryTest()
        {
            List<TrafficGroupView> groupViewList = _trafficRepo.GetTrafficGroupSummary();
            Assert.AreNotEqual(0, groupViewList.Count);
            foreach (TrafficGroupView trafficGroupView in groupViewList.Take(5))
            {
                Console.WriteLine("{0} Summary: \n {1}",
                    trafficGroupView.GroupId,
                    trafficGroupView);
            }
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupSummaryFilterTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT"
            };
            List<TrafficGroupView> groupViewList = _trafficRepo.GetTrafficGroupSummary(filter);
            Assert.AreNotEqual(0, groupViewList.Count);

            foreach (TrafficGroupView trafficGroupView in groupViewList.Take(5))
            {
                Console.WriteLine("{0} Summary: \n {1}",
                    trafficGroupView.GroupId,
                    trafficGroupView);
            }
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupSummaryFilterShouldEmptyWhenNotFoundTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT",
                NetworkNodeId = "NONExist"
            };
            List<TrafficGroupView> groupViewList = _trafficRepo.GetTrafficGroupSummary(filter);
            Assert.AreEqual(0, groupViewList.Count);

        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdSingleTest()
        {
            TrafficGroupIdListView groupIdViewList = _trafficRepo.GetTrafficGroupIdSingle("FKHPE.JRT");
            Assert.AreNotEqual(0, groupIdViewList.Count);

            Console.WriteLine("{0} Summary: \n {1}",
                groupIdViewList.GroupId,
                groupIdViewList.Information);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdSingleFilterTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT"
            };
            TrafficGroupIdListView groupIdViewList = _trafficRepo.GetTrafficGroupIdSingle(filter);
            Assert.AreNotEqual(0, groupIdViewList.Count);

            Console.WriteLine("{0} Summary: \n {1}",
                groupIdViewList.GroupId,
                groupIdViewList.Information);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdSingleFilterShoutEmptyWhenNotFoundTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT",
                NetworkNodeId = "NON Exist"
            };
            TrafficGroupIdListView groupIdViewList = _trafficRepo.GetTrafficGroupIdSingle(filter);
            Assert.AreEqual(0, groupIdViewList.Count);

            Console.WriteLine("{0} Summary: \n {1}",
                groupIdViewList.GroupId,
                groupIdViewList.Information);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdListTest()
        {
            //arrange
            int totalGroup = 112;

            List<TrafficGroupIdListView> groupIdViewLists = _trafficRepo.GetTrafficGroupIdList();
            Debug.WriteLine("Number of GroupIdList {0}", groupIdViewLists.Count);

            Assert.AreNotEqual(0, groupIdViewLists.Count);
            //Total Group is 112
            Assert.AreEqual(totalGroup, groupIdViewLists.Count);
            groupIdViewLists.DebugPrintGroupIdList();
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdListFilterTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT"
            };
            List<TrafficGroupIdListView> groupIdViewLists = _trafficRepo.GetTrafficGroupIdList(filter);
            Assert.AreNotEqual(0, groupIdViewLists.Count);

            groupIdViewLists.DebugPrintGroupIdList();
        }
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdListFilterSplitTest()
        {
            //arrange
            int totalGroup = 112;

            var filter = new TrafficFilter
            {
                GroupId = "ks- fkh fnh fnl "
            };
            List<TrafficGroupIdListView> groupIdViewLists = _trafficRepo.GetTrafficGroupIdList(filter);
            Assert.AreNotEqual(0, groupIdViewLists.Count);
            Assert.AreNotEqual(totalGroup, groupIdViewLists.Count);

            Console.WriteLine("Total GroupId List: {0}", groupIdViewLists.Count);
            foreach (var trafficGroupIdListView in groupIdViewLists.OrderBy(o=>o.GroupId))
            {
                Console.WriteLine("GroupId: {0}",trafficGroupIdListView.GroupId);
            }
            //groupIdViewLists.DebugPrintGroupIdList();
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdListFilterNodeLabelStyleTest()
        {
            //arrange
            int totalGroup = 112;

            var filter = new TrafficFilter
            {
                NetworkNodeId = "FKHPE.JRT003_If<1-286>"
            };
            List<TrafficGroupIdListView> groupIdViewLists = _trafficRepo.GetTrafficGroupIdList(filter);
            Assert.AreNotEqual(0, groupIdViewLists.Count);
            Assert.AreNotEqual(totalGroup, groupIdViewLists.Count);

            Console.WriteLine("Total GroupId List: {0}", groupIdViewLists.Count);
            foreach (var trafficGroupIdListView in groupIdViewLists.OrderBy(o => o.GroupId))
            {
                Console.WriteLine("GroupId: {0}", trafficGroupIdListView.GroupId);
                foreach (var trafficNode in trafficGroupIdListView.TrafficNodeList)
                {
                    Console.WriteLine("TrafficNode: {0}", trafficNode);
                }
            }

            //groupIdViewLists.DebugPrintGroupIdList();
        }
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdSingleFilterNodeLabelStyleTest()
        {
            //arrange
            int totalGroup = 112;

            var filter = new TrafficFilter
            {
                NetworkNodeId = "FNLPE.JRT003_If<1-587>"
//                NetworkNodeId = "FKHPE.JRT003_If<1-986>"
            };
            var groupIdView = _trafficRepo.GetTrafficGroupIdSingle(filter);
            Assert.AreNotEqual(0, groupIdView.Count);
            Assert.AreNotEqual(totalGroup, groupIdView.Count);

            Console.WriteLine("Total GroupId List: {0}", groupIdView.Count);
            Console.WriteLine("GroupId: {0}", groupIdView.GroupId);
            foreach (var trafficNode in groupIdView.TrafficNodeList)
                {
                    Console.WriteLine("TrafficNode: {0}", trafficNode);
                }
            

            //groupIdViewLists.DebugPrintGroupIdList();
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdListFilterShouldEmptyWhenNotFoundTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT"
                ,
                NetworkNodeId = "NONExist"
            };
            List<TrafficGroupIdListView> groupIdViewLists = _trafficRepo.GetTrafficGroupIdList(filter);
            Assert.AreEqual(0, groupIdViewLists.Count);

            groupIdViewLists.DebugPrintGroupIdList();
        }
        
        #endregion
    }
    public static class PrintExtensionsTrafficNode
    {
        /// <summary>
        /// Prints the traffic note.
        /// </summary>
        /// <param name="trafficNodes">The traffic nodes which you want to print.</param>
        /// <param name="title">The title.</param>
        /// <param name="limit">The limit of output.</param>
        public static void PrintTrafficNode(this IEnumerable<TrafficNode> trafficNodes, string title = "", int limit = 5)
        {
            if (String.Equals(title,""))
                Console.WriteLine(title);
            Console.WriteLine("=== === === === === === === === " + "\n\n");
            foreach (TrafficNode trafficNode in trafficNodes
                .Take(limit))
            {
                Console.WriteLine(trafficNode.Information);
            }

            Console.WriteLine("  =====    =====    =====    =====  " + "\n\n");
        }
    }
    public static class PrintExtensionsTrafficGroup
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
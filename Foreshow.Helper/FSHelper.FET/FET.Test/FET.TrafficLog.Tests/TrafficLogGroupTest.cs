// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficLogGroupTest.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic log group test.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FET.TrafficLog.Test
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;

    using Foreshow.Helper.FET;
    using Foreshow.Helper.FET.Helpers;
    using Foreshow.Helper.FET.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The traffic log group test.
    /// </summary>
    [TestClass]
    public class TrafficLogGroupTest
    {
        // Define Log File Folder.
        /// <summary>
        /// The config.
        /// </summary>
        private static readonly LogFileConfiguration Config = new LogFileConfiguration
                                                                  {
                                                                      LogFolder =
                                                                          @"SampleLog\Traffic"
                                                                  };

        /// <summary>
        ///     Define Traffic Repostiroty for class, so the traffic data can be load in memory. for all Method
        /// </summary>
        private readonly ITrafficRepository _trafficRepo = new TrafficRepository(Config);

        /// <summary>
        /// The traffic repository default change log folder test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void TrafficRepositoryDefaultChangeLogFolderTest()
        {
            ITrafficRepository trafficRepository = new TrafficRepository();
            trafficRepository.Configuration.LogFolder = @"F:\Temp\SampleLog\Traffic\";
            var groupIdList = trafficRepository.GetTrafficGroupIdList();
            Assert.AreNotEqual(0, groupIdList.Count);

            // Assert.AreEqual(112, groupIdList.Count);
            Console.WriteLine("TrafficGroupIdList Count: {0}", groupIdList.Count);

            // Reset
            ResetLogFolder(trafficRepository);
        }

        /// <summary>
        /// The reset log folder.
        /// </summary>
        /// <param name="trafficRepository">
        /// The traffic repository.
        /// </param>
        private void ResetLogFolder(ITrafficRepository trafficRepository)
        {
            foreach (var logFileIndex in trafficRepository.Configuration.GetIndexFile())
            {
                trafficRepository.Configuration.LogFileProcess(logFileIndex.CurrentFileName, LogProcessState.Add);
            }

            Directory.Delete(trafficRepository.Configuration.CacheFolder, true);
            Directory.Delete(trafficRepository.Configuration.HistoryFolder, true);
            Directory.Delete(trafficRepository.Configuration.BackupFolder, true);
            Directory.Delete(trafficRepository.Configuration.LogFolder + "/.index", true);
        }

        /// <summary>
        ///     Gets the single traffic group summary By using GroupID name.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupSummarySingleTest()
        {
            var sampleGroupId = _trafficRepo.GetTrafficNodes().First().GroupId;
            var groupView = _trafficRepo.GetTrafficGroupSummarySingle(sampleGroupId);
            Assert.AreEqual(sampleGroupId, groupView.GroupId);
            Console.WriteLine(sampleGroupId + " Summary: \n {0}", groupView);
        }

        /// <summary>
        ///     Gets the single traffic group summary By using Filter.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupSummarySingleFilterTest()
        {
            var sampleGroupId = _trafficRepo.GetTrafficNodes().First().GroupId;
            var filter = new TrafficFilter { GroupId = sampleGroupId };
            var groupView = _trafficRepo.GetTrafficGroupSummarySingle(filter);
            Assert.AreEqual(filter.GroupId, groupView.GroupId);
            Console.WriteLine("{0} Summary: \n {1}", groupView.GroupId, groupView);
        }

        /// <summary>
        ///     Gets the single traffic group summary when not found in the Log, it'll return Empty TrafficGroupView.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupSummarySingleFilterShouldEmpltyWhenNotFoundTest()
        {
            var sampleGroupId = _trafficRepo.GetTrafficNodes().First().GroupId;
            var filter = new TrafficFilter { GroupId = sampleGroupId, NetworkNodeId = "NONExist" };
            var groupView = _trafficRepo.GetTrafficGroupSummarySingle(filter);
            Assert.AreNotEqual(filter.GroupId, groupView.GroupId);
            Console.WriteLine("{0} Summary: \n {1}", groupView.GroupId, groupView);
        }

        /// <summary>
        ///     Gets All the traffic group summary list, if no filter is defined.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupSummaryTest()
        {
            var groupViewList = _trafficRepo.GetTrafficGroupSummary();
            Assert.AreNotEqual(0, groupViewList.Count);
            foreach (var trafficGroupView in groupViewList.Take(5))
            {
                Console.WriteLine("{0} Summary: \n {1}", trafficGroupView.GroupId, trafficGroupView);
            }
        }

        /// <summary>
        ///     Gets the traffic group summary list by filter.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupSummaryFilterTest()
        {
            var sampleGroupId = _trafficRepo.GetTrafficNodes().First().GroupId;
            var filter = new TrafficFilter { GroupId = sampleGroupId };
            var groupViewList = _trafficRepo.GetTrafficGroupSummary(filter);
            Assert.AreNotEqual(0, groupViewList.Count);

            foreach (var trafficGroupView in groupViewList.Take(5))
            {
                Console.WriteLine("{0} Summary: \n {1}", trafficGroupView.GroupId, trafficGroupView);
            }
        }

        /// <summary>
        /// The get traffic group summary filter should empty when not found test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupSummaryFilterShouldEmptyWhenNotFoundTest()
        {
            var sampleGroupId = _trafficRepo.GetTrafficNodes().First().GroupId;
            var filter = new TrafficFilter { GroupId = sampleGroupId, NetworkNodeId = "NONExist" };
            var groupViewList = _trafficRepo.GetTrafficGroupSummary(filter);
            Assert.AreEqual(0, groupViewList.Count);
        }

        /// <summary>
        /// The get traffic group id single test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdSingleTest()
        {
            var sampleGroupId = _trafficRepo.GetTrafficNodes().First().GroupId;
            var groupIdViewList = _trafficRepo.GetTrafficGroupIdSingle(sampleGroupId);
            Assert.AreNotEqual(0, groupIdViewList.Count);

            Console.WriteLine("{0} Summary: \n {1}", sampleGroupId, groupIdViewList.Information);
        }

        /// <summary>
        /// The get traffic group id single filter test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdSingleFilterTest()
        {
            var sampleGroupId = _trafficRepo.GetTrafficNodes().First().GroupId;
            var filter = new TrafficFilter { GroupId = sampleGroupId };
            var groupIdViewList = _trafficRepo.GetTrafficGroupIdSingle(filter);
            Assert.AreNotEqual(0, groupIdViewList.Count);

            Console.WriteLine("{0} Summary: \n {1}", groupIdViewList.GroupId, groupIdViewList.Information);
        }

        /// <summary>
        /// The get traffic group id single filter shout empty when not found test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdSingleFilterShoutEmptyWhenNotFoundTest()
        {
            var filter = new TrafficFilter { GroupId = "FKHPE.JRT", NetworkNodeId = "NON Exist" };
            var groupIdViewList = _trafficRepo.GetTrafficGroupIdSingle(filter);
            Assert.AreEqual(0, groupIdViewList.Count);

            Console.WriteLine("{0} Summary: \n {1}", groupIdViewList.GroupId, groupIdViewList.Information);
        }

        /// <summary>
        /// The get traffic group id list test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdListTest()
        {
            // arrange
            // int totalGroup = 112;
            var groupIdViewLists = _trafficRepo.GetTrafficGroupIdList();
            Debug.WriteLine("Number of GroupIdList {0}", groupIdViewLists.Count);

            Assert.AreNotEqual(0, groupIdViewLists.Count);

            // Total Group is 112
            // Assert.AreEqual(totalGroup, groupIdViewLists.Count);
            groupIdViewLists.DebugPrintGroupIdList();
        }

        /// <summary>
        /// The get traffic group id list filter test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdListFilterTest()
        {
            var sampleGroupId = _trafficRepo.GetTrafficNodes().First().GroupId;

            var filter = new TrafficFilter { GroupId = sampleGroupId };
            var groupIdViewLists = _trafficRepo.GetTrafficGroupIdList(filter);
            Assert.AreNotEqual(0, groupIdViewLists.Count);

            groupIdViewLists.DebugPrintGroupIdList();
        }

        /// <summary>
        /// The get traffic group id list filter should empty when not found test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdListFilterShouldEmptyWhenNotFoundTest()
        {
            var filter = new TrafficFilter { GroupId = "FKHPE.JRT", NetworkNodeId = "NONExist" };
            var groupIdViewLists = _trafficRepo.GetTrafficGroupIdList(filter);
            Assert.AreEqual(0, groupIdViewLists.Count);

            groupIdViewLists.DebugPrintGroupIdList();
        }
    }

    /// <summary>
    /// The print extensions traffic group.
    /// </summary>
    public static class PrintExtensionsTrafficGroup
    {
        /// <summary>
        /// Debugs the print groupId list.
        /// </summary>
        /// <param name="groupIdList">
        /// The groupid list to print.
        /// </param>
        /// <param name="numPrint">
        /// The number print row.
        /// </param>
        public static void DebugPrintGroupIdList(this List<TrafficGroupIdListView> groupIdList, int numPrint = 10)
        {
            Console.WriteLine("Top {0} Nodes Groups", numPrint);
            foreach (var groupView in groupIdList.OrderByDescending(o => o.Count).Take(numPrint))
            {
                Console.WriteLine(groupView.Information);
                Console.WriteLine("\n\n");

                // groupView.TrafficNodeList return all Node in this group.
                var sampleNodes = string.Join(", ", groupView.TrafficNodeList.Take(10));
                Console.WriteLine(" Sample Node List: " + sampleNodes);
                Console.WriteLine("\n\n");

                // Here is sample of Traffic Node Group by 100 Interface <> (Max Nodes have  3817 Interface).
                foreach (var nodeLabel in groupView.TrafficNodeLabel(100))
                {
                    Console.WriteLine("NodeLabel: {0} ({1})", nodeLabel.Label, nodeLabel.Count);
                }

                Console.WriteLine("==================================");

                Console.WriteLine("\n\n");
            }
        }
    }
}
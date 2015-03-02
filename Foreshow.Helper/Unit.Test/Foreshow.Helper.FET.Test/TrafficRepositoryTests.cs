using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;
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


        [TestMethod]
        [TestCategory("Traffic.Repo")]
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
        [TestCategory("Traffic.Repo")]
        public void CleanLogFolderTest()
        {
            string info = _trafficRepo.CleanLogFolder();
            Console.WriteLine("Log Folder information: \n {0}", info);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo")]
        public void UpdateTrafficLogsAsyncTest()
        {
            _trafficRepo.Configuration.LogFileFilter = "delme".Split().ToList();

            var tasks = new List<Task<TrafficNodes>>
            {
                _trafficRepo.UpdateTrafficLogsAsync()
            };
            //Do other work


            List<TrafficGroupIdListView> trafficGroup = _trafficRepo.GetTrafficGroupIdList();
            Console.WriteLine("Number of GroupId: {0}", trafficGroup.Count);


            //Finally wait for all task
            Task.WhenAll(tasks).Wait();
            //Done
            Console.WriteLine("After Update, Call Again.");
            trafficGroup = _trafficRepo.GetTrafficGroupIdList();
            Assert.AreEqual(112, trafficGroup.Count);
            Console.WriteLine("Number of GroupId: {0}", trafficGroup.Count);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo")]
        public void UpdateTrafficRawLogTest()
        {
            _trafficRepo.UpdateTrafficRawLog(false);

        }

        [TestMethod]
        [TestCategory("Traffic.Repo")]
        public void GetTrafficNodeSingleTest()
        {
            TrafficNode trafficNode = _trafficRepo.GetTrafficNodeSingle("FKHPE.JRT001_If<13>");
            Assert.AreEqual("FKHPE.JRT001_If<13>", trafficNode.NetworkNodeId);

            Console.WriteLine("FKHPE.JRT001_If<13> Node Info: \n {0}",
                trafficNode.Information);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo")]
        public void GetTrafficNodeSingleFilterTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT001"
            };
            TrafficNode trafficNode = _trafficRepo.GetTrafficNodeSingle(filter);
            Assert.AreEqual(filter.GroupId, trafficNode.GroupId);

            Console.WriteLine("FKHPE.JRT001_If Group Single Node Info: \n {0}",
                trafficNode.Information);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo")]
        public void GetTrafficNodesAllTest()
        {
            TrafficNodes trafficNodes = _trafficRepo.GetTrafficNodes();
            Assert.AreNotEqual(0, trafficNodes.Count);
            Assert.AreEqual(15967, trafficNodes.Count);
            Console.WriteLine("TrafficNodes Info: \n {0}",
                trafficNodes.Information);

            foreach (TrafficNode trafficNode in trafficNodes.Take(5))
            {
                Console.WriteLine("Traffic Node: {0}", trafficNode.Information);
            }
        }

        [TestMethod]
        [TestCategory("Traffic.Repo")]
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

            foreach (TrafficNode trafficNode in trafficNodes.Take(5))
            {
                Console.WriteLine("Traffic Node: {0}", trafficNode.Information);
            }
        }

        [TestMethod]
        [TestCategory("Traffic.Repo")]
        public void GetTrafficGroupSummarySingleTest()
        {
            TrafficGroupView groupView = _trafficRepo.GetTrafficGroupSummarySingle("FKHPE.JRT001");
            Assert.AreEqual("FKHPE.JRT001", groupView.GroupId);
            Console.WriteLine("FKHPE.JRT001 Summary: \n {0}", groupView);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo")]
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
        [TestCategory("Traffic.Repo")]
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
        [TestCategory("Traffic.Repo")]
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
        [TestCategory("Traffic.Repo")]
        public void GetTrafficGroupIdSingleTest()
        {
            TrafficGroupIdListView groupIdViewList = _trafficRepo.GetTrafficGroupIdSingle("FKHPE.JRT");
            Assert.AreNotEqual(0, groupIdViewList.Count);

            Console.WriteLine("{0} Summary: \n {1}",
                groupIdViewList.GroupId,
                groupIdViewList.Information);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo")]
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
        [TestCategory("Traffic.Repo")]
        public void GetTrafficGroupIdListTest()
        {
            var groupIdViewLists = _trafficRepo.GetTrafficGroupIdList();
            Assert.AreNotEqual(0, groupIdViewLists.Count);

            foreach (var groupIdViewList in groupIdViewLists.Take(5))
            {
                Console.WriteLine("{0} Summary: \n {1}",
                    groupIdViewList.GroupId,
                    groupIdViewList.Information);
            }
        }

        [TestMethod]
        [TestCategory("Traffic.Repo")]
        public void GetTrafficGroupIdListFilterTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT"
            };
            var groupIdViewLists = _trafficRepo.GetTrafficGroupIdList(filter);
            Assert.AreNotEqual(0, groupIdViewLists.Count);

            foreach (var groupIdViewList in groupIdViewLists.Take(5))
            {
                Console.WriteLine("{0} Summary: \n {1}",
                    groupIdViewList.GroupId,
                    groupIdViewList.Information);
            }
        }


    }
}
// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficRepositoryTests.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic repository tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Tests
{
    #region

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

    #endregion

    /// <summary>
    /// The traffic repository tests.
    /// </summary>
    [TestClass]
    public class TrafficRepositoryTests
    {
        /// <summary>
        ///     The _traffic repo we call in this class.
        /// </summary>
        private readonly TrafficRepository _trafficRepo = new TrafficRepository(GetConfig());



        /// <summary>
        /// Gets the get sample node id.
        /// </summary>
        private string GetSampleNodeId
        {
            get
            {
                return _trafficRepo.GetTrafficNodes().First().NetworkNodeId;
            }
        }

        /// <summary>
        /// Gets the get sample group id.
        /// </summary>
        private string GetSampleGroupId
        {
            get
            {
                return _trafficRepo.GetTrafficNodes().First().GroupId;
            }
        }

        /// <summary>
        /// Gets the get sample group ids.
        /// </summary>
        private string GetSampleGroupIds
        {
            get
            {
                return
                    _trafficRepo.GetTrafficGroupIdList()
                        .Select(g => g.GroupId.Left(3))
                        .Distinct()
                        .Take(3)
                        .JoinFormat(" ", string.Empty);
            }
        }

        /// <summary>
        /// The get config.
        /// </summary>
        /// <returns>
        /// The <see cref="LogFileConfiguration"/>.
        /// </returns>
        private static LogFileConfiguration GetConfig()
        {
            return LogFileConfiguration.LogFolderSet(@"SampleLog\Traffic");
        }

        /// <summary>
        /// The save log simulation test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.Simulation")]
        public void SaveLogSimulationTest()
        {
            _trafficRepo.SaveLogSimulation();
            Console.WriteLine("Log Folder Information");
            Console.WriteLine(_trafficRepo.Configuration.LogFolderInformation());
        }

        /// <summary>
        /// The save log simulation large test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.Simulation")]
        public void SaveLogSimulationLargeTest()
        {
            _trafficRepo.SaveLogSimulation(10);
            Console.WriteLine(_trafficRepo.Configuration.LogFolderInformation());
        }

        /// <summary>
        /// The get traffic history nodes test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.History.All")]
        public void GetTrafficHistoryNodesTest()
        {
            var filter = new TrafficFilter { NetworkNodeId = GetSampleNodeId };
            var trafficHistoryNodes = _trafficRepo.GetTrafficHistoryNodes(filter);
            Assert.AreNotEqual(0, trafficHistoryNodes.Count);
            trafficHistoryNodes.PrintTrafficNode();
        }

        #region LogFolder

        /// <summary>
        /// The clean log folder test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.LogFolder")]
        public void CleanLogFolderTest()
        {
            var info = _trafficRepo.CleanLogFolder();
            Console.WriteLine("Log Folder information: \n {0}", info);
        }

        #endregion

        #region  TrafficRepo

        /// <summary>
        /// The time function test.
        /// </summary>
        [Ignore]
        [TestMethod]
        public void TimeFunctionTest()
        {
            var date1 = DateTime.Now;
            var dateOffset = new DateTimeOffset(date1, TimeZoneInfo.Local.GetUtcOffset(date1));
            Console.WriteLine("date1(o): {0}", date1.ToString("o"));
            Console.WriteLine("date1(O): {0}", date1.ToString("O"));
            Console.WriteLine("dateOffset(o), {0}", dateOffset.ToString("o"));
            Console.WriteLine("Datetime.Now: {0}", DateTime.Now.ToString("O"));
            var logFileName =
                Path.Combine(
                    _trafficRepo.Configuration.LogFolder, 
                    "A{0}-{1}_timeseriesraw.csv".FormatString(
                        DateTime.Now.AddMinutes(-5).ToString("yyyyMMdd.HHmmzzz"), 
                        DateTime.Now.ToString("yyyyMMdd.HHmmzzz"))).Replace(":", string.Empty);
            Console.WriteLine("logFileName: {0}", logFileName);
        }

        /// <summary>
        /// The simulate traffic repo not complete update test.
        /// </summary>
        [TestCategory("Traffic.Repo.FirstTime")]
        [TestMethod]

        // [Ignore]
        public void SimulateTrafficRepoNotCompleteUpdateTest()
        {
            LogStateChangeInComplete();
            _trafficRepo.UpdateRawLog();
            var index = _trafficRepo.Configuration.GetIndexFile();
            Console.WriteLine("index: \n {0}", index.ToJson(JsonFormatting.Indented));
        }

        /// <summary>
        /// The log state change in complete.
        /// </summary>
        public void LogStateChangeInComplete()
        {
            var index = _trafficRepo.Configuration.GetIndexFile();
            foreach (
                var logFileIndex in index.Where(w => w.State != LogProcessState.Add || w.State != LogProcessState.Lock))
            {
                if (File.Exists(logFileIndex.CurrentFileName))
                {
                    _trafficRepo.Configuration.LogFileProcess(logFileIndex.CurrentFileName, LogProcessState.Lock);
                }
            }
        }

        /// <summary>
        /// The first time run traffic repo and get data test.
        /// </summary>
        [TestCategory("Traffic.Repo.FirstTime")]
        [TestMethod]
        public void FirstTimeRunTrafficRepoAndGetDataTest()
        {
            // Reset logFolder
            // ResetLogFolder(_trafficRepo);
            ITrafficRepository tmpRepo = new TrafficRepository();
            tmpRepo.Configuration.LogFolder = Path.Combine(Path.GetTempPath(), "TrafficTempLog");
            TempLogFolder(_trafficRepo, tmpRepo);

            var thisTimer = Stopwatch.StartNew();
            var sampleId = GetSampleNodeId;
            var trafficNode = tmpRepo.GetTrafficNodeSingle(sampleId);
            Assert.AreEqual(sampleId, trafficNode.NetworkNodeId);

            Console.WriteLine(sampleId + " Node Info: \n {0}", trafficNode.Information);
            thisTimer.Stop();
            Console.WriteLine("Span Time: {0}", thisTimer.Elapsed.ToFriendlyDisplay());

            Console.WriteLine("Log Folder Information");
            Console.WriteLine(tmpRepo.Configuration.LogFolderInformation());

            // Delete Log Folder
            Directory.Delete(tmpRepo.Configuration.LogFolder, true);
        }

        /// <summary>
        /// The first time run traffic repo and get data multi log test.
        /// </summary>
        [TestCategory("Traffic.Repo.FirstTime")]
        [TestMethod]
        public void FirstTimeRunTrafficRepoAndGetDataMultiLogTest()
        {
            // Reset logFolder
            // ResetLogFolder(_trafficRepo);
            ITrafficRepository tmpRepo = new TrafficRepository();
            tmpRepo.Configuration.LogFolder = Path.Combine(Path.GetTempPath(), "TrafficMultiTempLog");
            tmpRepo.Configuration.LogFileFilter.Add(".delme");

            ITrafficRepository multiLogRepo = new TrafficRepository(GetConfig());
            multiLogRepo.Configuration.LogFileFilter.Add(".delme");
            TempLogFolder(multiLogRepo, tmpRepo);

            var thisTimer = Stopwatch.StartNew();
            var sampleId = GetSampleNodeId;
            var trafficNode = tmpRepo.GetTrafficNodeSingle(sampleId);
            Assert.AreEqual(sampleId, trafficNode.NetworkNodeId);

            Console.WriteLine(sampleId + " Node Info: \n {0}", trafficNode.Information);
            thisTimer.Stop();
            Console.WriteLine("Span Time: {0}", thisTimer.Elapsed.ToFriendlyDisplay());

            Console.WriteLine("Log Folder Information");
            Console.WriteLine(tmpRepo.Configuration.LogFolderInformation());

            // Delete Log Folder
            Directory.Delete(tmpRepo.Configuration.LogFolder, true);
        }

        /// <summary>
        /// The temp log folder.
        /// </summary>
        /// <param name="trafficRepo">
        /// The traffic repo.
        /// </param>
        /// <param name="tmpRepo">
        /// The tmp repo.
        /// </param>
        private void TempLogFolder(ITrafficRepository trafficRepo, ITrafficRepository tmpRepo)
        {
            try
            {
                Directory.CreateDirectory(tmpRepo.Configuration.LogFolder);

                // Copy all Log
                foreach (var logFileIndex in trafficRepo.Configuration.GetIndexFile())
                {
                    var tmpLog = Path.Combine(tmpRepo.Configuration.LogFolder, logFileIndex.FileName.GetFileName());
                    if (File.Exists(logFileIndex.CurrentFileName))
                    {
                        File.Copy(logFileIndex.CurrentFileName, tmpLog, true);
                    }
                }
            }
            catch (Exception exp)
            {
                Console.WriteLine(exp.Message);
            }
            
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
        /// The it should empty when no log folder.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.Empty")]
        public void ItShouldEmptyWhenNoLogFolder()
        {
            // own Repo
            ITrafficRepository trafficEmptyRepo = new TrafficRepository();

            trafficEmptyRepo.Configuration.LogFolder = @"NoLogFolder";
            Console.WriteLine(
                "{0} Directory exist? : {1}", 
                trafficEmptyRepo.Configuration.LogFolder, 
                Directory.Exists(trafficEmptyRepo.Configuration.LogFolder));
            var sampleId = GetSampleNodeId;
            var trafficNode = trafficEmptyRepo.GetTrafficNodeSingle(sampleId);
            Assert.AreNotEqual(sampleId, trafficNode.NetworkNodeId);

            Console.WriteLine("Nodes Raw: {0}", trafficNode.ToJson(JsonFormatting.Indented));

            // Delete All
            if (Directory.Exists(trafficEmptyRepo.Configuration.LogFolder))
            {
                Directory.Delete(trafficEmptyRepo.Configuration.LogFolder, true);
            }

            Assert.AreEqual(false, Directory.Exists(trafficEmptyRepo.Configuration.LogFolder));
        }

        /// <summary>
        /// The it should empty when no data and log file in log folder.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.Empty")]
        public void ItShouldEmptyWhenNoDataAndLogFileInLogFolder()
        {
            // own Repo
            ITrafficRepository trafficEmptyRepo = new TrafficRepository();

            trafficEmptyRepo.Configuration.LogFileFilter = ".wrong".Split().ToList();
            var sampleId = this.GetSampleNodeId;
            var trafficNode = trafficEmptyRepo.GetTrafficNodeSingle(sampleId);
            Assert.AreNotEqual(sampleId, trafficNode.NetworkNodeId);

            Console.WriteLine("Nodes Raw: {0}", trafficNode.ToJson(JsonFormatting.Indented));

            if (Directory.Exists(trafficEmptyRepo.Configuration.LogFolder))
            {
                Directory.Delete(trafficEmptyRepo.Configuration.LogFolder, true);
            }
        }

        #endregion

        #region Update

        /// <summary>
        /// The update traffic logs async test.
        /// </summary>
        [TestMethod]
        [Ignore]
        [TestCategory("Traffic.Repo.Update")]
        public void UpdateTrafficLogsAsyncTest()
        {
            var trafficRepo = new TrafficRepository(GetConfig());

            trafficRepo.Configuration.LogFileFilter = "delme".Split().ToList();

            var tasks = new List<Task<TrafficNodes>> { trafficRepo.UpdateTrafficLogsAsync() };

            // Do other work
            var trafficGroup = trafficRepo.GetTrafficGroupIdList();
            Console.WriteLine("Number of GroupId: {0}", trafficGroup.Count);

            // Finally wait for all task
            Task.WhenAll(tasks).Wait();

            // Done
            Console.WriteLine("After Update, Call Again.");
            trafficGroup = trafficRepo.GetTrafficGroupIdList();
            Assert.AreNotEqual(0, trafficGroup.Count);
            Console.WriteLine("Number of GroupId: {0}", trafficGroup.Count);
        }

        /// <summary>
        /// The update traffic raw log test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.Update")]
        public void UpdateTrafficRawLogTest()
        {
            //_trafficRepo.Configuration.LogFormatType = LogFormatType.Overwrite;
            //_trafficRepo.Configuration.LogFolder = @"D:\FET\RSTNdebug\RSTN";
            _trafficRepo.UpdateRawLog();
        }

        /// <summary>
        /// The update traffic raw log db update test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.Update")]
        [Ignore]
        public void UpdateTrafficRawLogDbUpdateTest()
        {
            // _trafficRepo.Configuration.LogFormatType = LogFormatType.Overwrite;
            _trafficRepo.Configuration.LogFolder = @"D:\FET\RSTNLog";
            _trafficRepo.Configuration.StatusDbServer = ".";
            _trafficRepo.Configuration.StatusDatabase = "StatusActivityLoggerDev";
            _trafficRepo.Configuration.StatusDbIntegratedSecurity = true;
            _trafficRepo.Configuration.StatusCalcProfilePath = @"D:\FET\CalculationProfile.xml";
            _trafficRepo.Configuration.StatusDbGroomingPeriod = TimeSpan.FromDays(10);
            _trafficRepo.Configuration.WriteJsonFile(@"D:\FET\Config.Sample.conf", jsonFormat: JsonFormatting.Indented);
            _trafficRepo.UpdateRawLog();
        }

        /// <summary>
        /// The convert to data entry item values test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Status")]
        [Ignore]
        public void ConvertToDataEntryItemValuesTest()
        {
            _trafficRepo.Configuration.LogFolder = @"D:\FET\RSTNLog";
            _trafficRepo.Configuration.StatusDbServer = ".";
            _trafficRepo.Configuration.StatusDatabase = "StatusActivityLoggerDev";
            _trafficRepo.Configuration.StatusDbIntegratedSecurity = true;
            _trafficRepo.Configuration.StatusCalcProfilePath = @"D:\FET\CalculationProfile.xml";

            var dataEntryValues =
                _trafficRepo.GetTrafficNodes()
                    .ConvertToDataEntryItemValues(
                        _trafficRepo.Configuration.GetStatusServerConfiguration

                    // "AddParams"
                    );

            Console.WriteLine("Profile,DataSource,Method,ItemName,DataValue,DataType,NodeId,Value");
            foreach (var dataEntryItemValue in dataEntryValues)
            {
                Console.WriteLine(
                    "{0},{1},{2},{3},{4},{5},{6},{7}", 
                    dataEntryItemValue.ProfileName, 
                    dataEntryItemValue.DataSource, 
                    dataEntryItemValue.MethodName, 
                    dataEntryItemValue.ItemName, 
                    dataEntryItemValue.DataValue, 
                    dataEntryItemValue.GetDataType, 
                    dataEntryItemValue.GetNodeId, 
                    dataEntryItemValue.Value);
            }
        }

        #endregion

        #region TrafficNode

        /// <summary>
        /// The get in complete nodes test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode.InComplete")]
        public void GetInCompleteNodesTest()
        {
            var trafficNodes = _trafficRepo.GetInCompleteNodes();
            Assert.AreNotEqual(0, trafficNodes.Count);

            trafficNodes.SaveInCompleteCsv(@".\Incompletelist");

            trafficNodes.PrintTrafficNode("Sample of InComplete Nodes");
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodeSingleDebugTest()
        {
            var testNode = "cHINA-T320_\"Routing Engine 1\"_<9><2><0><0>";
            var trafficNode = _trafficRepo.GetTrafficNodeSingle(testNode);
            Assert.AreEqual(true, testNode.Equals(trafficNode.NetworkNodeId,StringComparison.OrdinalIgnoreCase));

            Console.WriteLine(testNode + " Node Info: \n {0}", trafficNode.Information);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodeSingleNotMatchDebugTest()
        {
            var testNode = "CHINA-T320_\"Routing Engine 1\"_<9><2><0>";
            var trafficNode = _trafficRepo.GetTrafficNodeSingle(testNode);
            Assert.AreEqual(null, trafficNode.NetworkNodeId, trafficNode.NetworkNodeId);
            Assert.AreEqual(false, testNode.Equals(trafficNode.NetworkNodeId, StringComparison.OrdinalIgnoreCase), trafficNode.NetworkNodeId);

            Console.WriteLine(testNode + " Node Info: \n {0}", trafficNode.Information);
        }


        /// <summary>
        /// The get traffic node single test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodeSingleTest()
        {
            var testNode = GetSampleNodeId;
            var trafficNode = _trafficRepo.GetTrafficNodeSingle(testNode);
            Assert.AreEqual(testNode, trafficNode.NetworkNodeId);

            Console.WriteLine(testNode + " Node Info: \n {0}", trafficNode.Information);
        }

        /// <summary>
        /// The get traffic node single ignore case test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodeSingleIgnoreCaseTest()
        {
            var sampleId = GetSampleNodeId.ToLower();
            var trafficNode = _trafficRepo.GetTrafficNodeSingle(sampleId);
            Assert.AreEqual(true, sampleId.Equals(trafficNode.NetworkNodeId,StringComparison.OrdinalIgnoreCase));

            Console.WriteLine(sampleId + " Node Info: \n {0}", trafficNode.Information);
        }

        /// <summary>
        /// The get traffic node single filter test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodeSingleFilterTest()
        {
            var filter = new TrafficFilter { GroupId = GetSampleGroupId };
            var trafficNode = _trafficRepo.GetTrafficNodeSingle(filter);
            Assert.AreEqual(filter.GroupId, trafficNode.GroupId);

            Console.WriteLine("GroupId: {0} Filter Single Node Info: \n {1}", filter.GroupId, trafficNode.Information);
        }

        /// <summary>
        /// The get traffic node single filter should empty when not found test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodeSingleFilterShouldEmptyWhenNotFoundTest()
        {
            var filter = new TrafficFilter { GroupId = GetSampleGroupId, NetworkNodeId = "NONExist" };
            var trafficNode = _trafficRepo.GetTrafficNodeSingle(filter);
            Assert.AreEqual(null, trafficNode.GroupId);

            Console.WriteLine("NotFound Single Node Info: \n {0}", trafficNode.Information);
        }

        /// <summary>
        /// The get traffic nodes all test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesAllTest()
        {
            // const int totalNodes = 15967;
            var trafficNodes = _trafficRepo.GetTrafficNodes();
            Assert.AreNotEqual(0, trafficNodes.Count);

            // Assert.AreEqual(totalNodes, trafficNodes.Count);
            Console.WriteLine("TrafficNodes Info: \n {0}", trafficNodes.Information);

            trafficNodes.PrintTrafficNode("Sample of All Nodes");
        }

        /// <summary>
        /// The get traffic nodes filter test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesFilterTest()
        {
            var filter = new TrafficFilter { GroupId = GetSampleGroupId };
            var trafficNodes = _trafficRepo.GetTrafficNodes(filter);
            Assert.AreNotEqual(0, trafficNodes.Count);
            Console.WriteLine("TrafficNodes Info: \n {0}", trafficNodes.Information);
            trafficNodes.PrintTrafficNode("Sample In Group Filter " + filter.GroupId);
        }

        /// <summary>
        /// The get traffic nodes empty filter test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesEmptyFilterTest()
        {
            var filter = new TrafficFilter();
            var trafficNodes = _trafficRepo.GetTrafficNodes(filter);
            Assert.AreNotEqual(0, trafficNodes.Count);
            var filter2 = new TrafficFilter { GroupId = string.Empty, NetworkNodeId = string.Empty };
            trafficNodes = _trafficRepo.GetTrafficNodes(filter2);
            Assert.AreNotEqual(0, trafficNodes.Count);
        }

        /// <summary>
        /// The get traffic nodes filter memory test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesFilterMemoryTest()
        {
            var filter = new TrafficFilter { GroupId = GetSampleGroupId };
            var trafficNodes = _trafficRepo.GetTrafficNodes(filter);
            Assert.AreNotEqual(0, trafficNodes.Count);
            Console.WriteLine("TrafficNodes Info: \n {0}", trafficNodes.Information);
            trafficNodes.PrintTrafficNode("Sample In Group Filter " + filter.GroupId);

            for (var i = 0; i < 20; i++)
            {
                var filter2 = new TrafficFilter();
                filter2.GroupId = _trafficRepo.GetTrafficNodes().Last().GroupId;
                trafficNodes = _trafficRepo.GetTrafficNodes(filter2);
                Assert.AreNotEqual(0, trafficNodes.Count);
                Console.WriteLine("TrafficNodes Info: \n {0}", trafficNodes.Information);
                trafficNodes.PrintTrafficNode("Sample In Group Filter " + filter.GroupId);
            }
        }

        /// <summary>
        /// The get traffic nodes filter split test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesFilterSplitTest()
        {
            var filter = new TrafficFilter { GroupId = GetSampleGroupIds };
            var trafficNodes = _trafficRepo.GetTrafficNodes(filter);
            Assert.AreNotEqual(0, trafficNodes.Count);
            Console.WriteLine("TrafficNodes Info: \n {0}", trafficNodes.Information);
            trafficNodes.PrintTrafficNode("Sample In Group Filter " + filter.GroupId);
        }

        /// <summary>
        /// The get traffic nodes filter should empty when not found test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesFilterShouldEmptyWhenNotFoundTest()
        {
            var filter = new TrafficFilter { GroupId = "FKHPE.JRT001", NetworkNodeId = "NONExist" };
            var trafficNodesEmpty = _trafficRepo.GetTrafficNodes(filter);
            Assert.AreEqual(0, trafficNodesEmpty.Count);
            Console.WriteLine("TrafficNodes Info: \n {0}", trafficNodesEmpty.Information);
        }

        /// <summary>
        ///     Gets the empty value test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Node.NonComplete")]
        public void GetEmptyValueTest()
        {
            // const int totalNodes = 15967;
            var emptyNodes = _trafficRepo.GetTrafficNodes().GetEmptyValue();

            Console.WriteLine("There are {0} non Complete Nodes", emptyNodes.Count);
            Console.WriteLine("===== ===== ===== =====" + "\n\n");
            Assert.AreNotEqual(0, emptyNodes.Count);

            // Assert.AreNotEqual(totalNodes, emptyNodes.Count);
            Console.WriteLine();
            emptyNodes.PrintTrafficNode("Sample Empty 10 nodes.", 10);

            Console.WriteLine();
            emptyNodes.OrderBy(o => o.InterfaceInboundPPS).PrintTrafficNode("Sample 5 interfaceInbound nodes.");

            emptyNodes.OrderBy(o => o.InterfaceOutboundPPS).PrintTrafficNode("Sample 5 InterfaceOutboundPPS nodes.");

            emptyNodes.OrderBy(o => o.UniversalInboundErrorPDU)
                .PrintTrafficNode("Sample 5 UniversalInboundErrorPDU nodes.");

            emptyNodes.OrderBy(o => o.UniversalOutboundErrorPDU)
                .PrintTrafficNode("Sample 5 UniversalOutboundErrorPDU nodes.");

            emptyNodes.OrderBy(o => o.UniversalThroughputInboundBPS)
                .PrintTrafficNode("Sample 5 UniversalThroughputInboundBPS nodes.");

            emptyNodes.OrderBy(o => o.UniversalThroughputOutboundBPS)
                .PrintTrafficNode("Sample 5 UniversalThroughputOutboundBPS nodes.");
        }

        #endregion

        #region TrafficGroup

        /// <summary>
        /// The get traffic group summary single test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupSummarySingleTest()
        {
            var sampleGroup = GetSampleGroupId;
            var groupView = _trafficRepo.GetTrafficGroupSummarySingle(sampleGroup);
            Assert.AreEqual(sampleGroup, groupView.GroupId);
            Console.WriteLine(sampleGroup + " Summary: \n {0}", groupView);
        }

        /// <summary>
        /// The get traffic group summary single test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupSummarySingleEmptyTest()
        {
            var sampleGroup = this.GetSampleGroupId.Left(5);
            var groupView = _trafficRepo.GetTrafficGroupSummarySingle(sampleGroup);
            Assert.AreNotEqual(sampleGroup, groupView.GroupId);
            Console.WriteLine(sampleGroup + " Summary: \n {0}", groupView);
        }

        /// <summary>
        /// The get traffic group summary single filter test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupSummarySingleFilterTest()
        {
            var filter = new TrafficFilter { GroupId = GetSampleGroupId };
            var groupView = _trafficRepo.GetTrafficGroupSummarySingle(filter);
            Assert.AreEqual(filter.GroupId, groupView.GroupId);
            Console.WriteLine("{0} Summary: \n {1}", groupView.GroupId, groupView);
        }

        /// <summary>
        /// The get traffic group summary single filter should emplty when not found test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupSummarySingleFilterShouldEmpltyWhenNotFoundTest()
        {
            var filter = new TrafficFilter { GroupId = GetSampleGroupId, NetworkNodeId = "NONExist" };
            var groupView = _trafficRepo.GetTrafficGroupSummarySingle(filter);
            Assert.AreNotEqual(filter.GroupId, groupView.GroupId);
            Console.WriteLine("{0} Summary: \n {1}", groupView.GroupId, groupView);
        }

        /// <summary>
        /// The get traffic group summary test.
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
        /// The get traffic group summary filter test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupSummaryFilterTest()
        {
            var filter = new TrafficFilter { GroupId = GetSampleGroupId };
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
            var filter = new TrafficFilter { GroupId = GetSampleGroupId, NetworkNodeId = "NONExist" };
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
            var groupIdViewList = _trafficRepo.GetTrafficGroupIdSingle(GetSampleGroupId);
            Assert.AreNotEqual(0, groupIdViewList.Count);

            Console.WriteLine("{0} Summary: \n {1}", groupIdViewList.GroupId, groupIdViewList.Information);
        }

        /// <summary>
        /// The get traffic group id single filter test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdSingleFilterTest()
        {
            var filter = new TrafficFilter { GroupId = GetSampleGroupId };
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
            var filter = new TrafficFilter { GroupId = GetSampleGroupId, NetworkNodeId = "NON Exist" };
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
            // var totalGroup = 112;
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
            var filter = new TrafficFilter
                             {
                                 // GroupId = "FKHPE.JRT"
                                 GroupId = GetSampleGroupId.Left(2)
                             };
            var groupIdViewLists = _trafficRepo.GetTrafficGroupIdList(filter);
            Assert.AreNotEqual(0, groupIdViewLists.Count);

            groupIdViewLists.DebugPrintGroupIdList();
        }

        /// <summary>
        /// The get traffic group id list filter split test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdListFilterSplitTest()
        {
            // arrange
            // var totalGroup = 112;
            var filter = new TrafficFilter { GroupId = GetSampleGroupIds };
            var groupIdViewLists = _trafficRepo.GetTrafficGroupIdList(filter);
            Assert.AreNotEqual(0, groupIdViewLists.Count);
            Assert.AreNotEqual(_trafficRepo.GetTrafficGroupIdList().Count, groupIdViewLists.Count);

            Console.WriteLine("Total GroupId List: {0}", groupIdViewLists.Count);
            foreach (var trafficGroupIdListView in groupIdViewLists.OrderBy(o => o.GroupId))
            {
                Console.WriteLine("GroupId: {0}", trafficGroupIdListView.GroupId);
            }

            // groupIdViewLists.DebugPrintGroupIdList();
        }

        /// <summary>
        /// The get traffic group id list filter node label style test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdListFilterNodeLabelStyleTest()
        {
            // arrange
            var totalGroup = _trafficRepo.GetTrafficGroupIdList().Count;

            var filter = new TrafficFilter { NetworkNodeId = GetSampleNodeId };
            var groupIdViewLists = _trafficRepo.GetTrafficGroupIdList(filter);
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

            // groupIdViewLists.DebugPrintGroupIdList();
        }

        /// <summary>
        /// The get traffic group id single filter node label style test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdSingleFilterNodeLabelStyleTest()
        {
            // arrange
            var totalGroup = _trafficRepo.GetTrafficGroupIdList().Count;

            var filter = new TrafficFilter { NetworkNodeId = GetSampleNodeId };
            var groupIdView = _trafficRepo.GetTrafficGroupIdSingle(filter);
            Assert.AreNotEqual(0, groupIdView.Count);
            Assert.AreNotEqual(totalGroup, groupIdView.Count);

            Console.WriteLine("Total GroupId List: {0}", groupIdView.Count);
            Console.WriteLine("GroupId: {0}", groupIdView.GroupId);
            foreach (var trafficNode in groupIdView.TrafficNodeList)
            {
                Console.WriteLine("TrafficNode: {0}", trafficNode);
            }

            // groupIdViewLists.DebugPrintGroupIdList();
        }

        /// <summary>
        /// The get traffic group id list filter should empty when not found test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNodeGroup")]
        public void GetTrafficGroupIdListFilterShouldEmptyWhenNotFoundTest()
        {
            var filter = new TrafficFilter { GroupId = GetSampleGroupId, NetworkNodeId = "NONExist" };
            var groupIdViewLists = _trafficRepo.GetTrafficGroupIdList(filter);
            Assert.AreEqual(0, groupIdViewLists.Count);

            groupIdViewLists.DebugPrintGroupIdList();
        }

        #endregion
    }

    /// <summary>
    /// The print extensions traffic node.
    /// </summary>
    public static class PrintExtensionsTrafficNode
    {
        /// <summary>
        /// Prints the traffic note.
        /// </summary>
        /// <param name="trafficNodes">
        /// The traffic nodes which you want to print.
        /// </param>
        /// <param name="title">
        /// The title.
        /// </param>
        /// <param name="limit">
        /// The limit of output.
        /// </param>
        public static void PrintTrafficNode(
            this IEnumerable<TrafficNode> trafficNodes, 
            string title = "", 
            int limit = 5)
        {
            if (string.Equals(title, string.Empty))
            {
                Console.WriteLine(title);
            }

            Console.WriteLine("=== === === === === === === === " + "\n\n");
            foreach (var trafficNode in trafficNodes.Take(limit))
            {
                Console.WriteLine(trafficNode.Information);
            }

            Console.WriteLine("  =====    =====    =====    =====  " + "\n\n");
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
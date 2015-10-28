#region

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper.FET;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

#endregion

namespace FET.TrafficLog.Test
{
    /// <summary>
    ///     Class TrafficRepoTest.
    /// </summary>
    [TestClass]
    public class TrafficRepositoryTest
    {
        /// <summary>
        ///     The _traffic repo we call in this class.
        /// </summary>
        private readonly ITrafficRepository _trafficRepo = new TrafficRepository(GetConfig());

        private static LogFileConfiguration GetConfig()
        {
            return LogFileConfiguration.LogFolderSet(@"SampleLog\Traffic");
        }

        [TestMethod]
        [TestCategory("Traffic.Repo")]
        public void CallTrafficRepoThenChangeLogFolderTest()
        {
            //own Repo
            ITrafficRepository trafficRepo = new TrafficRepository();

            trafficRepo.Configuration.LogFolder = @"F:\Temp\SampleLog\Traffic";
            Console.WriteLine("{0} Directory exist? : {1}"
                , trafficRepo.Configuration.LogFolder
                , Directory.Exists(trafficRepo.Configuration.LogFolder));
            var trafficAll = trafficRepo.GetTrafficNodes();

            Assert.AreNotEqual(0, trafficAll.Count);
            Console.WriteLine("Number of Traffic Node: " + trafficAll.Count);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo")]
        public void CallTrafficGroupIdListChangeLogFolderTest()
        {
            //own Repo
            ITrafficRepository trafficRepo = new TrafficRepository();

            trafficRepo.Configuration.LogFolder = @"F:\Temp\SampleLog\Traffic";

            var groupIdList = trafficRepo.GetTrafficGroupIdList();
            Console.WriteLine("TrafficGroupIdList Count: {0}", groupIdList.Count);

            Assert.AreNotEqual(0, groupIdList.Count);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.Empty")]
        public void ItShouldEmptyWhenNoLogFolderTest()
        {
            //own Repo
            ITrafficRepository trafficEmptyRepo = new TrafficRepository();

            trafficEmptyRepo.Configuration.LogFolder = @"NoLogFolder";
            Console.WriteLine("{0} Directory exist? : {1}"
                , trafficEmptyRepo.Configuration.LogFolder
                , Directory.Exists(trafficEmptyRepo.Configuration.LogFolder));
            var trafficNode = trafficEmptyRepo.GetTrafficNodeSingle("FKHPE.JRT001_If<13>");
            Assert.AreNotEqual("FKHPE.JRT001_If<13>", trafficNode.NetworkNodeId);

            Assert.AreEqual(false, Directory.Exists(trafficEmptyRepo.Configuration.LogFolder));
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.Empty")]
        public void ItShouldEmptyWhenNoDataAndLogFileInLogFolderTest()
        {
            //own Repo
            ITrafficRepository trafficEmptyRepo = new TrafficRepository();

            trafficEmptyRepo.Configuration.LogFileFilter = ".wrong".Split().ToList();

            var trafficAll = trafficEmptyRepo.GetTrafficNodes();

            Assert.AreEqual(0, trafficAll.Count);
            Console.WriteLine("Number of Traffic Node: " + trafficAll.Count);

        }

        #region InitTest

        [TestCategory("Traffic.Repo.FirstTime")]
        [TestMethod]
        public void FirstTimeRunTrafficRepoAndGetDataTest()
        {
            ITrafficRepository tmpRepo = new TrafficRepository();
            tmpRepo.Configuration.LogFolder = Path.Combine(Path.GetTempPath(), "TrafficTempLog");
            TempLogFolder(_trafficRepo, tmpRepo);

            var thisTimer = Stopwatch.StartNew();
            var trafficNode = tmpRepo.GetTrafficNodeSingle("FKHPE.JRT001_If<13>");
            Assert.AreEqual("FKHPE.JRT001_If<13>", trafficNode.NetworkNodeId);

            Console.WriteLine("FKHPE.JRT001_If<13> Node Info: \n {0}",
                trafficNode.Information);
            thisTimer.Stop();
            Console.WriteLine("Span Time: {0}s", thisTimer.Elapsed.TotalSeconds);

            Console.WriteLine("Log Folder Information");
            Console.WriteLine(tmpRepo.Configuration.LogFolderInformation());

            //Delete Log Folder
            Directory.Delete(tmpRepo.Configuration.LogFolder, true);
        }

        [TestCategory("Traffic.Repo.FirstTime")]
        [TestMethod]
        public void FirstTimeRunTrafficRepoAndGetDataMultiLogTest()
        {
            ITrafficRepository tmpRepo = new TrafficRepository();
            tmpRepo.Configuration.LogFolder = Path.Combine(Path.GetTempPath(), "TrafficMultiTempLog");
            tmpRepo.Configuration.LogFileFilter.Add(".delme");

            ITrafficRepository multiLogRepo = new TrafficRepository(GetConfig());
            multiLogRepo.Configuration.LogFileFilter.Add(".delme");
            TempLogFolder(multiLogRepo, tmpRepo);

            var thisTimer = Stopwatch.StartNew();
            var trafficNode = tmpRepo.GetTrafficNodeSingle("FKHPE.JRT001_If<13>");
            Assert.AreEqual("FKHPE.JRT001_If<13>", trafficNode.NetworkNodeId);

            Console.WriteLine("FKHPE.JRT001_If<13> Node Info: \n {0}",
                trafficNode.Information);
            thisTimer.Stop();
            Console.WriteLine("Span Time: {0}s", thisTimer.Elapsed.TotalSeconds);

            Console.WriteLine("Log Folder Information");
            Console.WriteLine(tmpRepo.Configuration.LogFolderInformation());

            //Delete Log Folder
            Directory.Delete(tmpRepo.Configuration.LogFolder, true);
        }

        private void TempLogFolder(ITrafficRepository trafficRepo, ITrafficRepository tmpRepo)
        {
            Directory.CreateDirectory(tmpRepo.Configuration.LogFolder);

            //            Copy all Log
            foreach (var logFileIndex in trafficRepo.Configuration.GetIndexFile())
            {
                var tmpLog = Path.Combine(tmpRepo.Configuration.LogFolder,
                    Path.GetFileName(logFileIndex.FileName));
                File.Copy(logFileIndex.CurrentFileName, tmpLog, true);
            }
        }

        #endregion

        #region Update

        [TestMethod]
        [TestCategory("Traffic.Repo.Update")]
        public void UpdateTrafficLogsAsyncTest()
        {
            var tasks = new List<Task<TrafficNodes>>
            {
                _trafficRepo.UpdateTrafficLogsAsync()
            };
            //Do other work


            var trafficGroup = _trafficRepo.GetTrafficGroupIdList();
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
        [TestCategory("Traffic.Repo.Update")]
        public void UpdateTrafficRawLogTest()
        {
            //Direct Call UpdateTrafficRawLog
            _trafficRepo.UpdateRawLog();
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.Update")]
        public void UpdateTrafficRawLogOnAllCallTest()
        {
            //Set Update Raw when call Method.
            _trafficRepo.Configuration.UpdateLogOnCall = true;


            var trafficGroup = _trafficRepo.GetTrafficGroupIdList();
            Console.WriteLine("Number of GroupId: {0}", trafficGroup.Count);
        }

        #endregion
    }
}
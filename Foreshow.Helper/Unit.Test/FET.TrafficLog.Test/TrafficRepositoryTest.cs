using System;
using System.IO;
using System.Linq;
using Foreshow.Helper.FET;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FET.TrafficLog.Test
{
    /// <summary>
    ///     Class TrafficRepoTest.
    /// </summary>
    [TestClass]
    public class TrafficRepositoryTest
    {
        private static readonly LogFileConfiguration CONFIG = new LogFileConfiguration
        {
            LogFolder = @"SampleLog\Traffic"
        };

        /// <summary>
        ///     The _traffic repo we call in this class.
        /// </summary>
        private readonly ITrafficRepository _trafficRepo = new TrafficRepository(CONFIG);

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
            TrafficNode trafficNode = trafficRepo.GetTrafficNodeSingle("FKHPE.JRT001_If<13>");
            Assert.AreEqual("FKHPE.JRT001_If<13>", trafficNode.NetworkNodeId);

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
            TrafficNode trafficNode = trafficEmptyRepo.GetTrafficNodeSingle("FKHPE.JRT001_If<13>");
            Assert.AreNotEqual("FKHPE.JRT001_If<13>", trafficNode.NetworkNodeId);

            //Delete All
            Directory.Delete(trafficEmptyRepo.Configuration.LogFolder, true);

            Assert.AreEqual(false, Directory.Exists(trafficEmptyRepo.Configuration.LogFolder));
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.Empty")]
        public void ItShouldEmptyWhenNoDataAndLogFileInLogFolderTest()
        {
            //own Repo
            ITrafficRepository trafficEmptyRepo = new TrafficRepository();

            trafficEmptyRepo.Configuration.LogFileFilter = ".wrong".Split().ToList();
            TrafficNode trafficNode = trafficEmptyRepo.GetTrafficNodeSingle("FKHPE.JRT001_If<13>");
            Assert.AreNotEqual("FKHPE.JRT001_If<13>", trafficNode.NetworkNodeId);

            Directory.Delete(trafficEmptyRepo.Configuration.LogFolder, true);
        }
    }
}
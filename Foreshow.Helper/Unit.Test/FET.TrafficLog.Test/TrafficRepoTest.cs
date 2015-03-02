using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.FET;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FET.TrafficLog.Test
{
    /// <summary>
    ///     Class TrafficRepoTest.
    /// </summary>
    [TestClass]
    public class TrafficRepoTest
    {
        /// <summary>
        ///     The Log File configuration
        /// </summary>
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
        public void CleanLogFolder()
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
        public void TrafficLogsUpdateTest()
        {
            _trafficRepo.UpdateTrafficRawLog(false);
            var trafficGroup =  _trafficRepo.GetTrafficGroupIdList();

            Assert.AreEqual(112,trafficGroup.Count);
            Console.WriteLine("Number of GroupId: {0}",trafficGroup.Count);

        }
        [TestMethod]
        [TestCategory("Traffic.Repo")]
        public void TrafficLogsUpdateMultiTest()
        {
            _trafficRepo.Configuration.LogFileFilter = "delme".Split().ToList();
            _trafficRepo.UpdateTrafficRawLog(false);
            var trafficGroup = _trafficRepo.GetTrafficGroupIdList();
            Assert.AreEqual(112, trafficGroup.Count);
            Console.WriteLine("Number of GroupId: {0}", trafficGroup.Count);
        }
        [TestMethod]
        [TestCategory("Traffic.Repo")]
        public void TrafficLogsUpdateAsyncTest()
        {
            _trafficRepo.Configuration.LogFileFilter = "delme".Split().ToList();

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
        [TestCategory("Traffic.Repo")]
        public void CleanLogFolderTest()
        {
            _trafficRepo.Configuration.HistorySavePeriod = new TimeSpan(0,0,0);
            Console.WriteLine(_trafficRepo.CleanLogFolder()); 

        }
    }
}
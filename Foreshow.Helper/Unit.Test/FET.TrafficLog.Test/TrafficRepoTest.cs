using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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

        /// <summary>
        ///     Traffics the repo first time test.
        /// </summary>
        [TestMethod]
        [Priority(0)]
        [TestCategory("Traffic.FirstTime")]
        //[Ignore]
        public void TrafficRepoFirstTimeTest()
        {
            //arrange
            int totalNodes = 15967;

            var fileHelper = new FileHelper();
            // Clear History
            foreach (string histFile in fileHelper.GetAllFiles(_trafficRepo.Configuration.HistoryFolder, ".bin"))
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
            foreach (string cacheFile in fileHelper.GetAllFiles(_trafficRepo.Configuration.CacheFolder, ".bin"))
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
            foreach (string bkFile in fileHelper.GetAllFiles(_trafficRepo.Configuration.BackupFolder, ".saved"))
            {
                string logFile = Path.Combine(_trafficRepo.Configuration.LogFolder,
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

            TrafficNodes allNodes = _trafficRepo.GetTrafficNodes();
            Console.WriteLine("We have {0} Nodes in Log File. vs {1} Nodes Found."
                , totalNodes
                , allNodes.Count);
            Assert.AreEqual(totalNodes, allNodes.Count);


            Console.WriteLine("=====".Repeat(4) + "\n\n");
            List<string> historyCount = fileHelper.GetAllFiles(_trafficRepo.Configuration.HistoryFolder, ".bin");
            Console.WriteLine("We save 1 history file in {0}. and we found {1} file",
                _trafficRepo.Configuration.HistoryFolder,
                historyCount.FirstOrDefault().GetFileName());
            Assert.AreEqual(1, historyCount.Count);

            List<string> cacheCount = fileHelper.GetAllFiles(_trafficRepo.Configuration.CacheFolder, ".bin");
            Console.WriteLine("We save 1 cache file in {0}. and we found {1} file",
                _trafficRepo.Configuration.CacheFolder,
                cacheCount.FirstOrDefault().GetFileName());
            Assert.AreEqual(1, cacheCount.Count);

            List<string> bkCount = fileHelper.GetAllFiles(_trafficRepo.Configuration.BackupFolder, ".saved");
            Console.WriteLine("We save 1 backup file in {0}. and we found {1} file",
                _trafficRepo.Configuration.BackupFolder,
                bkCount.FirstOrDefault().GetFileName());
            Assert.AreEqual(1, bkCount.Count);

            List<string> logCount = fileHelper.GetAllFiles(_trafficRepo.Configuration.LogFolder, ".csv");

            Assert.AreEqual(0, logCount.Count);
            if (logCount.Count > 0)
            {
                Console.WriteLine("All Log file need to be saved in {0}. and we found {1} file : {2}",
                    _trafficRepo.Configuration.LogFolder,
                    logCount.Count,
                    logCount.FirstOrDefault().GetFileName());
            }
        }
    }
}
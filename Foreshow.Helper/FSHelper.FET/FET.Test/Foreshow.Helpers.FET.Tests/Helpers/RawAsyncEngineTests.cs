// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RawAsyncEngineTests.cs" company="">
//   
// </copyright>
// <summary>
//   The raw async engine tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Helpers.Tests
{
    #region

    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    using Foreshow.Helper.FET.Model;
    using Foreshow.Helper.Windows;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The raw async engine tests.
    /// </summary>
    [TestClass]
    public class RawAsyncEngineTests
    {
        /// <summary>
        /// The config.
        /// </summary>
        private static readonly LogFileConfiguration CONFIG = new LogFileConfiguration
                                                                  {
                                                                      LogFolder =
                                                                          @"SampleLog\Traffic"
                                                                  };

        /// <summary>
        /// The raw engine.
        /// </summary>
        private readonly RawAsyncEngine rawEngine = new RawAsyncEngine(CONFIG);

        /// <summary>
        /// The clean log folder.
        /// </summary>
        public void CleanLogFolder()
        {
            File.Delete(rawEngine.Configuration.IndexFile);
            Console.WriteLine("{0} File", rawEngine.Configuration.IndexFile);
            Assert.AreEqual(false, File.Exists(rawEngine.Configuration.IndexFile));

            Console.WriteLine("{0} Folder Delete", rawEngine.Configuration.HistoryFolder);
            Directory.Delete(rawEngine.Configuration.HistoryFolder, true);

            Console.WriteLine("{0} Folder Delete", rawEngine.Configuration.CacheFolder);
            Directory.Delete(rawEngine.Configuration.CacheFolder, true);

            Console.WriteLine("{0} Folder Delete", rawEngine.Configuration.BackupFolder);
            Directory.Delete(rawEngine.Configuration.BackupFolder, true);
        }

        /// <summary>
        /// The it should empty when no log folder found.
        /// </summary>
        [TestMethod]
        [TestCategory("RawAsyncEngine")]
        public void itShouldEmptyWhenNoLogFolderFound()
        {
            var rawEngine = new RawAsyncEngine();

            // rawEngine.SaveCacheFile()
        }

        /// <summary>
        /// The parse csv raw data test.
        /// </summary>
        [TestMethod]
        [TestCategory("RawAsyncEngine")]
        public void ParseCsvRawDataTest()
        {
            // var tasks = new List<Task<TrafficLogRawFormat>>();
            IFileHelper fileHelper = new FileHelper();
            var currentLogs = fileHelper.GetAllFiles(CONFIG.LogFolder, CONFIG.LogFileFilter);
            foreach (var currentLog in currentLogs)
            {
                Console.WriteLine("File: {0}", currentLog);
                var rawData = rawEngine.ParseCsvRawData<TrafficNode>(currentLog);
                Console.WriteLine("number Of raw #{0}", rawData.ToList().Count);
                var trafficNodes = rawData.ToList().ToGroupByNodeId();
                Console.WriteLine("number Of nodes #{0}", trafficNodes.Count);
                Console.WriteLine("number Of empty nodes #{0}", trafficNodes.GetEmptyValue().Count);
            }

            rawEngine.Configuration.LogFolder = @"SampleLog\LogStatus";
            currentLogs = fileHelper.GetAllFiles(CONFIG.LogFolder, CONFIG.LogFileFilter);
            foreach (var currentLog in currentLogs)
            {
                Console.WriteLine("File: {0}", currentLog);
                var rawData = rawEngine.ParseCsvRawData<LogStatusNode>(currentLog);
                Console.WriteLine("number Of raw #{0}", rawData.ToList().Count);
            }

            // Assert.Fail();
        }

        /// <summary>
        /// The parse raw log data test.
        /// </summary>
        [TestMethod]
        [TestCategory("RawAsyncEngine")]
        public void ParseRawLogDataTest()
        {
            IFileHelper fileHelper = new FileHelper();
            CONFIG.LogFileFilter.Add(".delme");
            var currentLogs = fileHelper.GetAllFiles(CONFIG.LogFolder, CONFIG.LogFileFilter);
            var tasksNodes = new List<Task<IEnumerable<TrafficNode>>>();

            foreach (var currentLog in currentLogs)
            {
                tasksNodes.Add(rawEngine.ParseRawLogDataAsync<TrafficNode>(currentLog));
            }

            Task.WhenAll(tasksNodes).Wait();

            foreach (var tasksNode in tasksNodes)
            {
                var trafficNodes = tasksNode.Result.ToList().ToTrafficNodes();
                Assert.AreNotEqual(0, trafficNodes.ToList().Count);
                Console.WriteLine(trafficNodes.Information);
            }
        }

        /// <summary>
        /// The parse log save history traffic test.
        /// </summary>
        [TestMethod]
        [TestCategory("RawAsyncEngine")]
        public void ParseLogSaveHistoryTrafficTest()
        {
            IFileHelper fileHelper = new FileHelper();
            var currentLogs = fileHelper.GetAllFiles(CONFIG.LogFolder, CONFIG.LogFileFilter);
            var tasksNodes = new List<Task>();

            foreach (var currentLog in currentLogs)
            {
                tasksNodes.Add(rawEngine.ParseLogSaveHistoryAsync<TrafficNode>(currentLog));
            }

            Task.WhenAll(tasksNodes).Wait();
        }

        /// <summary>
        /// The parse log save history log status test.
        /// </summary>
        [TestMethod]
        [TestCategory("RawAsyncEngine")]
        public void ParseLogSaveHistoryLogStatusTest()
        {
            IFileHelper fileHelper = new FileHelper();
            rawEngine.Configuration.LogFolder = @"SampleLog\LogStatus";
            var currentLogs = fileHelper.GetAllFiles(CONFIG.LogFolder, CONFIG.LogFileFilter);
            var tasksNodes = new List<Task>();

            foreach (var currentLog in currentLogs)
            {
                tasksNodes.Add(rawEngine.ParseLogSaveHistoryAsync<LogStatusNode>(currentLog));
            }

            Task.WhenAll(tasksNodes).Wait();
        }

        /// <summary>
        /// The get nodes test.
        /// </summary>
        [TestMethod]
        [TestCategory("RawAsyncEngine")]
        public void GetNodesTest()
        {
            // CleanLogFolder();
            var logHistory = rawEngine.GetNodes<TrafficNodes>();
            Assert.AreNotEqual(0, logHistory);
            var trafficNodes = (TrafficNodes)logHistory.Data;

            Console.WriteLine("TrafficNode: {0}", trafficNodes.Information);

            rawEngine.Configuration.LogFolder = @"SampleLog\LogStatus";

            // CleanLogFolder();
            logHistory = rawEngine.GetNodes<LogStatusNodes>();
            Assert.AreNotEqual(0, logHistory);

            Console.WriteLine("Object Type: {0}", logHistory.Data.GetType());

            var logNodes = (LogStatusNodes)logHistory.Data;

            Console.WriteLine("LogStatusNodes: {0}", logNodes.Information);
        }
    }
}
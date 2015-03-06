using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Foreshow.Helper.FET.Helpers.Tests
{
    [TestClass]
    public class RawAsyncEngineTests
    {
        private static readonly LogFileConfiguration CONFIG = new LogFileConfiguration
        {
            LogFolder = @"SampleLog\Traffic"
        };

        private readonly RawAsyncEngine rawEngine = new RawAsyncEngine(CONFIG);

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

        [TestMethod]
        [TestCategory("RawAsyncEngine")]
        public void itShouldEmptyWhenNoLogFolderFound()
        {
            
            RawAsyncEngine rawEngine = new RawAsyncEngine();
            //rawEngine.SaveCacheFile()
        }

        [TestMethod]
        [TestCategory("RawAsyncEngine")]
        public void ParseCsvRawDataTest()
        {
//            var tasks = new List<Task<TrafficLogRawFormat>>();
            IFileHelper fileHelper = new FileHelper();
            List<string> currentLogs = fileHelper.GetAllFiles(CONFIG.LogFolder,
                CONFIG.LogFileFilter);
            foreach (string currentLog in currentLogs)
            {
                Console.WriteLine("File: {0}", currentLog);
                IEnumerable<TrafficNode> rawData = rawEngine.ParseCsvRawData<TrafficNode>(currentLog);
                Console.WriteLine("number Of raw #{0}", rawData.ToList().Count);
                TrafficNodes trafficNodes = rawData.ToList().ToGroupByNodeId();
                Console.WriteLine("number Of nodes #{0}", trafficNodes.Count);
                Console.WriteLine("number Of empty nodes #{0}", trafficNodes.GetEmptyValue().Count);
            }


            rawEngine.Configuration.LogFolder = @"SampleLog\LogStatus";
            currentLogs = fileHelper.GetAllFiles(CONFIG.LogFolder,
                CONFIG.LogFileFilter);
            foreach (string currentLog in currentLogs)
            {
                Console.WriteLine("File: {0}", currentLog);
                IEnumerable<LogStatusNode> rawData = rawEngine.ParseCsvRawData<LogStatusNode>(currentLog);
                Console.WriteLine("number Of raw #{0}", rawData.ToList().Count);
            }


            //Assert.Fail();
        }

        [TestMethod]
        [TestCategory("RawAsyncEngine")]
        public void ParseRawLogDataTest()
        {
            IFileHelper fileHelper = new FileHelper();
            CONFIG.LogFileFilter.Add(".delme");
            List<string> currentLogs = fileHelper.GetAllFiles(CONFIG.LogFolder,
                CONFIG.LogFileFilter);
            var tasksNodes = new List<Task<IEnumerable<TrafficNode>>>();

            foreach (string currentLog in currentLogs)
            {
                tasksNodes.Add(rawEngine.ParseRawLogDataAsync<TrafficNode>(currentLog));
            }
            Task.WhenAll(tasksNodes).Wait();

            foreach (var tasksNode in tasksNodes)
            {
                TrafficNodes trafficNodes = tasksNode.Result.ToList().ToTrafficNodes();
                Assert.AreNotEqual(0, trafficNodes.ToList().Count);
                Console.WriteLine(trafficNodes.Information);
            }
        }

        [TestMethod]
        [TestCategory("RawAsyncEngine")]
        public void ParseLogSaveHistoryTrafficTest()
        {
            IFileHelper fileHelper = new FileHelper();
            List<string> currentLogs = fileHelper.GetAllFiles(CONFIG.LogFolder,
                CONFIG.LogFileFilter);
            var tasksNodes = new List<Task>();

            foreach (string currentLog in currentLogs)
            {
                tasksNodes.Add(rawEngine.ParseLogSaveHistoryAsync<TrafficNode>(currentLog));
            }
            Task.WhenAll(tasksNodes).Wait();
        }

        [TestMethod]
        [TestCategory("RawAsyncEngine")]
        public void ParseLogSaveHistoryLogStatusTest()
        {
            IFileHelper fileHelper = new FileHelper();
            rawEngine.Configuration.LogFolder = @"SampleLog\LogStatus";
            List<string> currentLogs = fileHelper.GetAllFiles(CONFIG.LogFolder,
                CONFIG.LogFileFilter);
            var tasksNodes = new List<Task>();

            foreach (string currentLog in currentLogs)
            {
                tasksNodes.Add(rawEngine.ParseLogSaveHistoryAsync<LogStatusNode>(currentLog));
            }
            Task.WhenAll(tasksNodes).Wait();
        }

        [TestMethod]
        [TestCategory("RawAsyncEngine")]
        public void GetNodesTest()
        {
            //CleanLogFolder();
            LogHistory logHistory = rawEngine.GetNodes<TrafficNodes>();
            Assert.AreNotEqual(0, logHistory);
            var trafficNodes = (TrafficNodes) logHistory.Data;

            Console.WriteLine("TrafficNode: {0}", trafficNodes.Information);

            rawEngine.Configuration.LogFolder = @"SampleLog\LogStatus";
            //CleanLogFolder();
            logHistory = rawEngine.GetNodes<LogStatusNodes>();
            Assert.AreNotEqual(0, logHistory);

            Console.WriteLine("Object Type: {0}", logHistory.Data.GetType());

            var logNodes = (LogStatusNodes) logHistory.Data;

            Console.WriteLine("LogStatusNodes: {0}", logNodes.Information);
        }
    }
}
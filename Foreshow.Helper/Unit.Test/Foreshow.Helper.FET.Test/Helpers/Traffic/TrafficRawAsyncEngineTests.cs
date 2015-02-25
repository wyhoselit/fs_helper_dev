using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Foreshow.Helper.FET.Helpers.Tests
{
    [TestClass]
    public class TrafficRawAsyncEngineTests
    {
        //https://msdn.microsoft.com/en-us/magazine/dn818493.aspx

        private static readonly LogFileConfiguration CONFIG = new LogFileConfiguration
        {
            LogFolder = @"SampleLog\Traffic"
        };

        private readonly TrafficRawAsyncEngine rawEngine = new TrafficRawAsyncEngine(CONFIG);

        [TestMethod]
        [TestCategory("Traffic.Raw.Async")]
        public void GetLogRawDataAsyncTest()
        {
            //http://blog.stephencleary.com/2012/02/async-unit-tests-part-2-right-way.html

            IFileHelper fileHelper = new FileHelper();
            CONFIG.LogFileFilter.Add(".delme");
            List<string> currentLogs = fileHelper.GetAllFiles(CONFIG.LogFolder,
                CONFIG.LogFileFilter);
            var tasksNodes = new List<Task<TrafficNodes>>();

            foreach (string currentLog in currentLogs)
            {
                tasksNodes.Add(rawEngine.GetLogRawDataAsync(currentLog));
            }
            // This workaround is necessary on Xamarin,
            // which doesn't support async unit test methods.
            //Task.Run(async () =>
            //{
            //    tasksNodes()
            //    // Actual test code here.
            //}).GetAwaiter().GetResult();

            //Wait all task done.
            //await Task.WhenAll(tasksNodes);
            //Task.WhenAll(tasksNodes).Wait();
            //https://www.safaribooksonline.com/library/view/async-in-c/9781449337155/ch11.html
            foreach (var tasksNode in tasksNodes)
            {
                TrafficNodes trafficNodes = tasksNode.Result;
                Assert.AreNotEqual(0, trafficNodes.Count);
                Console.WriteLine(trafficNodes.Information);
            }
        }

        [TestMethod]
        [TestCategory("Traffic.Raw.Async")]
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
        [TestCategory("Traffic.Raw.Async")]
        public void UpdateTrafficLogsSingleAsyncTest()
        {
            var tasks = new List<Task<TrafficNodes>>
            {
                rawEngine.TrafficNodesFromRawSaveHistory()
            };
            //Do other work


            //Finally wait for all task
            Task.WhenAll(tasks).Wait();
            //Done
            foreach (var task in tasks)
            {
                TrafficNodes trafficNodes = task.Result;
                Console.WriteLine("TrafficNodes: {0}",
                    trafficNodes.Information);
            }
        }

        [TestMethod]
        [TestCategory("Traffic.Raw.Async")]
        public void UpdateTrafficLogsMultiAsyncTest()
        {
            rawEngine.Configuration.LogFileFilter.Add(".delme");

            var tasks = new List<Task<TrafficNodes>>
            {
                rawEngine.TrafficNodesFromRawSaveHistory()
            };
            //Do other work


            //Finally wait for all task
            Task.WhenAll(tasks).Wait();
            //Done
            foreach (var task in tasks)
            {
                TrafficNodes trafficNodes = task.Result;
                Console.WriteLine("TrafficNodes: {0}",
                    trafficNodes.Information);
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.FET.Helpers.Tests
{
    [TestClass()]
    public class TrafficRawAsyncEngineTests
    {
        //https://msdn.microsoft.com/en-us/magazine/dn818493.aspx

        private static readonly LogFileConfiguration CONFIG = new LogFileConfiguration
        {
            LogFolder = @"SampleLog\Traffic"
        };
        TrafficRawAsyncEngine rawEngine = new TrafficRawAsyncEngine(CONFIG);

        [TestMethod()]
        [TestCategory("Traffic.Raw.Async")]
        public async Task GetLogRawDataAsyncTest()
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
                var trafficNodes = tasksNode.Result;
                Assert.AreNotEqual(0, trafficNodes.Count);
                Console.WriteLine(trafficNodes.Information);
            }

        }

        [TestMethod()]
        [TestCategory("Traffic.Raw.Async")]
        public void UpdateTrafficLogsAsyncTest()
        {
            var tasks = new List<Task<TrafficNodes>>();
            tasks.Add(rawEngine.UpdateTrafficLogsAsync());

            Task.WhenAll(tasks).Wait();
            foreach (var task in tasks)
            {
                var trafficNodes = task.Result;
                Console.WriteLine("TrafficNodes: {0}",
                    trafficNodes.Information);
            }
        }

        [TestMethod()]
        [TestCategory("Traffic.Raw.Async")]
        public void UpdateIndexFileTest()
        {
            CONFIG.LogFileFilter.Add(".delme");
            var indexFile = rawEngine.Configuration.GetIndexFile();

            Assert.AreEqual(true, File.Exists(rawEngine.Configuration.IndexFile));

            Console.WriteLine("Current Index Context");
            Console.WriteLine(
                rawEngine.Configuration.IndexFile
                .ReadJsonFile<List<LogFileIndex>>()
                .ToJson(JsonFormatting.Indented));
        }
    }
}

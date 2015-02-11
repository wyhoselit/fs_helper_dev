using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Foreshow.Helper.FET.Test
{
    [TestClass]
    public class TrafficRawEngineAsyncTest
    {
        private static readonly LogFileConfiguration config = new LogFileConfiguration
        {
            LogFolder = @"SampleLog\Traffic"
        };
        private readonly TrafficRawAsyncEngine _trafficEngine = new TrafficRawAsyncEngine(config);
        [TestMethod]
        public void UpdateTrafficLogsAsyncTest()
        {
            
            var tasks = new List<Task<TrafficNodes>>();
            tasks.Add(_trafficEngine.UpdateTrafficLogsAsync());

            Task.WhenAll(tasks).Wait();
            foreach (var task in tasks)
            {
                var trafficNodes = task.Result;
                Console.WriteLine("TrafficNodes: {0}",
                    trafficNodes.Information);
            }
           

        }
        [TestMethod]
        public void ParseTrafficLogAsyncTest()
        {
            
        }
    }
}

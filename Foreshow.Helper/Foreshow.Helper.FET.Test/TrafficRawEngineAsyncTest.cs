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
        private TrafficRawAsyncEngine trafficEngine = new TrafficRawAsyncEngine(config);
        [TestMethod]
        public void UpdateTrafficLogsAsyncTest()
        {
            
            var tasks = new List<Task<TrafficNodes>>();
            tasks.Add(trafficEngine.UpdateTrafficLogsAsync());

            Task.WhenAll(tasks).Wait();
            foreach (var task in tasks)
            {
                var trafficeNodes = task.Result;
                Console.WriteLine("TrafficNodes: {0}",
                    trafficeNodes.Infomation);
            }
           

        }
        [TestMethod]
        public void ParseTrafficLogAsyncTest()
        {
            
        }
    }
}

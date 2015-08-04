using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.FET.Helpers.Tests
{
    [TestClass()]
    public class TrafficEngineTests
    {
        private static readonly LogFileConfiguration CONFIG = new LogFileConfiguration
        {
            LogFolder = @"SampleLog\Traffic"
        };

        /// <summary>
        ///     The _traffic repo we call in this class.
        /// </summary>
        private readonly TrafficEngine _engine = new TrafficEngine(CONFIG);


        [TestMethod()]
        [TestCategory("Traffic.Engine")]
        public void GetTrafficNodesTest()
        {
            const int numTrafficNode = 15967;

            var trafficNodes = _engine.GetTrafficNodes();
            Assert.AreNotEqual(0, trafficNodes.Count);
            Assert.AreEqual(numTrafficNode, trafficNodes.Count);

            Console.WriteLine("Traffic Nodes Info: {0}",
                trafficNodes.Information);
        }
    }
}

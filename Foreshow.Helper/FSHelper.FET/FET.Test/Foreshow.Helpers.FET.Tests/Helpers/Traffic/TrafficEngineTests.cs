// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficEngineTests.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic engine tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Helpers.Tests
{
    #region

    using System;

    using Foreshow.Helper.FET.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The traffic engine tests.
    /// </summary>
    [TestClass()]
    public class TrafficEngineTests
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
        ///     The _traffic repo we call in this class.
        /// </summary>
        private readonly TrafficEngine _engine = new TrafficEngine(CONFIG);

        /// <summary>
        /// The get traffic nodes test.
        /// </summary>
        [TestMethod()]
        [TestCategory("Traffic.Engine")]
        public void GetTrafficNodesTest()
        {
            const int numTrafficNode = 15967;

            var trafficNodes = _engine.GetTrafficNodes();
            Assert.AreNotEqual(0, trafficNodes.Count);
            Assert.AreEqual(numTrafficNode, trafficNodes.Count);

            Console.WriteLine("Traffic Nodes Info: {0}", trafficNodes.Information);
        }
    }
}
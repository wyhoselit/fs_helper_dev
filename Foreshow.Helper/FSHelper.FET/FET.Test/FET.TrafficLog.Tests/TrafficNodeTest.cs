// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficNodeTest.cs" company="">
//   
// </copyright>
// <summary>
//   Class TrafficNodeTest.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FET.TrafficLog.Test
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper.FET;
    using Foreshow.Helper.FET.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    ///     Class TrafficNodeTest.
    /// </summary>
    [TestClass]
    public class TrafficNodeTest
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
        /// The _traffic repo.
        /// </summary>
        private readonly ITrafficRepository _trafficRepo = new TrafficRepository(CONFIG);

        /// <summary>
        /// The get traffic node single test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodeSingleTest()
        {
            var sampleNode = _trafficRepo.GetTrafficNodes().First().NetworkNodeId;

            var trafficNode = _trafficRepo.GetTrafficNodeSingle(sampleNode);
            Assert.AreEqual(sampleNode, trafficNode.NetworkNodeId);

            Console.WriteLine("{0} Node Info: \n {1}", sampleNode, trafficNode.Information);
        }

        /// <summary>
        /// The get traffic node single filter test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodeSingleFilterTest()
        {
            var sampleGroupId = _trafficRepo.GetTrafficNodes().First().GroupId;

            var filter = new TrafficFilter { GroupId = sampleGroupId };
            var trafficNode = _trafficRepo.GetTrafficNodeSingle(filter);
            Assert.AreEqual(filter.GroupId, trafficNode.GroupId);

            Console.WriteLine("GroupId: {0} Filter Single Node Info: \n {1}", filter.GroupId, trafficNode.Information);
        }

        /// <summary>
        /// The get traffic node single filter should empty when not found test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodeSingleFilterShouldEmptyWhenNotFoundTest()
        {
            var filter = new TrafficFilter { GroupId = "FKHPE.JRT001", NetworkNodeId = "NONExist" };
            var trafficNode = _trafficRepo.GetTrafficNodeSingle(filter);
            Assert.AreEqual(null, trafficNode.GroupId);

            Console.WriteLine("NotFound Single Node Info: \n {0}", trafficNode.Information);
        }

        /// <summary>
        /// The get traffic nodes all test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesAllTest()
        {
            // const int totalNodes = 15967;
            var trafficNodes = _trafficRepo.GetTrafficNodes();
            Assert.AreNotEqual(0, trafficNodes.Count);

            // Assert.AreEqual(totalNodes, trafficNodes.Count);
            Console.WriteLine("TrafficNodes Info: \n {0}", trafficNodes.Information);

            trafficNodes.PrintTrafficNode("Sample of All Nodes");
        }

        /// <summary>
        /// The get traffic nodes filter test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesFilterTest()
        {
            var sampleGroupId = _trafficRepo.GetTrafficNodes().First().GroupId;
            var filter = new TrafficFilter { GroupId = sampleGroupId };
            var trafficNodes = _trafficRepo.GetTrafficNodes(filter);
            Assert.AreNotEqual(0, trafficNodes.Count);
            Console.WriteLine("TrafficNodes Info: \n {0}", trafficNodes.Information);
            trafficNodes.PrintTrafficNode("Sample In Group Filter " + filter.GroupId);
        }

        /// <summary>
        /// The get traffic nodes filter should empty when not found test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesFilterShouldEmptyWhenNotFoundTest()
        {
            var filter = new TrafficFilter { GroupId = "FKHPE.JRT001", NetworkNodeId = "NONExist" };
            var trafficNodesEmpty = _trafficRepo.GetTrafficNodes(filter);
            Assert.AreEqual(0, trafficNodesEmpty.Count);
            Console.WriteLine("TrafficNodes Info: \n {0}", trafficNodesEmpty.Information);
        }
    }

    /// <summary>
    /// The print extensions traffic node.
    /// </summary>
    public static class PrintExtensionsTrafficNode
    {
        /// <summary>
        /// Prints the traffic note.
        /// </summary>
        /// <param name="trafficNodes">
        /// The traffic nodes which you want to print.
        /// </param>
        /// <param name="title">
        /// The title.
        /// </param>
        /// <param name="limit">
        /// The limit of output.
        /// </param>
        public static void PrintTrafficNode(
            this IEnumerable<TrafficNode> trafficNodes, 
            string title = "", 
            int limit = 5)
        {
            if (string.Equals(title, string.Empty))
            {
                Console.WriteLine(title);
            }

            Console.WriteLine("=== === === === === === === === " + "\n\n");
            foreach (var trafficNode in trafficNodes.Take(limit))
            {
                Console.WriteLine(trafficNode.Information);
            }

            Console.WriteLine("  =====    =====    =====    =====  " + "\n\n");
        }
    }
}
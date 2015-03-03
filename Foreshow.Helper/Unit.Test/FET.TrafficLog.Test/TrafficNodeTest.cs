using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper.FET;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FET.TrafficLog.Test
{
    /// <summary>
    ///     Class TrafficNodeTest.
    /// </summary>
    [TestClass]
    public class TrafficNodeTest
    {
        private static readonly LogFileConfiguration CONFIG = new LogFileConfiguration
        {
            LogFolder = @"SampleLog\Traffic"
        };

        private readonly ITrafficRepository _trafficRepo = new TrafficRepository(CONFIG);


        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodeSingleTest()
        {
            TrafficNode trafficNode = _trafficRepo.GetTrafficNodeSingle("FKHPE.JRT001_If<13>");
            Assert.AreEqual("FKHPE.JRT001_If<13>", trafficNode.NetworkNodeId);

            Console.WriteLine("FKHPE.JRT001_If<13> Node Info: \n {0}",
                trafficNode.Information);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodeSingleFilterTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT001"
            };
            TrafficNode trafficNode = _trafficRepo.GetTrafficNodeSingle(filter);
            Assert.AreEqual(filter.GroupId, trafficNode.GroupId);

            Console.WriteLine("GroupId: {0} Filter Single Node Info: \n {1}",
                filter.GroupId,
                trafficNode.Information);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodeSingleFilterShouldEmptyWhenNotFoundTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT001",
                NetworkNodeId = "NONExist"
            };
            TrafficNode trafficNode = _trafficRepo.GetTrafficNodeSingle(filter);
            Assert.AreEqual(null, trafficNode.GroupId);

            Console.WriteLine("NotFound Single Node Info: \n {0}",
                trafficNode.Information);
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesAllTest()
        {
            const int totalNodes = 15967;

            TrafficNodes trafficNodes = _trafficRepo.GetTrafficNodes();
            Assert.AreNotEqual(0, trafficNodes.Count);
            Assert.AreEqual(totalNodes, trafficNodes.Count);
            Console.WriteLine("TrafficNodes Info: \n {0}",
                trafficNodes.Information);

            trafficNodes.PrintTrafficNode("Sample of All Nodes");
        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesFilterTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT001"
            };
            TrafficNodes trafficNodes = _trafficRepo.GetTrafficNodes(filter);
            Assert.AreNotEqual(0, trafficNodes.Count);
            Console.WriteLine("TrafficNodes Info: \n {0}",
                trafficNodes.Information);
            trafficNodes.PrintTrafficNode("Sample In Group Filter " + filter.GroupId);

        }

        [TestMethod]
        [TestCategory("Traffic.Repo.TrafficNode")]
        public void GetTrafficNodesFilterShouldEmptyWhenNotFoundTest()
        {
            var filter = new TrafficFilter
            {
                GroupId = "FKHPE.JRT001",
                NetworkNodeId = "NONExist"

            };
            TrafficNodes trafficNodesEmpty = _trafficRepo.GetTrafficNodes(filter);
            Assert.AreEqual(0, trafficNodesEmpty.Count);
            Console.WriteLine("TrafficNodes Info: \n {0}",
                trafficNodesEmpty.Information);
        }
    }
    public static class PrintExtensionsTrafficNode
    {
        /// <summary>
        /// Prints the traffic note.
        /// </summary>
        /// <param name="trafficNodes">The traffic nodes which you want to print.</param>
        /// <param name="title">The title.</param>
        /// <param name="limit">The limit of output.</param>
        public static void PrintTrafficNode(this IEnumerable<TrafficNode> trafficNodes, string title = "", int limit = 5)
        {
            if (String.Equals(title, ""))
                Console.WriteLine(title);
            Console.WriteLine("=== === === === === === === === " + "\n\n");
            foreach (TrafficNode trafficNode in trafficNodes
                .Take(limit))
            {
                Console.WriteLine(trafficNode.Information);
            }

            Console.WriteLine("  =====    =====    =====    =====  " + "\n\n");
        }
    }
}
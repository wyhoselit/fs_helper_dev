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


        /// <summary>
        ///     Gets the empty value test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Node")]
        public void GetEmptyValueTest()
        {
            const int totalNodes = 15967;

            var config = new LogFileConfiguration
            {
                LogFolder = @"SampleLog\Traffic"
            };
            TrafficNodes emptyNodes = _trafficRepo.GetTrafficNodes().GetEmptyValue();

            Console.WriteLine("There are {0} non Complete Nodes", emptyNodes.Count);
            Console.WriteLine("===== ===== ===== =====" + "\n\n");
            Assert.AreNotEqual(0, emptyNodes.Count);
            Assert.AreNotEqual(totalNodes, emptyNodes.Count);

            Console.WriteLine("Sample 10 nodes.");
            PrintTrafficNote(emptyNodes.Take(10), 10);

            Console.WriteLine("Sample 5 interfaceInbound nodes.");
            PrintTrafficNote(emptyNodes
                .OrderBy(o => o.InterfaceInboundPPS)
                .Take(5));

            Console.WriteLine("Sample 5 InterfaceOutboundPPS nodes.");
            PrintTrafficNote(emptyNodes
                .OrderBy(o => o.InterfaceOutboundPPS)
                .Take(5));

            Console.WriteLine("Sample 5 UniversalInboundErrorPDU nodes.");
            PrintTrafficNote(emptyNodes
                .OrderBy(o => o.UniversalInboundErrorPDU)
                .Take(5));


            Console.WriteLine("Sample 5 UniversalOutboundErrorPDU nodes.");
            PrintTrafficNote(emptyNodes
                .OrderBy(o => o.UniversalOutboundErrorPDU)
                .Take(5));

            Console.WriteLine("Sample 5 UniversalThroughputInboundBPS nodes.");
            PrintTrafficNote(emptyNodes
                .OrderBy(o => o.UniversalThroughputInboundBPS)
                .Take(5));

            Console.WriteLine("Sample 5 UniversalThroughputOutboundBPS nodes.");
            PrintTrafficNote(emptyNodes
                .OrderBy(o => o.UniversalThroughputOutboundBPS)
                .Take(5));
        }


        /// <summary>
        ///     Gets the traffic nodes test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.Node")]
        public void GetTrafficNodesTest()
        {
            var config = new LogFileConfiguration
            {
                LogFolder = @"SampleLog\Traffic"
            };
            ITrafficRepository trafficRepo = new TrafficRepository(config);
            const int totalNodes = 15967;
            TrafficNodes allNodes = trafficRepo.GetTrafficNodes();

            Assert.AreEqual(totalNodes, allNodes.Count);


            Console.WriteLine("Empty interfaceInbound: {0}",
                (allNodes.Select(n => n.InterfaceInboundPPS).Count(x => x < 0))
                );
            Console.WriteLine("Empty interfaceInbound: {0}",
                (allNodes.Select(n => n.InterfaceInboundPPS).Count(x => x < 0))
                );
            Console.WriteLine("  =====    =====    =====    =====  " + "\n\n");

            Console.WriteLine("Summary of Traffic Node.");
            Console.WriteLine(allNodes.SummaryAnalysis.TrafficNodeAnalysis.Infomation);
            Console.WriteLine("  =====    =====    =====    =====  " + "\n\n");

            Console.WriteLine("Summary of InterfaceInboundPPS.");
            Console.WriteLine(allNodes.SummaryAnalysis.InterfaceInboundPPSAnalysis.Infomation);
            Console.WriteLine("  =====    =====    =====    =====  " + "\n\n");

            PrintTrafficNote(allNodes.OrderBy(o => o.InterfaceInboundPPS).Take(5));

            Console.WriteLine("Summary of InterfaceOutboundPPS.");
            Console.WriteLine(allNodes.SummaryAnalysis.InterfaceOutboundPPSAnalysis.Infomation);
            Console.WriteLine("  =====    =====    =====    =====  " + "\n\n");
            PrintTrafficNote(allNodes.OrderBy(o => o.InterfaceOutboundPPS).Take(5));

            Console.WriteLine("Summary of UniversalInboundErrorPDU.");
            Console.WriteLine(allNodes.SummaryAnalysis.UniversalInboundErrorPDUAnalysis.Infomation);
            Console.WriteLine("  =====    =====    =====    =====  " + "\n\n");

            PrintTrafficNote(allNodes.OrderBy(o => o.UniversalInboundErrorPDU).Take(5));


            Console.WriteLine("Summary of UniversalOutboundErrorPDU.");
            Console.WriteLine(allNodes.SummaryAnalysis.UniversalOutboundErrorPDUAnalysis.Infomation);
            Console.WriteLine("  =====    =====    =====    =====  " + "\n\n");
            PrintTrafficNote(allNodes.OrderBy(o => o.UniversalOutboundErrorPDU).Take(5));

            Console.WriteLine("Summary of UniversalThroughputInboundBPS.");
            Console.WriteLine(allNodes.SummaryAnalysis.UniversalThroughputInboundBPSAnalysis.Infomation);
            Console.WriteLine("  =====    =====    =====    =====  " + "\n\n");
            PrintTrafficNote(allNodes.OrderBy(o => o.UniversalThroughputInboundBPS).Take(5));

            Console.WriteLine("Summary of UniversalThroughputOutboundBPS.");
            Console.WriteLine(allNodes.SummaryAnalysis.UniversalThroughputOutboundBPSAnalysis.Infomation);
            Console.WriteLine("  =====    =====    =====    =====  " + "\n\n");
            PrintTrafficNote(allNodes.OrderBy(o => o.UniversalThroughputOutboundBPS).Take(5));
        }

        /// <summary>
        ///     Prints the traffic note.
        /// </summary>
        /// <param name="trafficNodes">The traffic nodes which you want to print.</param>
        /// <param name="limit">The limit of output.</param>
        private void PrintTrafficNote(IEnumerable<TrafficNode> trafficNodes, int limit = 5)
        {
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
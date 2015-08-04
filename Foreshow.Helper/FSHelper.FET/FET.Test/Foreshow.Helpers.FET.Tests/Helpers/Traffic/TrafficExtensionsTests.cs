using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.FET.Helpers.Tests
{
    [TestClass()]
    public class TrafficExtensionsTests
    {
        [TestMethod()]
        public void GetTrafficNodeMembersFromLabelTest()
        {

            var trafficLabel = "FKHPE.JRT001_If<1-20>";
            var node = trafficLabel.RegReplace("<.*?>", "");
            var fromid = trafficLabel.RegReplace(@".*<(\d+)-.*", "$1").ToInt32();
            var toid = trafficLabel.RegReplace(@".*<.*-(.\d+)>", "$1").ToInt32();

            Assert.AreEqual("FKHPE.JRT001_If", node);
            Assert.AreEqual(1, fromid);
            Assert.AreEqual(20, toid);
            Console.WriteLine("node: {0} fromid:{1} toid: {2}",
                node,
                fromid,
                toid
            );

            TrafficRepository trafficRepo = new TrafficRepository();
            trafficRepo.Configuration.LogFolder = @"F:\temp\Traffic";
            var nodesList = trafficRepo.GetTrafficNodes().GetTrafficNodeMembersFromLabel(trafficLabel);
            foreach (var labelNode in nodesList)
            {
                Console.WriteLine("Node: {0}", labelNode);
            }

        }
    }
}

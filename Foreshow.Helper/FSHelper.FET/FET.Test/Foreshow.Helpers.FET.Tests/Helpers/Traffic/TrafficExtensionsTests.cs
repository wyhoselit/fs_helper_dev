// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficExtensionsTests.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic extensions tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Helpers.Tests
{
    #region

    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The traffic extensions tests.
    /// </summary>
    [TestClass()]
    public class TrafficExtensionsTests
    {
        /// <summary>
        /// The get traffic node members from label test.
        /// </summary>
        [TestMethod()]
        public void GetTrafficNodeMembersFromLabelTest()
        {
            var trafficLabel = "FKHPE.JRT001_If<1-20>";
            var node = trafficLabel.RegReplace("<.*?>", string.Empty);
            var fromid = trafficLabel.RegReplace(@".*<(\d+)-.*", "$1").ToInt32();
            var toid = trafficLabel.RegReplace(@".*<.*-(.\d+)>", "$1").ToInt32();

            Assert.AreEqual("FKHPE.JRT001_If", node);
            Assert.AreEqual(1, fromid);
            Assert.AreEqual(20, toid);
            Console.WriteLine("node: {0} fromid:{1} toid: {2}", node, fromid, toid);

            var trafficRepo = new TrafficRepository();
            trafficRepo.Configuration.LogFolder = @"F:\temp\Traffic";
            var nodesList = trafficRepo.GetTrafficNodes().GetTrafficNodeMembersFromLabel(trafficLabel);
            foreach (var labelNode in nodesList)
            {
                Console.WriteLine("Node: {0}", labelNode);
            }
        }
    }
}
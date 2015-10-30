// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FetSocketTrapRepositoryTests.cs" company="">
//   
// </copyright>
// <summary>
//   The fet socket trap repository tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Tests
{
    #region

    using System;
    using System.Linq;

    using Foreshow.Helper.FET.Model;
    using Foreshow.Helper.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The fet socket trap repository tests.
    /// </summary>
    [TestClass]
    public class FetSocketTrapRepositoryTests
    {
        /// <summary>
        ///     The _fetSocketTrapRepo repo we call in this class.
        /// </summary>
        private readonly FetSocketTrapRepository _fetSocketTrapRepo = new FetSocketTrapRepository(GetConfig());

        /// <summary>
        /// The get config.
        /// </summary>
        /// <returns>
        /// The <see cref="LogFileConfiguration"/>.
        /// </returns>
        private static LogFileConfiguration GetConfig()
        {
            return new LogFileConfiguration
                       {
                           LogFolder = @"SampleLog\FetSocketTrap", 
                           LogFileFilter = ".log".Split(',').ToList(), 
                           Delimiter = ";", 
                           HasHeaderRecord = false, 
                           CachePeriod = TimeSpan.FromMinutes(30)
                       };
        }

        /// <summary>
        /// The get all socket traps test.
        /// </summary>
        [TestCategory("SocketTrap.Repo.Test")]
        [TestMethod]
        public void GetAllSocketTrapsTest()
        {
            // _fetSocketTrapRepo.Configuration.UpdateLogOnCall = true;
            _fetSocketTrapRepo.UpdateRawLog();
            var socketTraps = _fetSocketTrapRepo.GetAllSocketTraps();

            Assert.AreNotEqual(0, socketTraps.Count);
            Console.WriteLine("===================\n Total: {0}\n=============", socketTraps.Count);
            Console.WriteLine(
                socketTraps.ToDelimitedString(
                    x => x.Node + "/" + x.AlertGroup + "/" + x.AlertKey + "(" + x.Severity + ")", 
                    "\n"));
        }

        /// <summary>
        /// The get all socket traps test filter.
        /// </summary>
        [TestCategory("SocketTrap.Repo.Test")]
        [TestMethod]
        public void GetAllSocketTrapsTestFilter()
        {
            var trapFilter = new FetSocketTrapFilter
                                 {
                                     // TrapName = "cbgpFsmStateChange",
                                     Severity = "5;6"
                                 };
            trapFilter.Severities.Add(4);
            trapFilter.Severities.Add(3);

            var socketTraps = _fetSocketTrapRepo.GetAllSocketTraps(trapFilter);

            Assert.AreNotEqual(0, socketTraps.Count);
            Console.WriteLine("===================\n Total: {0}\n=============", socketTraps.Count);

            Console.WriteLine(
                socketTraps.OrderBy(o => o.Severity)
                    .ToDelimitedString(
                        x => x.Node + "/" + x.AlertGroup + "/" + x.AlertKey + "(" + x.Severity + ")", 
                        "\n"));
        }

        /// <summary>
        /// The get all socket traps test severity range.
        /// </summary>
        [TestCategory("SocketTrap.Severity.Test")]
        [TestMethod]
        public void GetAllSocketTrapsTestSeverityRange()
        {
            var filter = new FetSocketTrapFilter { // TrapName = "cbgpFsmStateChange",
                                                     SeverityRange = DoubleRange.Range(3, null)

                                                     // ,Severity = "5;6"
                                                 };

            var socketTraps = _fetSocketTrapRepo.GetAllSocketTraps(filter);

            foreach (var key in socketTraps.GroupBy(g => g.Severity).Select(g => g.Key))
            {
                Console.WriteLine("Key: {0}", key);
            }

            Assert.AreNotEqual(0, socketTraps.Count);
            Console.WriteLine("===================\n Total: {0}\n=============", socketTraps.Count);

            Console.WriteLine(
                socketTraps.OrderBy(o => o.Severity)
                    .ToDelimitedString(
                        x => x.Node + "/" + x.AlertGroup + "/" + x.AlertKey + "(" + x.Severity + ")", 
                        "\n"));
        }

        /// <summary>
        /// The get all socket traps test empty.
        /// </summary>
        [TestCategory("SocketTrap.Repo.Test")]
        [TestMethod]
        public void GetAllSocketTrapsTestEmpty()
        {
            var trapFilter = new FetSocketTrapFilter { AlertGroup = "Generic", TrapName = "authentication1" };
            var socketTraps = _fetSocketTrapRepo.GetAllSocketTraps(trapFilter);

            Assert.AreEqual(0, socketTraps.Count);
            Console.WriteLine(socketTraps.ToDelimitedString());
        }

        /// <summary>
        /// The get node alert group test.
        /// </summary>
        [TestCategory("SocketTrap.Group.Test")]
        [TestMethod]
        public void GetNodeAlertGroupTest()
        {
            var socketGroups = _fetSocketTrapRepo.GetNodeAlertGroup();
            foreach (var fetSocketGroupView in socketGroups)
            {
                Console.WriteLine("AlertGroup: {0}", fetSocketGroupView.AlertGroup);
                Console.WriteLine("AlertKey: {0}", fetSocketGroupView.AlertKey);
                Console.WriteLine("Node: {0}", fetSocketGroupView.Node);
                Console.WriteLine("Last: \n" + fetSocketGroupView.GetLastSocketTrap.Information());
                Console.WriteLine("=============");
            }
        }

        /// <summary>
        /// The get node alert group link state test.
        /// </summary>
        [TestCategory("SocketTrap.Group.Test")]
        [TestMethod]
        public void GetNodeAlertGroupLinkStateTest()
        {
            var filter = new FetSocketTrapFilter { AlertGroup = "Generic Link Status" };
            var socketGroups = _fetSocketTrapRepo.GetNodeAlertGroup(filter);
            foreach (var fetSocketGroupView in socketGroups)
            {
                Console.WriteLine("AlertKey: {0}", fetSocketGroupView.AlertKey);
                Console.WriteLine("Node: {0}", fetSocketGroupView.Node);
                Console.WriteLine("TrapName: {0}", fetSocketGroupView.TrapName);
                Console.WriteLine("Severity: {0}", fetSocketGroupView.Severity);
                Console.WriteLine("Count: {0}", fetSocketGroupView.Count);
                Console.WriteLine("Raw: \n {0}", fetSocketGroupView.GetLastSocketTrap.Information());
                Console.WriteLine("--------------\n");
            }
        }
    }
}
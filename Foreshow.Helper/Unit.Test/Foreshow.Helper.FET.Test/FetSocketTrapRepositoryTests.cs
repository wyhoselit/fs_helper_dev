using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.FET.Tests
{

    [TestClass()]
    public class FetSocketTrapRepositoryTests
    {
        private static readonly LogFileConfiguration CONFIG = new LogFileConfiguration
        {
            LogFolder = @"SampleLog\FetSocketTrap",
            LogFileFilter = new List<string> { ".log" },
            Delimiter = ";",
            HasHeaderRecord = false,
            CachePeriod = TimeSpan.FromMinutes(30)
        };

        /// <summary>
        ///     The _traffic repo we call in this class.
        /// </summary>
        private readonly FetSocketTrapRepository _fetSocketTrapRepo = new FetSocketTrapRepository(CONFIG);

        [TestCategory("SocketTrap.Repo.Test")]
        [TestMethod()]
        public void GetAllSocketTrapsTest()
        {
            //_fetSocketTrapRepo.Configuration.UpdateLogOnCall = true;
            _fetSocketTrapRepo.UpdateRawLog();
            FetSocketTraps socketTraps = _fetSocketTrapRepo.GetAllSocketTraps();

            Assert.AreNotEqual(0, socketTraps.Count);
            Console.WriteLine("===================\n Total: {0}\n============="
                ,socketTraps.Count);
            Console.WriteLine(socketTraps.ToDelimitedString(x =>
                            x.Node + "/" + x.AlertGroup + "/" + x.AlertKey + "(" + x.Severity + ")"

                            , "\n"));
        }
        [TestCategory("SocketTrap.Repo.Test")]
        [TestMethod()]
        public void GetAllSocketTrapsTestFilter()
        {
            FetSocketTrapFilter trapFilter = new FetSocketTrapFilter
            {
                //TrapName = "cbgpFsmStateChange",
                Severity = "5;6"
            };
            trapFilter.Severities.Add(4);
            trapFilter.Severities.Add(3);

            FetSocketTraps socketTraps = _fetSocketTrapRepo.GetAllSocketTraps(trapFilter);

            Assert.AreNotEqual(0, socketTraps.Count);
            Console.WriteLine("===================\n Total: {0}\n============="
                , socketTraps.Count);

            Console.WriteLine(socketTraps.OrderBy(o => o.Severity)
                .ToDelimitedString(x => 
                            x.Node+ "/"+x.AlertGroup+"/"+x.AlertKey+"("+x.Severity+")"
                            
                            ,"\n"));
        }

        [TestCategory("SocketTrap.Severity.Test")]
        [TestMethod()]
        public void GetAllSocketTrapsTestSeverityRange()
        {
            FetSocketTrapFilter filter = new FetSocketTrapFilter
            {
                //TrapName = "cbgpFsmStateChange",
                SeverityRange = DoubleRange.Range(3,null)
//                ,Severity = "5;6"
            };

            FetSocketTraps socketTraps = _fetSocketTrapRepo.GetAllSocketTraps(filter);

            foreach (var key in socketTraps.GroupBy(g => g.Severity).Select(g=>g.Key))
            {
                Console.WriteLine("Key: {0}", key);
            }
            Assert.AreNotEqual(0, socketTraps.Count);
            Console.WriteLine("===================\n Total: {0}\n============="
                , socketTraps.Count);

            Console.WriteLine(socketTraps
                        .OrderBy(o => o.Severity)
                        .ToDelimitedString(x => 
                            x.Node+ "/"+x.AlertGroup+"/"+x.AlertKey+"("+x.Severity+")"
                            
                            ,"\n"));
        }

        [TestCategory("SocketTrap.Repo.Test")]
        [TestMethod()]
        public void GetAllSocketTrapsTestEmpty()
        {

            FetSocketTrapFilter trapFilter = new FetSocketTrapFilter
            {
                AlertGroup = "Generic",
                TrapName = "authentication1"
            };
            FetSocketTraps socketTraps = _fetSocketTrapRepo.GetAllSocketTraps(trapFilter);

            Assert.AreEqual(0, socketTraps.Count);
            Console.WriteLine(socketTraps.ToDelimitedString());
        }

        [TestCategory("SocketTrap.Group.Test")]
        [TestMethod()]

        public void GetNodeAlertGroupTest()
        {
            var socketGroups = _fetSocketTrapRepo.GetNodeAlertGroup();
            foreach (var fetSocketGroupView in socketGroups)
            {
                Console.WriteLine("AlertGroup: {0}",fetSocketGroupView.AlertGroup);
                Console.WriteLine("AlertKey: {0}",fetSocketGroupView.AlertKey);
                Console.WriteLine("Node: {0}", fetSocketGroupView.Node);
                Console.WriteLine("Last: \n" + fetSocketGroupView.GetLastSocketTrap.Information());
                Console.WriteLine("=============");
            }

        }
        [TestCategory("SocketTrap.Group.Test")]
        [TestMethod()]
        public void GetNodeAlertGroupLinkStateTest()
        {
            var filter = new FetSocketTrapFilter
            {
                AlertGroup = "Generic Link Status"
            };
            var socketGroups = _fetSocketTrapRepo.GetNodeAlertGroup(filter);
            foreach (var fetSocketGroupView in socketGroups)
            {
                Console.WriteLine("AlertKey: {0}", fetSocketGroupView.AlertKey);
                Console.WriteLine("Node: {0}", fetSocketGroupView.Node);
                Console.WriteLine("TrapName: {0}", fetSocketGroupView.TrapName);
                Console.WriteLine("Severity: {0}", fetSocketGroupView.Severity);
                Console.WriteLine("Count: {0}", fetSocketGroupView.Count);
                Console.WriteLine("Raw: \n {0}",fetSocketGroupView.GetLastSocketTrap.Information());
                Console.WriteLine("--------------\n");
            }

        }

    }
}

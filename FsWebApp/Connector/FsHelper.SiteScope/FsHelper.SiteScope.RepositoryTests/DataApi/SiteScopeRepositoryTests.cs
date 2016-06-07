using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsHelper.SiteScope.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsHelper.SiteScope.Model;

namespace FsHelper.SiteScope.Repository.Tests
{
    [TestClass()]
    public class SiteScopeRepositoryTests
    {
        SiteScopeRepository _repo;
        [TestInitialize]
        public void TestInit()
        {
            var config = new SiteScopeConfiguration
            {
                ApiUrl = "http://175.180.135.182:8080/SiteScope/services/APIDataAcquisitionImpl?wsdl",
                Username = "Administrator",
                Password = "Zaq12wsx"
            };
            Assert.AreEqual(true, config.IsComplete, config.ToJson());

            _repo = new SiteScopeRepository(config);


        }
        [TestMethod()]
        public void GetPerformanceDataTest()
        {
            var query = new SiteScopeGetDataQuery(DateTime.UtcNow.AddMinutes(-3));
            var perfData = _repo.GetPerformanceData(query);

            Assert.AreNotEqual(null, perfData, perfData.ToJsonNullIgnore());

            Assert.AreNotEqual(null, perfData.Group, perfData.ToJson());

            Console.WriteLine("Group Count: {0}", perfData.Group.Count());

            foreach (var performanceMonitorsGroup in perfData.Group)
            {
                //Console.WriteLine(performanceMonitorsGroup.name);

                foreach (var performanceMonitorsGroupMonitor in performanceMonitorsGroup.Monitor)
                {
                    foreach (var performanceMonitorsMonitorCounter in performanceMonitorsGroupMonitor.Counter)
                    {
                        Console.WriteLine(
                            "{0},{1},{2}({3}),{4},{5},{6},{7},{8},{9},{10},{11}",
                            performanceMonitorsGroup.Name,
                            performanceMonitorsGroupMonitor.Name,
                            performanceMonitorsGroupMonitor.Target,
                            performanceMonitorsGroupMonitor.TargetIp,
                            performanceMonitorsGroupMonitor.Type,
                            performanceMonitorsMonitorCounter.Name,
                            performanceMonitorsMonitorCounter.Value,
                            performanceMonitorsGroupMonitor.Time,
                            performanceMonitorsGroupMonitor.Time.UnixTimestampToDateTime()
                                        .ToString("yyyy-M-dd HH:mm:ss"),
                            performanceMonitorsGroupMonitor.Time.UnixTimestampToDateTime()
                            .AddHours(8)
                                        .ToString("yyyy-M-dd HH:mm:ss"),
                            DateTime.Now.ToString("yyyy-M-dd HH:mm:ss"),
                            (DateTime.UtcNow - performanceMonitorsGroupMonitor.Time.UnixTimestampToDateTime()).TotalMinutes
                                    );
                    }
                }
            }

        }
    }
}
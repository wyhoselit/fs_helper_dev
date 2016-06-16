using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsHelper.SiteScope.Repository.DataApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsHelper.SiteScope.Model;

namespace FsHelper.SiteScope.Repository.DataApi.Tests
{
    [TestClass()]
    public class SiteScopeExtensionsTests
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
        public void ToPerformanceDataTest()
        {
            var query = new SiteScopeGetDataQuery(DateTime.UtcNow.AddMinutes(-3));
            var perfMonitor = _repo.GetPerformanceData(query);
            
            var perfData = perfMonitor.ToPerformanceData().ToList();

            Assert.AreNotEqual(null, perfData);
            Assert.AreNotEqual(0, perfData.Count, perfData.ToJson());

            Console.WriteLine("Total PerfData: #{0}", perfData.Count);
            foreach (var siteScopePerformanceData in perfData)
            {
                Console.WriteLine(
                                    "{0},{1},{2}({3}),{4},{5},{6},{7},{8},{9},{10}",
                                    siteScopePerformanceData.GroupName,
                                    siteScopePerformanceData.MonitorName,
                                    siteScopePerformanceData.MonitorTargetName,
                                    siteScopePerformanceData.MonitorTargetIp,
                                    siteScopePerformanceData.MonitorType,
                                    siteScopePerformanceData.CounterName,
                                    siteScopePerformanceData.Value,
                                    siteScopePerformanceData.UnixTime,
                                    siteScopePerformanceData.UpdateTime.ToString("yyyy-M-dd HH:mm:ss"),
                                    DateTime.Now.ToString("yyyy-M-dd HH:mm:ss"),
                                    (DateTime.Now - siteScopePerformanceData.UpdateTime).TotalMinutes
                                            );
            

            //Console.WriteLine(siteScopePerformanceData.ToJsonNullIgnore());
            }
        }
    }
}
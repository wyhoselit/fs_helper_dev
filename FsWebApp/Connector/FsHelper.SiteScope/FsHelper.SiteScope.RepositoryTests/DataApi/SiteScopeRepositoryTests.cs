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
                //ApiUrl =  "http://175.180.135.182:8080/SiteScope/services/APIDataAcquisitionImpl?wsdl",
                ApiUrl = "http://10.2.0.15:8080/SiteScope/services/APIDataAcquisitionImpl?wsdl",
                Username = "Administrator",
                Password = "Zaq12wsx"
            };
            config.WriteJsonFile("SiteScopeConfig.conf");

            Assert.AreEqual(true, config.IsComplete, config.ToJson());

            _repo = new SiteScopeRepository(config);


        }
        [TestMethod()]
        public void GetPerformanceDataTest()
        {
            var query = new SiteScopeGetDataQuery(DateTime.UtcNow.AddMinutes(-3));
            var perfData = _repo.GetPerformanceData(query);

            Assert.AreNotEqual(null, perfData, perfData.ToJsonNullIgnore());

            Assert.AreNotEqual(null, perfData.Groups, perfData.ToJson());

            Console.WriteLine("Group Count: {0}", perfData.Groups.Count());

            foreach (var performanceMonitorsGroup in perfData.Groups)
            {
                //Console.WriteLine(performanceMonitorsGroup.name);

                foreach (var performanceMonitorsGroupMonitor in performanceMonitorsGroup.Monitors)
                {
                    foreach (var performanceMonitorsMonitorCounter in performanceMonitorsGroupMonitor.Counters)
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

        [TestMethod()]
        public void GetlastDataTest()
        {
            //var query = new SiteScopeGetDataQuery(DateTime.UtcNow.AddMinutes(-3));
            var perfData = _repo.GetLastData();

            Assert.AreNotEqual(null, perfData);
            Assert.AreNotEqual(0, perfData.Count);
            Console.WriteLine("Default Number of KPI: " + perfData.Count);
            PrintCsv(perfData);

            //var lastMin = 10;
            // perfData = _repo.GetlastData(lastMin);
            //Assert.AreNotEqual(null, perfData);
            //Assert.AreNotEqual(0, perfData.Count);
            //Console.WriteLine(lastMin +" Number of KPI: " + perfData.Count);
            //PrintCsv(perfData);

            //lastMin *= 6;
            //perfData = _repo.GetlastData(lastMin);
            //Assert.AreNotEqual(null, perfData);
            //Assert.AreNotEqual(0, perfData.Count);
            //Console.WriteLine(lastMin  + " Number of KPI: " + perfData.Count);
            //PrintCsv(perfData);

            //lastMin *= 24;

            //perfData = _repo.GetlastData(lastMin);
            //Assert.AreNotEqual(null, perfData);
            //Assert.AreNotEqual(0, perfData.Count);
            //Console.WriteLine(lastMin  + " Number of KPI: " + perfData.Count);
            //PrintCsv(perfData);

        }

        [TestMethod()]
        public void GetlastDataAgeTest()
        {
            var query = new SiteScopeGetDataQuery(DateTime.UtcNow.AddMinutes(-3));
            //var perfData = _repo.GetlastData();
            
            var lastMin = 1;
            //Console.WriteLine("Age,# Kpi, last UnixTime(min),last UnixTime(max), last Time(min),last Time(max),Current Time");

            for (int i = 0; i < 25; i++)
            {
                var now = DateTime.Now;
                var perfData = _repo.GetLastData(lastMin);
                Assert.AreNotEqual(null, perfData);
                //Assert.AreNotEqual(0, perfData.Count);
                if (perfData.Any())
                {
                    Console.WriteLine("{0},{1},{2},{3},{4},{5},{6}",
                                                         lastMin,
                                                         perfData.Count,
                                                         perfData.Min(m => m.UnixTime),
                                                         perfData.Max(m => m.UnixTime),
                                                         perfData.Min(m => m.UpdateTime).ToString("yyyy-M-dd HH:mm:ss"),
                                                         perfData.Max(m => m.UpdateTime).ToString("yyyy-M-dd HH:mm:ss"),
                                                         now.ToString("yyyy-M-dd HH:mm:ss")
                                                         );
                }
                else
                {
                    Console.WriteLine("{0},{1},{2},{3},{4},{5},{6}",
                                                         lastMin,
                                                         perfData.Count,
                                                         "NA",
                                                         "NA",
                                                         "NA",
                                                         "NA",
                                                         now.ToString("yyyy-M-dd HH:mm:ss")
                                                         );
                }
                
                //PrintCsv(perfData);
                lastMin++;
            }
            
        }

        private void PrintCsv(List<SiteScopePerformanceDataView> perfDatas)
        {
            Console.WriteLine(
                    "{0},{1},{2}({3}),{4},{5},{6},{7},{8},{9},{10}",
                    "Group name",
                    "Monitor Name",
                    "Monitor Target",
                    "IP",
                    "Monitor Type",
                    "Counter Name",
                    "Value",
                    "UnixTime",
                    "Time",
                    "Current Time",
                    "Age");

            foreach (var siteScopePerformanceData in perfDatas)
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
            }
        }
    }
}
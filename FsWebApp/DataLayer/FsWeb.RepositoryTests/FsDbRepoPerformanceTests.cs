using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.RepositoryTests
{
    using System.IO;
    using System.Text.RegularExpressions;

    using CsQuery.ExtensionMethods;

    using Foreshow.Helper;

    using FsDashboard.Model;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;
    using FsWeb.Repository;
    using FsWeb.Repository.Helpers.FsDashboard;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class FsDbRepoPerformanceTests
    {
        private static IWebAppRepository _webAppRepo;

        private static IFsDashboardRepository _fsDashboardRepo;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppConfig.db");
            if (File.Exists(dbPath))
            {
                File.Delete(dbPath);
            }
            _webAppRepo = new WebAppRepository(dbPath);

            if (File.Exists(_webAppRepo.ToDashboardConfiguration().SQLiteCachePath))
            {
                File.Delete(_webAppRepo.ToDashboardConfiguration().SQLiteCachePath);
            }

            //var nagiosConnector = new NagiosConnectorConfigView
            //{
            //    Active = true,
            //    //CacheFolder = _webAppRepo.Configuration.WebAppCachePath.GetFolder(),
            //    CacheDatabaseMinute = 2,
            //    MysqlDatabase = "nagios",
            //    MysqlServer = "localhost",
            //    MysqlPort = 3306,
            //    MysqlUsername = "nagios",
            //    MysqlPassword = "nagios",
            //    CollectHealthState = true
            //};
            //_webAppRepo.SaveNagiosConfiguration(nagiosConnector);
            //var scomConnector = new ScomConnectorConfiguration
            //{
            //    Active = true,
            //    ScomDbDataSource = ".",
            //    ScomDbDatabase = "OperationsManagerTrend",
            //    ScomDbIntegratedSerurity = false,
            //    ScomDbUsername = "dashboard",
            //    ScomDbPassword = "dashboard",
            //    CollectPerformance = true
            //};
            //_webAppRepo.SaveScomConnectorConfig(scomConnector);

            var netiqConnector = new NetiqConnectorConfiguration
            {
                Active = true,
                NetiqDbDataSource = ".",
                NetiqDbDatabase = "QDBFPG",
                NetiqDbIntegratedSerurity = false,
                NetiqDbUsername = "dashboard",
                NetiqDbPassword = "dashboard",
                CollectPerformance = true
            };
            _webAppRepo.SaveNetiqConnectorConfig(netiqConnector);

            _fsDashboardRepo = new FsDashboardRepository(_webAppRepo);
        }//TestInit


        [TestMethod]
        public async Task GetFsDashboardPerfTest()
        {
            var perfAnalysisView = _fsDashboardRepo.GetFsPerformanceViews();

            //Assert.AreNotEqual(0, perfAnalysisView.TotalCount);
            //Console.WriteLine(perfAnalysisView.TotalCount);
            Console.WriteLine(perfAnalysisView.Count);

            

        }

        [TestMethod]
        public async Task GetFsDashboardWinrtPerfTest()
        {
            var filter = new FsDbPerformanceFilter()
                             {
                                 MonitorName = "FPG-WINRT.*Availability"
                             };

            var perfView = _fsDashboardRepo.GetFsPerformanceViews(filter);

            //Assert.AreNotEqual(0, perfAnalysisView.TotalCount);
            //Console.WriteLine(perfAnalysisView.TotalCount);
            Console.WriteLine(perfView.Count);
            var pattern = @".*\(.*<Availability \((.*?)\)(.*?)>|.*\((.*?)\).*<Availability (.*?)>";

                           
            //FPG-WINRT(LE)_ERP-EnvTestU4r <Availability (LEAS13)Step 2: Run ERP env test report>
            //FPG-WINRT(QS)_Notes-LeaveFormU1 <Availability Step 2: Select leave form function>

            var winRtFormat = new List<object>();
            perfView.Select(s => new { s.MonitorName, s.Value, s.ModificationTime }).ForEach(item =>
            {
                var matches = item.MonitorName.RegMatchs(pattern);
                Match match = matches[0];
                var group = match.Groups[1].Success? match.Groups[1].Value: match.Groups[3].Value;
                var name = match.Groups[2].Success ? match.Groups[2].Value : match.Groups[4].Value;
                AlertState alert = (item.Value == 0) ? AlertState.OffLine : AlertState.OnLine;

                winRtFormat.Add(new {group,name,alert,item.ModificationTime});
            });

            winRtFormat.ForEach(s => Console.WriteLine(s.ToJSON()));

            //var winRt = perfView.Select(s => new
            //                         {
                                        
            //                            Displayname = s.MonitorName.Match(@"Availability \(")?
            //                                                            s.MonitorName.RegexReplace(@".*Availability\((.*)\)","M$1"):
            //                                                            s.MonitorName.RegexReplace(@".*\((.*?)\).*","$1")
            //                                                            ,
            //                            Group = s.MonitorName.Match(@"Availability \(.*")?
            //                                        s.MonitorName.RegexReplace(@".*<Availability.*\)(.*)>.*", "M$1") :
            //                                        s.MonitorName.RegexReplace(@".*Availability(.*)>", "$1"), 
            //                             s.Value
            //                         }).ToList();

            //Console.WriteLine(winRt.ToJSON());
        }

        [TestMethod]
        public async Task GetFsDashboardPerfFiltersTest()
        {
            var filters = new List<FsDbPerformanceFilter>()
                              {
                                  new FsDbPerformanceFilter()
                                      {
                                          //DisplayName = ""
                                          ObjectName = "processor cpu"
                                      }
                              };
            var perfAnalysisView = _fsDashboardRepo.GetTopNPerformanceAnalysisView(filters);

            Assert.AreNotEqual(0, perfAnalysisView.TotalCount);
            Console.WriteLine(perfAnalysisView.TotalCount);

            foreach (var perf in perfAnalysisView.PerformanceView.Take(10))
            {
                Console.WriteLine(perf.ToJsonNullIgnore());

            }

        }
        

        [TestMethod]
        public async Task GetFsDashboardPerfFiltersQuoteTest()
        {
            var filters = new List<FsDbPerformanceFilter>()
                              {
                                  new FsDbPerformanceFilter()
                                      {
                                          //DisplayName = ""
                                          ObjectName = @"""free space"""
                                      }
                              };
            var perfAnalysisView = _fsDashboardRepo.GetTopNPerformanceAnalysisView(filters);

            Assert.AreNotEqual(0, perfAnalysisView.TotalCount);
            Console.WriteLine(perfAnalysisView.TotalCount);

            foreach (var perf in perfAnalysisView.PerformanceView.Take(10))
            {
                Console.WriteLine(perf.ToJsonNullIgnore());

            }

        }

        [TestMethod]
        public async Task GetFsDashboardPerfNotFiltersTest()
        {
            var filters = new List<FsDbPerformanceFilter>()
                              {
                                  new FsDbPerformanceFilter()
                                      {
                                          Group ="!{vm}"
                                          //DisplayName = ""
                                          //ObjectName = "processor cpu"
                                      }
                              };
            var perfViews = _fsDashboardRepo
                                            .GetFsPerformanceViews(filters);

            Assert.AreNotEqual(0, perfViews.Count);
            Console.WriteLine(perfViews.Count);

            foreach (var perf in perfViews.Take(10))
            {
                Console.WriteLine(perf.ToJsonNullIgnore());

            }

            foreach (var result in perfViews.GroupBy(g => g.Group).Select(g => g.Key))
            {
                Console.WriteLine(result);
            }

        }

        [TestMethod()]
        public async Task ApplyFormulaTest()
        {
            var filters = new List<FsDbPerformanceFilter>()
                              {
                                  new FsDbPerformanceFilter()
                                      {
                                          //DisplayName = ""
                                          //MonitorName = "free",
                                          Formula = "100-v",
                                          Unit = "%"
                                      }
                              };
            var perfAnalysisView = _fsDashboardRepo.GetTopNPerformanceAnalysisView(filters);

            Assert.AreNotEqual(0, perfAnalysisView.TotalCount);
            Console.WriteLine(perfAnalysisView.TotalCount);

            Console.WriteLine(perfAnalysisView.AnalysisValue.ToJsonNullIgnore());

            foreach (var perf in perfAnalysisView.PerformanceView.OrderByDescending(s => s.Value).Take(10))
            {
                Console.WriteLine(perf.Value);

                //Console.WriteLine(perf.ToJsonNullIgnore());

            }
        }
    }// class
}

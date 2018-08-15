namespace FsWeb.RepositoryTests
{
    #region

    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;


    using Foreshow.Helper;

    using FsDashboard.Model;
    using FsDashboard.Model.ViewModel;

    using FsWeb.Models;
    using FsWeb.Repository;
    using FsWeb.Repository.Helpers.FsDashboard;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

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
            var scomConnector = new ScomConnectorConfiguration();
            //var scomConnector = new ScomConnectorConfiguration
            //{
            //    Active = true,
            //    ScomDbDataSource = "10.2.5.15",
            //    ScomDbDatabase = "OperationsManagerTrend",
            //    ScomDbIntegratedSerurity = false,
            //    ScomDbUsername = "dashboard",
            //    ScomDbPassword = "dashboard",
            //    CollectPerformance = true
            //};
            //_webAppRepo.SaveScomConnectorConfig(scomConnector);

            //scomConnector = new ScomConnectorConfiguration
            //{
            //    Active = true,
            //    ScomDbDataSource = "10.2.10.26",
            //    ScomDbDatabase = "OperationsManager_TPMTW",
            //    ScomDbIntegratedSerurity = false,
            //    ScomDbUsername = "dashboard",
            //    ScomDbPassword = "dashboard",
            //    CollectPerformance = true
            //};
            //_webAppRepo.SaveScomConnectorConfig(scomConnector);

            var netiqConnector = new NetiqConnectorConfiguration
            {
                Active = true,
                NetiqDbDataSource = "10.2.10.26",
                NetiqDbDatabase = "QDBTaipower",
                NetiqDbIntegratedSerurity = false,
                NetiqDbUsername = "dashboard",
                NetiqDbPassword = "dashboard",
                CollectPerformance = true
            };
            _webAppRepo.SaveNetiqConnectorConfig(netiqConnector);
            var config = new Dictionary<string, string>();
            config.Add("AutoUpdateCache", "False");

            config.Add("CacheFolder", @"E:\WebApp\FsWebApp\App_Data\.Cache");
            _webAppRepo.SaveFsDashboardConfig(
                config
                );
            _fsDashboardRepo = new FsDashboardRepository(_webAppRepo);
        } //TestInit

        [TestMethod]
        public void GetFsDashboardPerfTest()
        {
            var perfAnalysisView = _fsDashboardRepo.GetFsPerformanceViews();

            //Assert.AreNotEqual(0, perfAnalysisView.TotalCount);
            //Console.WriteLine(perfAnalysisView.TotalCount);
            Console.WriteLine(perfAnalysisView.Count);
        }

        public class FpgWinRtAvailableView
        {
            public string DisplayName { get; set; }

            public DateTime ModificationTime { get; set; }

            public AlertState AlertState { get; set; }

            public string Step1 { get; set; }

            public AlertState Step1AlertState { get; set; }

            public string Step2 { get; set; }

            public AlertState Step2AlertState { get; set; }

            public string Step3 { get; set; }

            public AlertState Step3AlertState { get; set; }
        }

        [TestMethod]
        public void GetFsDashboardWinrtPerfTest()
        {
            var filter = new FsDbPerformanceFilter { MonitorName = "WINRT.*Availability" };

            var perfView = _fsDashboardRepo.GetFsPerformanceViews(filter);

            //Assert.AreNotEqual(0, perfAnalysisView.TotalCount);
            //Console.WriteLine(perfAnalysisView.TotalCount);
            Console.WriteLine(perfView.Count);
            var pattern =
                @".*\((.*)\)_(.*) <Availability \((.*?)\).*(Step.*?):(.*)>|.*\((.*)\)_(.*) <Availability.*(Step.*?):(.*)>";

            //FPG-WINRT(LE)_ERP-EnvTestU4r <Availability (LEAS13)Step 2: Run ERP env test report>
            //FPG-WINRT(QS)_Notes-LeaveFormU1 <Availability Step 2: Select leave form function>

            var winRtData = new List<dynamic>();
            foreach (var item in perfView.Where(w => w.MonitorName.Match("WINRT.*Availability"))
                .Select(s => new { s.MonitorName, s.Value, s.ModificationTime }))
            {
                var matches = item.MonitorName.RegMatchs(pattern);
                            Match match = matches[0];
                            var group = string.Empty;
                            var step = string.Empty;
                            var description = string.Empty;
                            if (match.Groups[3].Success)
                            {
                                group = match.Groups[3].Value + "_" + match.Groups[2].Value;
                                step = match.Groups[4].Value;
                                description = match.Groups[5].Value.Trim();
                            }
                            else
                            {
                                group = match.Groups[6].Value + "_" + match.Groups[7].Value;
                                step = match.Groups[8].Value;
                                description = match.Groups[9].Value.Trim();
                            }

                            AlertState alert = (item.Value == 0) ? AlertState.Critical : AlertState.OnLine;

                            winRtData.Add(
                                new
                                    {
                                        group,
                                        step,
                                        description,
                                        AlertState = alert,
                                        item.ModificationTime,
                                        item.MonitorName
                                    });
            }
            

            var winRtFormat =
                winRtData.GroupBy(s => new { s.group })
                    .Select(
                        g =>
                        new
                            {
                                DisplayName = g.Key.group,
                                Step1 = g.Where(s => s.step == "Step 1").Select(s => s.description).FirstOrDefault(),
                                Step1AlertState =
                            g.Where(s => s.step == "Step 1")
                            .Select(s => s.AlertState)
                            .DefaultIfEmpty(AlertState.Unknown)
                            .First(),
                                Step2 = g.Where(s => s.step == "Step 2").Select(s => s.description).FirstOrDefault(),
                                Step2AlertState =
                            g.Where(s => s.step == "Step 2")
                            .Select(s => s.AlertState)
                            .DefaultIfEmpty(AlertState.Unknown)
                            .First(),
                                Step3 = g.Where(s => s.step == "Step 3").Select(s => s.description).FirstOrDefault(),
                                Step3AlertState =
                            g.Where(s => s.step == "Step 3")
                            .Select(s => s.AlertState)
                            .DefaultIfEmpty(AlertState.Unknown)
                            .First(),
                                ModificationTime = g.Max(m => m.ModificationTime),
                                AlertState = g.Min(a => a.AlertState) ?? AlertState.Unknown
                            })
                    .ToList();

            var topAnalysis = new TopNHealthStateAnalysisView();
            topAnalysis.TotalCount = winRtFormat.Count();
            topAnalysis.AlertState = winRtFormat.Min(a => (int)a.AlertState);
            topAnalysis.AlertSummary.OnLineCount = winRtFormat.Count(s => s.AlertState == AlertState.OnLine || s.AlertState == AlertState.Information);
            topAnalysis.AlertSummary.OffLineCount = winRtFormat.Count(s => s.AlertState == AlertState.OffLine || s.AlertState == AlertState.Critical);
            topAnalysis.AlertSummary.CriticalCount = winRtFormat.Count(s => s.AlertState == AlertState.OffLine || s.AlertState == AlertState.Critical);
            topAnalysis.AlertSummary.UnKnownCount = winRtFormat.Count(s => s.AlertState == AlertState.Unknown);
            topAnalysis.AlertSummary.TotalCount = winRtFormat.Count();

            topAnalysis.TopNArray = winRtFormat.DataShapedObject();

            Console.WriteLine(topAnalysis.ToJsonNullIgnore());
        }

        [TestMethod]
        public void GetFsDashboardPerfFiltersTest()
        {
            var filters = new List<FsDbPerformanceFilter>
                              {
                                  new FsDbPerformanceFilter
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
        public void GetFsDashboardPerfFiltersQuoteTest()
        {
            var filters = new List<FsDbPerformanceFilter>
                              {
                                  new FsDbPerformanceFilter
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
        public void GetFsDashboardPerfFsDashboardDecimalTest()
        {
            var filters = new List<FsDbPerformanceFilter>
                              {
                                  new FsDbPerformanceFilter
                                      {
                                       FullName = "ADOQuery.*.<Response.Time",
                                          //Group = "FsDashboard"
                                          //DisplayName = ""
                                          //ObjectName = "processor cpu"
                                      }
                              };
            var perfViews = _fsDashboardRepo.GetFsPerformanceViews(filters);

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


        [TestMethod]
        public void GetFsDashboardPerfFsDashboardFiltersTest()
        {
            var filters = new List<FsDbPerformanceFilter>
                              {
                                  new FsDbPerformanceFilter
                                      {
                                          Group = "FsDashboard"
                                          //DisplayName = ""
                                          //ObjectName = "processor cpu"
                                      }
                              };
            var perfViews = _fsDashboardRepo.GetFsPerformanceViews(filters);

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

        [TestMethod]
        public void GetFsDashboardPerfNotFiltersTest()
        {
            var filters = new List<FsDbPerformanceFilter>
                              {
                                  new FsDbPerformanceFilter
                                      {
                                          Group = "!{vm}"
                                          //DisplayName = ""
                                          //ObjectName = "processor cpu"
                                      }
                              };
            var perfViews = _fsDashboardRepo.GetFsPerformanceViews(filters);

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

        [TestMethod]
        public void ApplyFormulaTest()
        {
            var filters = new List<FsDbPerformanceFilter>
                              {
                                  new FsDbPerformanceFilter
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
    } // class

    public static class Extensions
    {
        public static IEnumerable<IEnumerable<T>> Transpose<T>(this IEnumerable<IEnumerable<T>> source)
        {
            return from row in source
                   from col in row.Select((x, i) => new KeyValuePair<int, T>(i, x))
                   group col.Value by col.Key
                   into c
                   select c as IEnumerable<T>;
        }
    }
}
namespace FsWeb.Repository.Tests
{
    #region

    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    using FsDashboard.Model;
    using FsDashboard.Model.ViewModel;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;
    using FsWeb.Repository.Helpers.FsDashboard;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    [TestClass]
    public class FsDashboardRepositoryTests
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

            var nagiosConnector = new NagiosConnectorConfigView
                                      {
                                          Active = true,
                                          //CacheFolder = _webAppRepo.Configuration.WebAppCachePath.GetFolder(),
                                          CacheDatabaseMinute = 2,
                                          MysqlDatabase = "nagios",
                                          MysqlServer = "localhost",
                                          MysqlPort = 3306,
                                          MysqlUsername = "nagios",
                                          MysqlPassword = "nagios",
                                      };
            _webAppRepo.SaveNagiosConfiguration(nagiosConnector);
            var scomConnector = new ScomConnectorConfiguration
                                    {
                                        Active = true,
                                        ScomDbDataSource = ".",
                                        ScomDbDatabase = "OperationsManagerTrend",
                                        ScomDbIntegratedSerurity = false,
                                        ScomDbUsername = "dashboard",
                                        ScomDbPassword = "dashboard"
                                    };
            _webAppRepo.SaveScomConnectorConfig(scomConnector);

            _fsDashboardRepo = new FsDashboardRepository(_webAppRepo);
        }

        [TestMethod]
        public async Task GetFsDashboardStateTest()
        {
            TopNHealthStateAnalysisView stateAnalysisViews = _fsDashboardRepo.GetTopNHealthStateAnalysisView();

            Assert.AreNotEqual(0, stateAnalysisViews.TotalCount);
            Console.WriteLine(stateAnalysisViews.TotalCount);
        }

        [TestMethod]
        public async Task GetFsDashboardPerfTest()
        {
            var perfAnalysisView = _fsDashboardRepo.GetTopNPerformanceAnalysisView();

            Assert.AreNotEqual(0, perfAnalysisView.TotalCount);
            Console.WriteLine(perfAnalysisView.TotalCount);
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
        public async Task GetFsDbHealthStateListTest()
        {
            FsDbHealthStateList stateList = _fsDashboardRepo.GetFsDbHealthStateList(new List<FsDbHealthStateFilter>());

            Assert.AreNotEqual(0, stateList.Count);

            foreach (var state in stateList.Take(10))
            {
                Console.WriteLine(state.ToJsonNullIgnore());
            }
        }

        [TestMethod]
        public async Task GetFsHealthStateViewTest()
        {
            var filters = new List<FsDbHealthStateFilter>();

            List<FsHealthStateView> stateView = _fsDashboardRepo.GetFsHealthStateViews(filters);

            Assert.AreNotEqual(0, stateView.Count);

            foreach (var state in stateView.Take(10))
            {
                Console.WriteLine(state.ToJsonNullIgnore());
            }
        }
    }
}
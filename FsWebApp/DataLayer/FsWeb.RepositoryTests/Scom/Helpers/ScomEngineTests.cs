using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsWeb.Repository.Scom.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsWeb.Models;
using FsWeb.Repository.Helpers.FsDashboard;

namespace FsWeb.Repository.Scom.Helpers.Tests
{
    [TestClass()]
    public class ScomEngineTests
    {
        private static IWebAppRepository _webAppRepo;

        private static IFsDashboardRepository _fsDashboardRepo;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppScomConfig.db");
            if (File.Exists(dbPath))
            {
                File.Delete(dbPath);
            }
            _webAppRepo = new WebAppRepository(dbPath);

            if (File.Exists(_webAppRepo.ToDashboardConfiguration().SQLiteCachePath))
            {
                File.Delete(_webAppRepo.ToDashboardConfiguration().SQLiteCachePath);
            }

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

            scomConnector = new ScomConnectorConfiguration
            {
                Active = true,
                ScomDbDataSource = "10.2.5.15",
                ScomDbDatabase = "OperationsManager_TPMTW",
                ScomDbIntegratedSerurity = false,
                ScomDbUsername = "dashboard",
                ScomDbPassword = "dashboard",
                CollectPerformance = true
            };
            _webAppRepo.SaveScomConnectorConfig(scomConnector);

            
            _fsDashboardRepo = new FsDashboardRepository(_webAppRepo);
        } //TestInit

        [TestMethod]
        public async Task GetFsDashboardPerfTest()
        {
            var perfAnalysisView = _fsDashboardRepo.GetFsPerformanceViews();

            //Assert.AreNotEqual(0, perfAnalysisView.TotalCount);
            //Console.WriteLine(perfAnalysisView.TotalCount);
            Console.WriteLine(perfAnalysisView.Count);
        }

    }
}
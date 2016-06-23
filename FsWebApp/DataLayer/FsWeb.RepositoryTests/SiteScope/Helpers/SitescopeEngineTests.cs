using System;
using System.IO;
using System.Linq;
using Foreshow.Helper;
using FsWeb.Models;
using FsWeb.Repository.Helpers.FsDashboard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.Repository.SiteScope.Helpers.Tests
{
    [TestClass]
    public class SitescopeEngineTests
    {
        private static IWebAppRepository _webAppRepo;
        private static IFsDashboardRepository _fsDashboardRepo;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppSitescopeConfig.db");
            if (File.Exists(dbPath))
            {
                File.Delete(dbPath);
            }
            _webAppRepo = new WebAppRepository(dbPath);

            if (File.Exists(_webAppRepo.ToDashboardConfiguration().SQLiteCachePath))
            {
                File.Delete(_webAppRepo.ToDashboardConfiguration().SQLiteCachePath);
            }
            var sitescopeConnector = new SitescopeConnectorConfiguration
            {
                Server = "http://10.2.0.15:8080/SiteScope/services/APIDataAcquisitionImpl?wsdl",
                Username = "administrator",
                Password = "Zaq12wsx",
                AgeInMinute = 60,
                Active = true,
                CollectPerformance = true
            };

            _webAppRepo.SaveSitescopeConnectorConfig(sitescopeConnector);
            _fsDashboardRepo = new FsDashboardRepository(_webAppRepo);
        } //TestInit

        [TestMethod]
        public void GetAllPerformanceAsyncTest()
        {
            var perfAnalysisView = _fsDashboardRepo.GetFsPerformanceViews();
            Console.WriteLine(perfAnalysisView.Count);

            foreach (var perf in perfAnalysisView.Take(10))
            {
                Console.WriteLine(perf.ToJsonNullIgnore());
            }
        }
    }
}
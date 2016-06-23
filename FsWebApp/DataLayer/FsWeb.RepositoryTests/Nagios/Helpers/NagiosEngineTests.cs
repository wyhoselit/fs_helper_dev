using System;
using System.IO;
using System.Threading.Tasks;
using FsWeb.Models.ViewModels;
using FsWeb.Repository.Helpers.FsDashboard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.Repository.Nagios.Helpers.Tests
{
    [TestClass]
    public class NagiosEngineTests
    {
        private static IWebAppRepository _webAppRepo;
        private static IFsDashboardRepository _fsDashboardRepo;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppNagiosConfig.db");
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
                CollectHealthState = true
            };
            _webAppRepo.SaveNagiosConfiguration(nagiosConnector);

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
using System.Threading;
using FsWeb.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.Repository.Tests
{
    #region

    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;
    using FsWeb.Repository.Helpers.FsDashboard;

    using global::FsDashboard.Model;
    using global::FsDashboard.Model.ViewModel;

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
                //File.Delete(dbPath);
            }
            _webAppRepo = new WebAppRepository(dbPath);

            if (File.Exists(_webAppRepo.ToDashboardConfiguration().SQLiteCachePath))
            {
                File.Delete(_webAppRepo.ToDashboardConfiguration().SQLiteCachePath);
            }

            //var nagiosConnector = new NagiosConnectorConfigView
            //                          {
            //                              Active = true,
            //                              //CacheFolder = _webAppRepo.Configuration.WebAppCachePath.GetFolder(),
            //                              CacheDatabaseMinute = 2,
            //                              MysqlDatabase = "nagios",
            //                              MysqlServer = "localhost",
            //                              MysqlPort = 3306,
            //                              MysqlUsername = "nagios",
            //                              MysqlPassword = "nagios"
            //                          };
            //_webAppRepo.SaveNagiosConfiguration(nagiosConnector);
            var scomConnector = new ScomConnectorConfiguration
            {
                Active = false,
                ScomDbDataSource = "10.2.10.26",
                ScomDbDatabase = "OperationsManager",
                ScomDbIntegratedSerurity = false,
                ScomDbUsername = "dashboard",
                ScomDbPassword = "dashboard",
                CollectHealthState = true,
                CollectPerformance = true,
                CollectAlert = true
            };
            _webAppRepo.SaveScomConnectorConfig(scomConnector);
            scomConnector = new ScomConnectorConfiguration
            {
                Active = true,
                ScomDbDataSource = "10.2.10.26",
                ScomDbDatabase = "OperationsManagerTp",
                ScomDbIntegratedSerurity = false,
                ScomDbUsername = "dashboard",
                ScomDbPassword = "dashboard",
                CollectHealthState = true,
                CollectPerformance = true,
                CollectAlert = true
            };
            _webAppRepo.SaveScomConnectorConfig(scomConnector);

            _fsDashboardRepo = new FsDashboardRepository(_webAppRepo);
        }
        //Health State Test @ FsDbRepoHealthStateTests.cs
        //Performance Test @ FsDbRepoPerformanceTests.cs
        
        [TestMethod()]
        public void UpdateCacheTest()
        {
            Assert.AreEqual(true, "True".Convert<bool>(), "True".Convert<bool>().ToJson());
            Assert.AreEqual(true, "true".Convert<bool>(), "true".Convert<bool>().ToJson());
            Assert.AreEqual(true, "1".Convert<bool>(), "1".Convert<bool>().ToJson());
            Assert.AreEqual(true, "100".Convert<bool>(), "100".Convert<bool>().ToJson());

            Assert.AreEqual(false, "False".Convert<bool>(), "False".Convert<bool>().ToJson());
            Assert.AreEqual(false, "false".Convert<bool>(), "false".Convert<bool>().ToJson());
            Assert.AreEqual(false, "0".Convert<bool>(), "0".Convert<bool>().ToJson());

        }

        

    }
}
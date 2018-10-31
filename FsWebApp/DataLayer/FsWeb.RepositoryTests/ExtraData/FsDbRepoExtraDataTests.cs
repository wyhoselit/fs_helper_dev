using System.Threading;
using Foreshow.Helper;
using Foreshow.Helper.Model;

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
    public class FsDbRepoExtraDataTests
    {
        private static IWebAppRepository _webAppRepo;

        private static IFsDashboardRepository _fsDashboardRepo;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppExtraConfig.db");
            if (File.Exists(dbPath))
            {
                File.Delete(dbPath);
            }
            _webAppRepo = new WebAppRepository(dbPath);

            if (File.Exists(_webAppRepo.ToDashboardConfiguration().SQLiteCachePath))
            {
              //  File.Delete(_webAppRepo.ToDashboardConfiguration().SQLiteCachePath);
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
                CollectPerformance = true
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
                CollectPerformance = true
            };
            _webAppRepo.SaveScomConnectorConfig(scomConnector);
            var config = new Dictionary<string, string>();
            config.Add("AutoUpdateCache", "False");

            config.Add("CacheFolder", @"E:\WebApp\FsWebApp\App_Data\.Cache");
            _webAppRepo.SaveFsDashboardConfig(
                config
                );

            _fsDashboardRepo = new FsDashboardRepository(_webAppRepo);
        }


        
        [TestMethod]
        public void GetGetExtraDataViewTest()
        {
            var filter = new FsDbHealthStateFilter();
            filter.FullName = "computer:";
            

            var views = _fsDashboardRepo.GetExtraDataView(filter,"Host,Fullname");

            Assert.AreNotEqual(0, views.Count);

            foreach (var view in views.Take(10))
            {
                Console.WriteLine(view.ToJsonNullIgnore());
            }
        }
    }
}
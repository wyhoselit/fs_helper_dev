using System;
using System.Collections.Generic;
using System.IO;
using CsQuery.ExtensionMethods;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;
using FsWeb.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.RepositoryTests.Widget
{
    [TestClass]
    public class FsDashboardWidgetTests
    {
        private static IWebAppRepository _webAppRepo;
        private static IFsDashboardRepository _fsDashboardRepo;

        [TestMethod]
        public void GetFsDashboardWidgetTest()
        {
            var checkHealthState = _fsDashboardRepo.GetFsDbHealthStateList();

            

            Assert.AreNotEqual(0, checkHealthState.Count);
        }

        [TestInitialize]
        public void TestInitSetup()
        {
            //get config from local web config

            //var dbPath = Path.Combine(@"E:\WebApp\FsWebApp\App_Data", "webAppConfig.db");

            var dbPath = Path.Combine("App_Data", "webAppConfig.db");
            _webAppRepo = new WebAppRepository(dbPath);

            var scomConnector = new ScomConnectorConfiguration
            {
                Active = true,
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
            Console.WriteLine("Fsdashboard Config: "+ _fsDashboardRepo.Configuration.ToJson(JsonFormatting.Indented));
            //_fsDashboardRepo.Configuration.AutoUpdateCache = false;
        }
    }
}
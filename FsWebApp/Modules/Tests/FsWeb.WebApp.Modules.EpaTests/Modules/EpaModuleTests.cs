using System;
using System.Collections.Generic;
using System.IO;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;
using FsWeb.Models;
using FsWeb.Repository;
using FsWeb.Repository.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nancy;
using Nancy.Json;
using Nancy.Testing;

namespace FsWeb.WebApp.Modules.Epa.Modules.Tests
{
    [TestClass]
    public class EpaModuleTests
    {
        private static IWebAppRepository _webAppRepo;
        private static IFsDashboardRepository _fsdbRepo;
        private Browser _browser;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = string.Empty;

            dbPath = Path.Combine("App_Data", "webAppEPAConfig.db");
            //dbPath = @"E:\WebApp\FsWebApp\App_Data\webAppDb.db";

            if (File.Exists(dbPath))
            {
                File.Delete(dbPath);
            }

            _webAppRepo = new WebAppRepository(dbPath);
            var icingaConnector = new IcingaConnectorConfiguration
            {
                Active = true,
                CollectPerformance = true,
                MysqlServer = "10.2.10.60",
                MysqlDatabase = "icinga",
                MysqlUsername = "dashboard",
                MysqlPassword = "dashboard",
                MysqlPort = 3306,
            };
            _webAppRepo.SaveIcingaConnectorConfiguration(icingaConnector);

            var config = new Dictionary<string, string>();
            config.Add("AutoUpdateCache", "False");
            _webAppRepo.SaveFsDashboardConfig(
                config
                );
            _webAppRepo.FsModules.AddModule(_webAppRepo.IcingaModule);
            _fsdbRepo = new FsDashboardRepository(_webAppRepo);
            var bootStrapper = new ConfigurableBootstrapper(
                w =>
                {
                    w.Module<EpaModule>();
                    w.Dependencies(_webAppRepo);
                    w.Dependencies(_fsdbRepo);
                });
            JsonSettings.MaxJsonLength = int.MaxValue;
            _browser = new Browser(bootStrapper);
        }

        [TestMethod]
        public void EpaModuleTest()
        {

            var response = _browser.Get("/sdata/epa/topNSqlServer", with =>
             {
                 with.HttpRequest();
                 //with.Query("host", "a0-ncs");
                 with.Query("fields", "hostAlias,hostPath,displayName,description,fullName,healthState,healthStateDesc,alertState,value");
             });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response.Body.AsString().FromJson<StatusDataItem>();
            
            Console.WriteLine($"dataitem: {dataItem.Value}");
        }


        [TestMethod]
        public void EpaModuleFilterTest()
        {

            var response = _browser.Get("/sdata/epa/topNSqlServer", with =>
            {
                with.HttpRequest();
                with.Query("host", "a0-ncs");
                with.Query("fields", "hostAlias,hostPath,displayName,description,fullName,healthState,healthStateDesc,alertState,value");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response.Body.AsString().FromJson<StatusDataItem>();

            Console.WriteLine($"dataitem: {dataItem.Value}");
        }
    }
}
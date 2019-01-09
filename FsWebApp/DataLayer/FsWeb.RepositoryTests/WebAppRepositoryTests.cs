using FsWeb.Repository;
using System;
using System.Collections.Generic;
using System.IO;
using Foreshow.Helper;
using FsWeb.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.Repository.Tests
{
    [TestClass]
    public class WebAppRepositoryTests
    {
        private static IWebAppRepository _webAppRepo;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppConfig.db");
            //if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppRepository(dbPath);
        }

        [TestMethod]
        public void GetFsDashboardConfigTest()
        {
            var config = _webAppRepo.GetFsDashboardConfigCache();
            foreach (var keylist in config)
            {
                Console.WriteLine(keylist.Key + ":" + keylist.Value);
            }
            Console.WriteLine("CachePath: " + config["CachePath"]);
        }

        [TestMethod]
        public void WebAppRepositoryInitTest()
        {
            var config = _webAppRepo.GetAllRepositoryConfigs();
            Console.WriteLine(config.ToJson());
        }

        [TestMethod]
        public void SaveWebAppRepositoryConfigTest()
        {
            var config = _webAppRepo.GetRepositoryConfig();
            config.DbCacheMinute++;
            var saved = _webAppRepo.SaveWebAppRepositoryConfig(config);
            Assert.AreEqual(true, saved.Status, saved.Message);
            Console.WriteLine(_webAppRepo.GetRepositoryConfig().ToJsonNullIgnore());
        }

        [TestMethod]
        public void SaveFsDashboardConfigTest()
        {
            var config = _webAppRepo.GetFsDashboardConfig();
            Console.WriteLine(config.ToJsonNullIgnore());
            config["RepoCacheMinute"] = (config["RepoCacheMinute"].ToInt32() + 1).ToString();

            var saved = _webAppRepo.SaveFsDashboardConfig(config);

            Assert.AreEqual(true, saved.Status, saved.Message);

            Console.WriteLine(saved.Data.ToJsonNullIgnore());
        }

        [TestMethod]
        public void GetFsDashboardConfigCacheTest()
        {
            var config = _webAppRepo.GetFsDashboardConfigCache();
            Console.WriteLine(config.ToJsonNullIgnore());
        }

        [TestMethod]
        public void GetFsDashboardConfigObjectTest()
        {
            var config = _webAppRepo.GetFsDashboardConfigObject();
            Console.WriteLine(config.ToJsonNullIgnore());
            //Console.WriteLine(config.version);
        }

        [TestMethod]
        public void GetAllRepositoryConfigsScopeTest()
        {
            var config = _webAppRepo.GetAllRepositoryConfigsScope();
            Console.WriteLine(config.ToJson());
        }

        [TestMethod]
        public void SaveWebAppRepositoryConfigScopeTest()
        {
            var config = _webAppRepo.GetRepositoryConfigScope();
            Console.WriteLine(config.ToJsonNullIgnore());
            config.DbCacheMinute++;

            var saved = _webAppRepo.SaveWebAppRepositoryConfigScope(config);

            Assert.AreEqual(true, saved.Status, saved.Message);

            Console.WriteLine(saved.Data.ToJsonNullIgnore());
        }

        [TestMethod]
        public void SaveSitescopeConnectorConfigTest()
        {
        }

        [TestMethod]
        public void GetFsConnectorStateViewTest()
        {
            _webAppRepo.SaveScomConnectorConfig(new ScomConnectorConfiguration());
            var connectorsInfo = _webAppRepo.GetFsConnectorStateView();

            Assert.AreNotEqual(0, connectorsInfo.TotalConnectors);

            Console.WriteLine(connectorsInfo.ToJson());
        }

        [TestMethod()]
        public void SaveIcingaConnectorSettingTest()
        {
            Assert.Fail();
        }
    }
}
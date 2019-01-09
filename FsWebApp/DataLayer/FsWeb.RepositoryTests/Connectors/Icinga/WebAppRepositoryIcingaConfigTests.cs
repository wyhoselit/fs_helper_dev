using System;
using System.IO;
using System.Linq;
using Foreshow.Helper;
using FsWeb.Models;
using FsWeb.Repository.Connectors.Icinga.Helpers;
using FSHelper.Icinga.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.Repository.Tests
{
    [TestClass]
    public class WebAppRepositoryIcingaConfigTests
    {
        private static IWebAppRepository _webAppRepo;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppIncinga.db");
            //if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppRepository(dbPath);
        }

        [TestMethod]
        public void GetAllIcingaConfiguationsTest()
        {
            var configs = _webAppRepo.GetAllIcingaConnectorConfiguations();
            Assert.AreEqual(true, configs.Any(), configs.ToJson());
        }

        [TestMethod]
        public void SaveIcingaConnectorSettingTest()
        {
            var c = new IcingaConfiguration
            {
                Mysql = new MysqlDbSetting
                {
                    Database = "icinga",
                    Server = "10.2.10.60",
                    UserName = "dashboard",
                    Password = "oopp890-"
                },
                CacheDatabaseTime = TimeSpan.FromMinutes(3),
               
            };
            var config = new GeneralConnectorConfiguation
            {
                Config = c.ToJson()
            };
            var result = _webAppRepo.SaveIcingaConnectorConfiguration(config.ToIcingaConnectorConfiguration());
            Assert.AreEqual(true, result.Status, result.Message);
            Console.WriteLine($"result: {result.ToJson()}");
            GetAllIcingaConfiguationsTest();
        }
        [TestMethod]
        public void UpdateIcingaConnectorSettingTest()
        {
            var config = _webAppRepo.GetAllIcingaConnectorConfiguations().FirstOrDefault();
            Assert.AreNotEqual(null, config);
            Console.WriteLine($"current: {config.ToJsonNullIgnore()}");

            config.Active = !config.Active;

            var result = _webAppRepo.SaveIcingaConnectorConfiguration(config);

            Assert.AreEqual(true, result.Status, result.Message);
            Console.WriteLine($"result: {result.ToJson()}");
            GetAllIcingaConfiguationsTest();
        }
        [TestMethod]
        public void DeleteIcingaConnectorSettingTest()
        {
            var tmpConfig = new GeneralConnectorConfiguation {Config = new IcingaConfiguration().ToJson()};
            var save = _webAppRepo.SaveIcingaConnectorConfiguration(tmpConfig.ToIcingaConnectorConfiguration());
            Assert.AreEqual(true,save.Status);

            var config = save.Data as GeneralConnectorConfiguation;
            Assert.AreNotEqual(null, config);
            Console.WriteLine($"current: {config.ToJsonNullIgnore()}");
            
            var result = _webAppRepo.DeleteIcingaConnectorConfiguration(config.ToIcingaConnectorConfiguration());

            Assert.AreEqual(true, result.Status, result.Message);
            Console.WriteLine($"result: {result.ToJson()}");
            GetAllIcingaConfiguationsTest();
        }
    }
}
using System;
using System.IO;
using System.Linq;
using Foreshow.Helper;
using FsWeb.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.Repository.Tests
{
    [TestClass]
    public class WebAppRepositoryExtraDataConfigTests
    {
        private static IWebAppRepository _webAppRepo;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppExtraConfig.db");
            //if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppRepository(dbPath);
        }

        [TestMethod]
        public void GetAllExtraDataConfiguationsTest()
        {
            var configs = _webAppRepo.GetAllExtraDataConfiguations();
            Assert.AreEqual(true, configs.Any(), configs.ToJson());
        }

        [TestMethod]
        public void SaveExtraDataConnectorSettingTest()
        {
            var config = new GeneralConnectorConfiguation
            {
                Config = "http://test/demo.csv"
            };
            var result = _webAppRepo.SaveExtraDataConnectorSetting(config);
            Assert.AreEqual(true, result.Status, result.Message);
            Console.WriteLine($"result: {result.ToJson()}");
            GetAllExtraDataConfiguationsTest();
        }
        [TestMethod]
        public void UpdateExtraDataConnectorSettingTest()
        {
            var config = _webAppRepo.GetAllExtraDataConfiguations().FirstOrDefault();
            Assert.AreNotEqual(null, config);
            Console.WriteLine($"current: {config.ToJsonNullIgnore()}");

            config.Active = !config.Active;

            var result = _webAppRepo.SaveExtraDataConnectorSetting(config);

            Assert.AreEqual(true, result.Status, result.Message);
            Console.WriteLine($"result: {result.ToJson()}");
            GetAllExtraDataConfiguationsTest();
        }
        [TestMethod]
        public void DeleteExtraDataConnectorSettingTest()
        {
            var tmpConfig = new GeneralConnectorConfiguation {Config = "toDelete.csv"};
            var save = _webAppRepo.SaveExtraDataConnectorSetting(tmpConfig);
            Assert.AreEqual(true,save.Status);

            var config = save.Data as GeneralConnectorConfiguation;
            Assert.AreNotEqual(null, config);
            Console.WriteLine($"current: {config.ToJsonNullIgnore()}");
            
            var result = _webAppRepo.DeleteExtraDataConnectorConfiguration(config);

            Assert.AreEqual(true, result.Status, result.Message);
            Console.WriteLine($"result: {result.ToJson()}");
            GetAllExtraDataConfiguationsTest();
        }
    }
}
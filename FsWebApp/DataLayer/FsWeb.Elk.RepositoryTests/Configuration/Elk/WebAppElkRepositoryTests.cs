using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsWeb.Elk.Repository;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsWeb.Models;

namespace FsWeb.Elk.Repository.Tests
{
    [TestClass()]
    public class WebAppElkRepositoryTests
    {
        private static IWebAppElkRepository _webAppRepo;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppConfigElk.db");
            //if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppElkRepository(dbPath);
        }


        [TestMethod()]
        public void SaveElkConfigurationTest()
        {
            var elkConfig = new ElkConfiguration();
            var saved = _webAppRepo.SaveElkConfiguration(elkConfig);
            Assert.AreEqual(true, saved.Status, saved.Message);

            Console.WriteLine($"return Data: {saved.Data.ToJson()}");
            GetElkConfigurationTest();
        }

        [TestMethod]
        public void GetElkConfigurationTest()
        {
            var configs = _webAppRepo.GetAllElkConfigurations();
            Assert.AreEqual(true, configs.Any());
            Console.WriteLine($"return Data: {configs.ToJson()}");
        }

        [TestMethod]
        public void DeleteElkConfigurationTest()
        {
            var configs = _webAppRepo.GetAllElkConfigurations();
            Assert.AreEqual(true, configs.Any());
            var opStatus = _webAppRepo.DeleteElkConfiguration(configs.First());
            Assert.AreEqual(true,opStatus.Status, opStatus.Message);
            configs = _webAppRepo.GetAllElkConfigurations();
            Assert.AreEqual(true, configs.Any());
            opStatus = _webAppRepo.DeleteElkConfiguration(configs.First().Id);

            Assert.AreEqual(true, opStatus.Status,opStatus.Message);

            GetElkConfigurationTest();
        }

    }
}
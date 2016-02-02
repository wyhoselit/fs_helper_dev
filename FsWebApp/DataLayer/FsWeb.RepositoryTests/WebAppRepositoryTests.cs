using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsWeb.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FsWeb.Repository.Tests
{
    using System.IO;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Models;

    [TestClass()]
    public class WebAppRepositoryTests
    {
        private static IWebAppRepository _webAppRepo;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppConfig.db");
            if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppRepository(dbPath);

        }

        [TestMethod]
        public async Task GetFsDashboardConfigTest()
        {
            Dictionary<string,string> config = _webAppRepo.GetFsDashboardConfig();
            foreach (var keylist in config)
            {
                Console.WriteLine(keylist.Key + ":" + keylist.Value);
            }
            Console.WriteLine("CachePath: " + config["CachePath"]);

        }

        [TestMethod()]
        public void WebAppRepositoryInitTest()
        {
            var config = _webAppRepo.GetAllRepositoryConfigs();
            Console.WriteLine(config.ToJson());
            
        }

        [TestMethod()]
        public void SaveWebAppRepositoryConfigTest()
        {
            var config = _webAppRepo.GetRepositoryConfig();
            config.DbCacheMinute ++;
            var saved = _webAppRepo.SaveWebAppRepositoryConfig(config);
            Assert.AreEqual(true, saved.Status, saved.Message);
            Console.WriteLine(_webAppRepo.GetRepositoryConfig().ToJsonNullIgnore());

        }



        [TestMethod()]
        public void SaveNagiosConfigurationTest()
        {
            var nagiosConnector = new NagiosConnectorConfiguration();
            nagiosConnector.Database = "nagios";
            nagiosConnector.Server = "localhost";
            var saved = _webAppRepo.SaveNagiosConfiguration(
                new NagiosConnectorConfiguration
                    {
                        Database = "nagios",
                        Server = "localhost",
                        Port = 3306,
                        UserName = "nagios",
                        Password = "nagios"
                    });

            Assert.AreEqual(true, saved.Status, saved.Message);
            
            Console.WriteLine(_webAppRepo.GetAllNagiosConfigs().ToJson());

            Console.WriteLine("=============================");
            //nagiosConnector.Database = "nagios";
            //nagiosConnector.Server = "127.0.0.1";
            //_webAppRepo.SaveNagiosConfiguration(new NagiosConnectorConfiguration
            //                                        {
            //                                            Database="nagios",
            //                                            Server = "127.0.0.1"
            //                                        });
            //Assert.AreEqual(true, saved.Status, saved.Message);

            //Console.WriteLine(_webAppRepo.GetAllNagiosConfigs().ToJson());
        }

        [TestMethod()]
        public void DeleteNagiosConfigurationTest()
        {
            var lastConfig = _webAppRepo.GetAllNagiosConfigs().Last();
            OperationStatus saved = _webAppRepo.DeleteNagiosConfig(lastConfig);
            Assert.AreEqual(true, saved.Status, saved.Message);
            Console.WriteLine(_webAppRepo.GetAllNagiosConfigs().ToJson());

        }

        [TestMethod()]
        public void GetAllNagiosConfigsTest()
        {
            var nagiosConfigs =  _webAppRepo.GetAllNagiosConfigs();

            Assert.AreNotEqual(0, nagiosConfigs.Count);

            Console.WriteLine(nagiosConfigs.ToJson());

        }

        [TestMethod()]
        public void GetNagiosConfigTest()
        {
            var nagiosConfig = _webAppRepo.GetNagiosConfig(5);
            Assert.AreNotEqual(null, nagiosConfig);
            Console.WriteLine(nagiosConfig.ToJson());
        }

        [TestMethod()]
        public void GetNagiosConfigConnectionTest()
        {
            var nagiosConfig = _webAppRepo.GetNagiosConfigConnectionState(5);
            Assert.AreNotEqual(false, nagiosConfig.Status, nagiosConfig.ToJson());
            Console.WriteLine(nagiosConfig.ToJson());
        }

    }
}

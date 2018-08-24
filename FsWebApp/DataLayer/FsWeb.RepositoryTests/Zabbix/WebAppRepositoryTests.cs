using System;
using System.Text;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.IO;
using Foreshow.Helper;
using FsWeb.Models;
using FsWeb.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.RepositoryTests.Zabbix
{
    /// <summary>
    /// Summary description for WebAppRepositoryTests
    /// </summary>
    [TestClass]
    public class WebAppRepositoryTests
    {
        private static IWebAppRepository _webappRepo;
        public WebAppRepositoryTests()
        {
            var dbPath = Path.Combine("App_Data", "zabbixConfig.db");
            //if(File.Exists(dbPath)) File.Delete(dbPath);
            _webappRepo = new WebAppRepository(dbPath);
        }
        

        [TestMethod]
        public void SaveZabbixConnectorConfigTest()
        {
            var config = new ZabbixConnectorConfiguration
            {
                MysqlDatabase = "zabbixTest",
                MysqlPassword = "zabbix",
                MysqlUsername = "zabbix",
                MysqlServer = "zabbixServer"
                ,Active = true
            };

            var saveZabbix = _webappRepo.SaveZabbixConnectorConfig(config);

            Assert.AreEqual(true,saveZabbix.Status,saveZabbix.Message);
            Console.WriteLine($"{saveZabbix.ToJsonNullIgnore()}");


        }
        [TestMethod]
        public void GetAllZabbixConnectorConfigurationsTest()
        {
            var allZabbix = _webappRepo.GetAllZabbixConnectorConfigurations();

            Assert.AreNotEqual(0, allZabbix.Count);

            foreach (var zabbixConnectorConfiguration in allZabbix)
            {
                Console.WriteLine(zabbixConnectorConfiguration.ToJsonNullIgnore());
            }
        }

        [TestMethod]
        public void DeleteZabbixConfigTest()
        {
            var allZabbix = _webappRepo.GetAllZabbixConnectorConfigurations();

            var del = _webappRepo.DeleteZabbixConfig(allZabbix[0]);
            
            Assert.AreEqual(true,del.Status);
            Console.WriteLine(del.ToJsonNullIgnore());

        }

        [TestMethod]
        public void UpdateZabbixConfigTest()
        {
            var allZabbix = _webappRepo.GetAllZabbixConnectorConfigurations();
            var thisZabbix = allZabbix[0];
            Console.WriteLine("before");
            Console.WriteLine(thisZabbix.ToJsonNullIgnore());

            thisZabbix.Active = !thisZabbix.Active;

            var update = _webappRepo.SaveZabbixConnectorConfig(thisZabbix);

                Assert.AreEqual(true,update.Status);

            Console.WriteLine("After");
            Console.WriteLine(_webappRepo.GetAllZabbixConnectorConfigurations()[0].ToJsonNullIgnore());
        }
    }
}

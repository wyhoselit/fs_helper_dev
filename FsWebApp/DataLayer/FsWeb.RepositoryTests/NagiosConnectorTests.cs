using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.RepositoryTests
{
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;
    using FsWeb.Repository;
    using FsWeb.Repository.Nagios.Helpers;

    [TestClass]
    public class NagiosConnectorTests
    {
        private static IWebAppRepository _webAppRepo;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppConfig.db");
            //if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppRepository(dbPath);

        }

        [TestMethod()]
        public async Task SaveNagiosConfigurationTest()
        {
            //var nagiosConnector = new NagiosConnectorConfiguration();
            //nagiosConnector.MysqlDatabase = "nagios";
            //nagiosConnector.MysqlServer = "localhost";
            var saved = _webAppRepo.SaveNagiosConfiguration(
                new NagiosConnectorConfigView()
                {
                    MysqlDatabase = "nagios",
                    MysqlServer = "localhost",
                    MysqlPort = 3306,
                    MysqlUsername = "nagios",
                    MysqlPassword = "nagios"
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
        public async Task UpdateNagiosConfigurationTest()
        {
            var data = _webAppRepo.GetAllNagiosConfigs().FirstOrDefault();
            Console.WriteLine(data.ToJsonNullIgnore());

            data.Active = !data.Active;
            var dataView =
                NagiosAutoMapperConfig.Mapper.Map<NagiosConnectorConfiguration, NagiosConnectorConfigView>(data);

            var update = _webAppRepo.SaveNagiosConfiguration(dataView);
            Assert.AreEqual(true, update.Status, update.Message);

            Console.WriteLine(_webAppRepo.GetAllNagiosConfigs().ToJson());

            Console.WriteLine("=============================");
           
        }

        [TestMethod()]
        public async Task DeleteNagiosConfigurationTest()
        {
            var lastConfig = _webAppRepo.GetAllNagiosConfigs().Last();
            var lastConfigView =
                NagiosAutoMapperConfig.Mapper.Map<NagiosConnectorConfiguration, NagiosConnectorConfigView>(lastConfig);

            OperationStatus saved = _webAppRepo.DeleteNagiosConfig(lastConfigView);
            Assert.AreEqual(true, saved.Status, saved.Message);
            Console.WriteLine(_webAppRepo.GetAllNagiosConfigs().ToJson());

        }

        [TestMethod()]
        public async Task  GetAllNagiosConfigsTest()
        {
            var nagiosConfigs = _webAppRepo.GetAllNagiosConfigs();

            Assert.AreNotEqual(0, nagiosConfigs.Count);

            Console.WriteLine(nagiosConfigs.ToJson());

        }

        [TestMethod()]
        public async Task GetNagiosConfigTest()
        {
            var nagiosConfig = _webAppRepo.GetNagiosConfig(1);
            Assert.AreNotEqual(null, nagiosConfig);
            Console.WriteLine(nagiosConfig.ToJson());
        }

        [TestMethod()]
        public async Task GetNagiosConfigConnectionTest()
        {
            var nagiosConfig = _webAppRepo.GetNagiosConfigConnectionState(1);
            Assert.AreNotEqual(false, nagiosConfig.Status, nagiosConfig.ToJson());
            Console.WriteLine(nagiosConfig.ToJson());
        }

    }
}

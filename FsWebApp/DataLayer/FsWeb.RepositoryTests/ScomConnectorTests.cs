using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.RepositoryTests
{
    using System.IO;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Models;
    using FsWeb.Repository;

    [TestClass]
    public class ScomConnectorTests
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
        public void SaveNagiosConfigurationTest()
        {
            var scomConnector = new ScomConnectorConfiguration();
            scomConnector.ScomDbDataSource = ".";
            scomConnector.ScomDbDatabase = "OperationManager";

            OperationStatus saved = _webAppRepo.SaveScomConnectorConfig(scomConnector);

            //Assert.AreEqual(true, saved.Status, saved.Message);

            //Console.WriteLine(_webAppRepo.GetAllNagiosConfigs().ToJson());

            //Console.WriteLine("=============================");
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
    }
}

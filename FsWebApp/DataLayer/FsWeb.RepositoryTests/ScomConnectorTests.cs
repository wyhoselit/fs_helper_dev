namespace FsWeb.RepositoryTests
{
    #region

    using System;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;
    using FsWeb.Repository;
    using FsWeb.Repository.Scom.Helpers;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using Nancy.Testing;

    #endregion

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

        [TestMethod]
        public async Task SaveAddScomConfigurationTest()
        {
            var scomConnectorView = new ScomConnectorConfigView();
            scomConnectorView.ScomDbDataSource = ".";
            scomConnectorView.ScomDbDatabase = "OperationManager";
            scomConnectorView.ScomDbIntegratedSerurity = true;

            OperationStatus saved = _webAppRepo.SaveScomConnectorConfig(scomConnectorView);

            Assert.AreEqual(true, saved.Status, saved.Message);

            Console.WriteLine("return Data: ".Add(saved.Data.ToJsonNullIgnore()));
        }

        [TestMethod]
        public async Task GetAllScomConfigurationTest()
        {
            var scomConnector = _webAppRepo.GetAllScomConnectorConfigurations();
            Assert.AreNotEqual(0, scomConnector.Count, scomConnector.ToJsonNullIgnore());
            Console.WriteLine(scomConnector.ToJsonNullIgnore());
        }

        [TestMethod]
        public async Task SaveUpdateTaskScomConfigurationTest()
        {
            var scomConnector = _webAppRepo.GetAllScomConnectorConfigurations().FirstOrDefault();
            Console.WriteLine(scomConnector.ToJsonNullIgnore());

            var scomConnectorView =
                ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfiguration, ScomConnectorConfigView>(scomConnector);
            scomConnectorView.Active = !scomConnectorView.Active;

            OperationStatus saved = _webAppRepo.SaveScomConnectorConfig(scomConnectorView);

            Assert.AreEqual(true, saved.Status, saved.Message);

            Console.WriteLine("return Data: ".Add(saved.Data.ToJsonNullIgnore()));
        }

        [TestMethod]
        public async Task GetScomConnectorConfigTest()
        {
            var configId = 1;

            var scomConfigView = _webAppRepo.GetScomConnectorConfig(configId);

            Assert.AreNotEqual(null, scomConfigView);
            Console.WriteLine(scomConfigView.ToJson());
        }

        [TestMethod]
        public async Task DeleteScomConnectorTest()
        {
            var scomConnectorView = new ScomConnectorConfigView
                                        {
                                            ScomDbDataSource = "TestForDelete",
                                            ScomDbDatabase = "operationManage"

                                        };
            
            OperationStatus saved = _webAppRepo.SaveScomConnectorConfig(scomConnectorView);

            Assert.AreEqual(true, saved.Status, saved.Message);
            var addScomView = saved.Data as ScomConnectorConfigView;
            var deleted = _webAppRepo.DeleteScomConfig(addScomView);
            Assert.AreEqual(true,deleted.Status);

            Console.WriteLine(_webAppRepo.GetAllScomConnectorConfigurations().ToJsonNullIgnore());
        }
    }
}
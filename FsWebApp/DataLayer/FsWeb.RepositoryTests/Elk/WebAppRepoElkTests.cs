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
    public class WebAppRepoElkTests
    {
        private static IWebAppRepository _webAppRepo;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppConfigElk.db");
            //if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppRepository(dbPath);
        }


        [TestMethod()]
        public void SaveElkConfigurationTest()
        {
            var elkConfig = new ElkConfiguration();
            var saved = _webAppRepo.SaveElkConfiguration(elkConfig);
            Assert.AreEqual(true,saved.Status, saved.Message);

            Console.WriteLine($"return Data: {saved.Data.ToJson()}");
        }
        
        [TestMethod]
        public void GetAllScomConfigurationTest()
        {
            var scomConnector = _webAppRepo.GetAllScomConnectorConfigurations();
            Assert.AreNotEqual(0, scomConnector.Count, scomConnector.ToJsonNullIgnore());
            Console.WriteLine(scomConnector.ToJsonNullIgnore());
        }

        [TestMethod]
        public void SaveUpdateTaskScomConfigurationTest()
        {
            var scomConnector = _webAppRepo.GetAllScomConnectorConfigurations().FirstOrDefault();
            Console.WriteLine(scomConnector.ToJsonNullIgnore());


            scomConnector.Active = !scomConnector.Active;

            OperationStatus saved = _webAppRepo.SaveScomConnectorConfig(scomConnector);

            Assert.AreEqual(true, saved.Status, saved.Message);

            Console.WriteLine("return Data: ".Add(saved.Data.ToJsonNullIgnore()));
        }

        [TestMethod]
        public void GetScomConnectorConfigTest()
        {
            var configId = 1;

            var scomConfigView = _webAppRepo.GetScomConnectorConfig(configId);

            Assert.AreNotEqual(null, scomConfigView);
            Console.WriteLine(scomConfigView.ToJson());
        }

        [TestMethod]
        public void DeleteScomConnectorTest()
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
namespace FsWeb.WebAppTests
{
    #region

    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;
    using FsWeb.Repository;
    using FsWeb.WebApp.Modules.Modules.Api;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using Nancy;
    using Nancy.Testing;

    #endregion

    [TestClass]
    public class ScomConfigTests
    {
        private static IWebAppRepository _webAppRepo;

        private Browser _browser;

        private string _baseUrl;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppConfig.db");
            //if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo= new WebAppRepository(dbPath);
            var bootStrapper = new ConfigurableBootstrapper(
                w =>
                    {
                        w.Module<ScomModule>();
                        w.Dependencies(_webAppRepo);
                    }
                );
            _browser = new Browser(bootStrapper);
            _baseUrl = "/api/config/scom";
        }

        [TestMethod]
        public async Task GetAllScomConfigurationTest()
        {
            var response = _browser.Get(_baseUrl);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            //Console.WriteLine(response.Body.AsString());

            var data = response.Body.DeserializeJson<List<ScomConnectorConfiguration>>();
            Console.WriteLine(data.ToJsonNullIgnore());
        }

        [TestMethod]
        public async Task AddScomConfigurationTest()
        {
            var scomConfig = new ScomConnectorConfigView
                                 {
                                     Active = true,
                                     CacheDatabaseMinute = 3,
                                     ScomDbDataSource = ".",
                                     ScomDbDatabase = "OperationsManagerTrend",
                                     ScomDbIntegratedSerurity = false,
                                     ScomDbUsername = "dashboard",
                                     ScomDbPassword = "dashboard"
                                 };
            var added = _browser.Post(
                _baseUrl,
                with =>
                    {
                        with.JsonBody(scomConfig);
                    });
            var addedStatus = added.Body.AsString().FromJson<OperationStatus>();
            Assert.AreEqual(HttpStatusCode.OK, added.StatusCode,addedStatus.Message);

            var addedConfig = addedStatus.Data.ToJsonNullIgnore().FromJson<ScomConnectorConfigView>();
            Console.WriteLine(addedConfig.ToJson());
        }

        [TestMethod]
        public async Task GetConfigurationByIdTest()
        {

            var response = _browser.Get(_baseUrl);
            var data = response.Body.DeserializeJson<List<ScomConnectorConfiguration>>();
            Console.WriteLine(data.ToJsonNullIgnore());
            if (data.Any())
            {
                var lastConfig = data.Last();
                Console.WriteLine("Get Last Config");
                Console.WriteLine(lastConfig.ToJsonNullIgnore());


                var getId = _browser.Get(_baseUrl + "/" + lastConfig.Id);
                Console.WriteLine(_baseUrl + "/" + lastConfig.Id);
                Assert.AreEqual(HttpStatusCode.OK, getId.StatusCode);

                Console.WriteLine("Getid Return" + getId.Body.AsString());

                var getData = getId.Body.DeserializeJson<ScomConnectorConfiguration>();
                Console.WriteLine(getData.ToJsonNullIgnore());

                Assert.AreEqual(lastConfig.Id, getData.Id, lastConfig.ToJsonNullIgnore());
                Console.WriteLine(lastConfig.ToJsonNullIgnore());
            }


        }

        [TestMethod]
        public async Task DeleteScomConfigurationTest()
        {
            var response = _browser.Get(_baseUrl);
            var data = response.Body.DeserializeJson<List<ScomConnectorConfiguration>>();

            if (data.Count > 1)
            {
                var lastConfig = data.Last();
                Console.WriteLine("Last Config will be delete");
                Console.WriteLine(lastConfig.ToJsonNullIgnore());

                var deleted = _browser.Delete(
                "/api/config/scom/"+lastConfig.Id);
                var deltedStatus = deleted.Body.AsString().FromJson<OperationStatus>();
                Assert.AreEqual(HttpStatusCode.OK, deleted.StatusCode, deltedStatus.Message);

                var checkdata = _browser.Get("/api/config/scom");
                var afterDeleted = checkdata.Body.DeserializeJson<List<ScomConnectorConfiguration>>();
                Console.WriteLine(afterDeleted.ToJsonNullIgnore());
            }
            
        }



    }//ScomConfigTests
}
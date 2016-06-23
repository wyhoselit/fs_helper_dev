using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsWeb.WebApp.Modules.Modules.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsWeb.Repository;
using Nancy.Testing;
using System.IO;
using Nancy;
using FsWeb.Models;
using Foreshow.Helper;
using Foreshow.Helper.Model;

namespace FsWeb.WebApp.Modules.Modules.Api.Tests
{
    [TestClass()]
    public class SitescopeModuleTests
    {
        private static IWebAppRepository _webAppRepo;

        private Browser _browser;

        private string _baseUrl;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppConfig.db");
            //if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppRepository(dbPath);
            var bootStrapper = new ConfigurableBootstrapper(
                w =>
                {
                    w.Module<SitescopeModule>();
                    w.Dependencies(_webAppRepo);
                }
                );
            _browser = new Browser(bootStrapper);
            _baseUrl = "/api/config/sitescope/";
        }

        [TestMethod]
        public async Task GetAllConfigurationTest()
        {
            var response = _browser.Get(_baseUrl);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            //Console.WriteLine(response.Body.AsString());

            var data = response.Body.DeserializeJson<List<SitescopeConnectorConfiguration>>();
            Console.WriteLine(data.ToJsonNullIgnore());
        }

        [TestMethod]
        public async Task AddScomConfigurationTest()
        {
            var config = new SitescopeConnectorConfiguration
            {
                Active = true,
                CacheDatabaseMinute = 3,
                Server = "http://hello/sitescope",
                Username = "testuser",
                Password = "testpass",
                AgeInMinute = 60,
            };
            var added = _browser.Post(
                _baseUrl,
                with =>
                {
                    with.JsonBody(config);
                });
            var addedStatus = added.Body.AsString().FromJson<OperationStatus>();
            Assert.AreEqual(HttpStatusCode.OK, added.StatusCode, addedStatus.Message);

            var addedConfig = addedStatus.Data.ToJsonNullIgnore().FromJson<SitescopeConnectorConfiguration>();
            Console.WriteLine(addedConfig.ToJson());
        }

        [TestMethod]
        public async Task GetConfigurationByIdTest()
        {

            var response = _browser.Get(_baseUrl);
            var data = response.Body.DeserializeJson<List<SitescopeConnectorConfiguration>>();
            Console.WriteLine(data.ToJsonNullIgnore());
            if (data.Any())
            {
                var lastConfig = data.Last();
                Console.WriteLine("Get Last Config");
                Console.WriteLine(lastConfig.ToJsonNullIgnore());


                var getId = _browser.Get(_baseUrl  + lastConfig.Id);
                Console.WriteLine(_baseUrl + lastConfig.Id);
                Assert.AreEqual(HttpStatusCode.OK, getId.StatusCode);

                Console.WriteLine("Getid Return" + getId.Body.AsString());

                var getData = getId.Body.DeserializeJson<SitescopeConnectorConfiguration>();
                Console.WriteLine(getData.ToJsonNullIgnore());

                Assert.AreEqual(lastConfig.Id, getData.Id, lastConfig.ToJsonNullIgnore());
                Console.WriteLine(lastConfig.ToJsonNullIgnore());
            }


        }

        [TestMethod]
        public async Task DeleteConfigurationTest()
        {
            var response = _browser.Get(_baseUrl);
            var data = response.Body.DeserializeJson<List<SitescopeConnectorConfiguration>>();

            if (data.Count > 1)
            {
                var lastConfig = data.Last();
                Console.WriteLine("Last Config will be delete");
                Console.WriteLine(lastConfig.ToJsonNullIgnore());

                var deleted = _browser.Delete(
                _baseUrl + lastConfig.Id);
                var deltedStatus = deleted.Body.AsString().FromJson<OperationStatus>();
                Assert.AreEqual(HttpStatusCode.OK, deleted.StatusCode, deltedStatus.Message);

                var checkdata = _browser.Get(_baseUrl);
                var afterDeleted = checkdata.Body.DeserializeJson<List<SitescopeConnectorConfiguration>>();
                Console.WriteLine(afterDeleted.ToJsonNullIgnore());
            }

        }

    }
}
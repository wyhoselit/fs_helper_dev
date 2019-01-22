using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsWeb.WebApp.Modules.Nagios.Modules;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;
using FsWeb.Repository;
using Nancy;
using Nancy.Testing;

namespace FsWeb.WebApp.Modules.Nagios.Modules.Tests
{
    [TestClass()]
    public class NagiosModuleTests
    {

        [TestClass]
        public class NagiosConfigTests
        {
            private static IWebAppRepository _webAppRepo;

            private Browser _browser;

            [TestInitialize]
            public void TestInitSetup()
            {
                var dbPath = string.Empty;
                //var dbPath = Path.Combine("App_Data", "webAppConfig.db");
                //dbPath = @"E:\WebApp\FsWebApp\App_Data\webAppDb.db";
                dbPath = @"E:\Projects\FSHelper.Dev\FsWebApp\DataLayer\FsWeb.RepositoryTests\bin\Debug\App_Data\webAppConfig.db";
                if (File.Exists(dbPath)) File.Delete(dbPath);

                _webAppRepo = new WebAppRepository(dbPath);
                var bootStrapper = new ConfigurableBootstrapper(
                    w =>
                    {
                        w.Module<NagiosModule>();
                        w.Dependencies<IWebAppRepository>(_webAppRepo);
                    }
                );
                _browser = new Browser(bootStrapper);
            }

            [TestMethod]
            public void GetAllNagiosConfigurationTest()
            {

                var response = _browser.Get("/api/config/nagios");
                Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
                Console.WriteLine(response.Body.AsString());
                var data = response.Body.DeserializeJson<List<NagiosConnectorConfiguration>>();
                Console.WriteLine(data.ToJson());
            }

            [TestMethod]
            public void CheckNagiosConfigurationTest()
            {
                var nagiosConfig = new NagiosConnectorConfiguration
                {
                    Active = true,
                    CacheDatabaseMinute = 3,
                    MysqlDatabase = "nagios",
                    MysqlServer = "127.0.0.1",
                    MysqlPort = 3306,
                    MysqlUsername = "nagios",
                    MysqlPassword = "nagios"
                };
                var configtest = _browser.Get(
                    "/api/config/nagios/configtest",
                    with =>
                    {
                        with.JsonBody(nagiosConfig);
                    }
                    );
                var result = configtest.Body.AsString().FromJson<OperationStatus>();
                Console.WriteLine(result.ToJson());
            }

            [TestMethod]
            public void UpdateNagiosConfigurationTest()
            {
                var allConfig = _browser.Get("/api/config/nagios")
                                                   .Body
                                                   .DeserializeJson<List<NagiosConnectorConfiguration>>();
                var config = allConfig.First();
                config.MysqlPassword = "nagios";

                var update = _browser.Post(
                    "/api/config/nagios",
                    with =>
                    {
                        with.JsonBody(config);
                    });
                var updateStatus = update.Body.AsString().FromJson<OperationStatus>();
                Console.WriteLine(update.Body.AsString());

                Assert.AreEqual(HttpStatusCode.OK, update.StatusCode, "return code".Add(updateStatus.Message));
                var configConfig = updateStatus.Data; // .FromJson<NagiosConnectorConfiguration>();
                Console.WriteLine(configConfig.ToJson());
            }

            [TestMethod]
            public void AddNagiosConfigurationTest()
            {
                var nagiosConfig = new NagiosConnectorConfiguration
                {
                    Active = true,
                    CacheDatabaseMinute = 3,
                    MysqlDatabase = "nagios",
                    MysqlServer = "127.0.0.1",
                    MysqlPort = 3306,
                    MysqlUsername = "nagios",
                    MysqlPassword = "nagios"
                };
                var added = _browser.Post(
                    "/api/config/nagios",
                    with =>
                    {
                        with.JsonBody(nagiosConfig);
                    });
                var addedStatus = added.Body.AsString().FromJson<OperationStatus>();
                Assert.AreEqual(HttpStatusCode.OK, added.StatusCode, "return code".Add(addedStatus.Message));
                var addedConfig = added.Body.AsString().FromJson<NagiosConnectorConfiguration>();
                Console.WriteLine(addedConfig.ToJson());
            }

            [TestMethod]
            public void GetSingleNagiosConfigTest()
            {
                var allConfig = _browser.Get("/api/config/nagios")
                                                   .Body
                                                   .DeserializeJson<List<NagiosConnectorConfiguration>>();
                var response = _browser.Get("/api/config/nagios/" + allConfig.First().Id);
                Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
                Console.WriteLine(response.Body.AsString());
                var data = response.Body.DeserializeJson<NagiosConnectorConfiguration>();
                Console.WriteLine(data.ToJson());
            }
        }
    }
}
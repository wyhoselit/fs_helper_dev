using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.WebAppTests
{
    using System.IO;
    using System.Threading.Tasks;

    using CsQuery.ExtensionMethods;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Models;
    using FsWeb.Repository;
    using FsWeb.WebApp.Modules.Api;

    using Nancy;
    using Nancy.Testing;

    [TestClass]
    public class WebAppConfigTests
    {
        private static IWebAppRepository _webAppRepo;

        private Browser _browser;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppConfig.db");
            //if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppRepository(dbPath);
            var bootStrapper = new ConfigurableBootstrapper(
                w =>
                {
                    w.Module<ApiConfigurationModule>();
                    w.Dependencies<IWebAppRepository>(_webAppRepo);
                }
            );
            _browser = new Browser(bootStrapper);
        }

        [TestMethod]
        public async Task Test_Get_Configuration()
        {
            
            var response = _browser.Get("/api/config");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Console.WriteLine(response.Body.AsString());
            var data = response.Body.DeserializeJson<WebAppRepositoryConfig>();
            Console.WriteLine(data.ToJson());
        }

        [TestMethod]
        public async Task SaveWebAppRepositoryConfigTest()
        {
            var response = _browser.Get("/api/config");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            
            var config = response.Body.DeserializeJson<WebAppRepositoryConfig>();
            Console.WriteLine("=================org=================");
            Console.WriteLine(config.ToJson());
            config.DbCacheMinute ++;
            var saved = _browser.Put(
                "/api/config",
                with =>
                    {
                        with.JsonBody<WebAppRepositoryConfig>(config);
                    });

            Console.WriteLine("================Response Data=============");
            Console.WriteLine(saved.Body.AsString());
            
            
            var savedStatus = saved.Body.DeserializeJson<OperationStatus>() ;
            var savedData = savedStatus.Data.ToJson().FromJson<WebAppRepositoryConfig>() ;

            Assert.AreEqual(HttpStatusCode.OK,saved.StatusCode);
            Assert.AreEqual(savedData.DbCacheMinute,config.DbCacheMinute);
            Console.WriteLine("=================after put=================");
            Console.WriteLine(savedData.ToJson());
        }

        [TestMethod]
        public async Task SaveWebAppRepositoryConfigErrorTest()
        {

            var saved = _browser.Put(
                "/api/config",
                with =>
                {
                    with.JsonBody<object>(new
                                                              {
                                                                  DbCacheMinute = "aa",
                                                              });
                });
           
            Assert.AreEqual(HttpStatusCode.BadRequest, saved.StatusCode);

            var savedData = saved.Body.DeserializeJson<object>();

            Console.WriteLine("=================after put=================");
            Console.WriteLine(savedData.ToJson());
        }

    }
}

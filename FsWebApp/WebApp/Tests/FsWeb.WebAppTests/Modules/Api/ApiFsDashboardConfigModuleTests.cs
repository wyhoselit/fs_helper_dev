using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsWeb.WebApp.Modules.Modules.Api;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FsWeb.WebApp.Modules.Modules.Api.Tests
{
    using System.IO;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Repository;
    using FsWeb.WebApp.Modules.Api;

    using Nancy;
    using Nancy.Json;
    using Nancy.Testing;

    [TestClass()]
    public class ApiFsDashboardConfigModuleTests
    {
        private static IWebAppRepository _webAppRepo;

        private static IFsDashboardRepository _fsdbRepo;

        private Browser _browser;

        private string _baseUrl = "/api/fsdashboard";


        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = String.Empty;
            ;
            dbPath = Path.Combine("App_Data", "webAppConfig.db");
            dbPath = @"E:\WebApp\FsWebApp\App_Data\webAppDb.db";

            //if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppRepository(dbPath);

            _fsdbRepo = new FsDashboardRepository(_webAppRepo);
            var bootStrapper = new ConfigurableBootstrapper(
                w =>
                {
                    w.Module<ApiFsDashboardConfigModule>();
                    w.Dependencies(_webAppRepo);
                    w.Dependencies(_fsdbRepo);
                });
            JsonSettings.MaxJsonLength = int.MaxValue;
            _browser = new Browser(bootStrapper);
        }

        [TestMethod()]
        public void GetFsDashboardConfigTest()
        {
            var response = _browser.Get(
                _baseUrl,
                with =>
                    {
                        with.HttpRequest();
                    });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var result = response.Body.AsString().FromJson<Dictionary<string, string>>();
            Console.WriteLine(result.ToJsonNullIgnore());
        }

        [TestMethod()]
        public void SaveFsDashboardConfigTest()
        {
            var response = _browser.Get(
                _baseUrl,
                with =>
                {
                    with.HttpRequest();
                });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            
            Console.WriteLine(response.Body.AsString());

            var resultDic = response.Body.AsString().FromJson<Dictionary<string, string>>();
            
            var config = new Dictionary<string,string>(resultDic,StringComparer.OrdinalIgnoreCase);

            config["RepoCacheMinute"] = (config["RepoCacheMinute"].ToInt32()+1).ToString();


            var saved = _browser.Post(
                _baseUrl,
                with =>
                    {
                        with.JsonBody(config);
                    });
            var updateStatus = saved.Body.AsString().FromJson<OperationStatus>();

            Assert.AreEqual(true, updateStatus.Status, updateStatus.Message);

            Console.WriteLine(updateStatus.Data.ToJsonNullIgnore());
        }


    }
}

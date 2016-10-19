namespace FsWeb.WebAppTests.Modules.Api
{
    namespace FsWeb.WebApp.Modules.Api.Tests
    {
        #region

        using System;
        using System.Collections.Generic;
        using System.IO;
        using System.Threading.Tasks;

        using Foreshow.Helper;

        using FsDashboard.Model.ViewModel;

        using global::FsWeb.Repository;
        using global::FsWeb.WebApp.Modules.Api;

        using Microsoft.VisualStudio.TestTools.UnitTesting;

        using Nancy;
        using Nancy.Json;
        using Nancy.Testing;

        #endregion

        [TestClass]
        public class ApiHealthStateModuleTests
        {
            private static IWebAppRepository _webAppRepo;

            private static IFsDashboardRepository _fsdbRepo;

            private Browser _browser;

            private string _baseUrl = "/api/healthstate";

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
                            w.Module<ApiHealthStateModule>();
                            w.Dependencies(_webAppRepo);
                            w.Dependencies(_fsdbRepo);
                        });
                JsonSettings.MaxJsonLength = int.MaxValue;
                _browser = new Browser(bootStrapper);
            }



            [TestMethod]
            public async Task GetHealthStateListTest()
            {
                var response = _browser.Get(_baseUrl, with =>
                {
                    with.HttpRequest();
                    //with.Query("sort", "-value,-modificationTime");
                    //with.Query("pagesize", "100");
                    //with.Query("page","2");
                });
                Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
                Console.WriteLine(response.Headers.ToJsonNullIgnore());


                var dataViews = response
                                            .Body
                                            .AsString()
                                            .FromJson<List<FsHealthStateView>>();
                //Assert.AreEqual(true, opStatus.Status, opStatus.Message);
                //Console.WriteLine(response.Body.AsString());
                Console.WriteLine(dataViews.ToJsonNullIgnore());

            }

            [TestMethod]
            public async Task GetPropListTest()
            {
                var response = _browser.Get(
                    _baseUrl + "/field/Host",
                    with =>
                        {
                            with.HttpRequest();
                            with.Query("sort", "-value,-modificationTime");
                            with.Query("pagesize", "100");
                        });
                Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

                var dataItem = response.Body.AsString().FromJson<List<string>>();
                //Assert.AreEqual(true, opStatus.Status, opStatus.Message);
                //Console.WriteLine(response.Body.AsString());
                Console.WriteLine(dataItem.ToJsonNullIgnore());
            }

            [TestMethod]
            public async Task GetPropListSearchTest()
            {
                var response = _browser.Get(
                    _baseUrl + "/field/ObjectName/Network",
                    with =>
                        {
                            with.HttpRequest();
                            with.Query("sort", "-value,-modificationTime");
                            with.Query("pagesize", "100");
                        });
                Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

                var dataItem = response.Body.AsString().FromJson<List<string>>();
                //Assert.AreEqual(true, opStatus.Status, opStatus.Message);
                //Console.WriteLine(response.Body.AsString());
                Console.WriteLine(dataItem.ToJsonNullIgnore());
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsWeb.WebApp.Modules.Api;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FsWeb.WebApp.Modules.Api.Tests
{
    using System.IO;

    using Foreshow.Helper;

    using FsDashboard.Model.ViewModel;

    using FsWeb.Repository;

    using Nancy;
    using Nancy.Testing;

    [TestClass()]
    public class ApiPerformanceModuleTests
    {

        private static IWebAppRepository _webAppRepo;

        private static IFsDashboardRepository _fsdbRepo;

        private Browser _browser;

        private string _baseUrl = "/api/performance";
        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = String.Empty;
            ; dbPath = Path.Combine("App_Data", "webAppConfig.db");
            dbPath = @"E:\WebApp\FsWebApp\App_Data\webAppDb.db";


            //if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppRepository(dbPath);

            _fsdbRepo = new FsDashboardRepository(_webAppRepo);
            var bootStrapper = new ConfigurableBootstrapper(
                w =>
                {
                    w.Module<ApiPerformanceModule>();
                    w.Dependencies(_webAppRepo);
                    w.Dependencies(_fsdbRepo);

                }
                );
            Nancy.Json.JsonSettings.MaxJsonLength = int.MaxValue;
            _browser = new Browser(bootStrapper);
        }

        [TestMethod]
        public async Task GetPropertyTest()
        {
            var response = _browser.Get(
                _baseUrl+"/Property",
                with =>
                    {
                        with.HttpRequest();
                    });
            Console.WriteLine(response.Body.AsString());

        }


        [TestMethod]
        public async Task GetPerformanceListTest()
        {
            var response = _browser.Get(_baseUrl , with =>
            {
                with.HttpRequest();
                //with.Query("sort", "-value,-modificationTime");
                //with.Query("pagesize", "100");
                //with.Query("page","2");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Console.WriteLine(response.Headers.ToJsonNullIgnore());


            var perfViews = response
                                        .Body
                                        .AsString()
                                        .FromJson<List<FsPerformanceView>>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);
            //Console.WriteLine(response.Body.AsString());
            Console.WriteLine(perfViews.ToJsonNullIgnore());

        }

        [TestMethod]
        public async Task GetPerformanceListFilterTest()
        {
            var response = _browser.Get(_baseUrl, with =>
            {
                with.HttpRequest();
                //with.Query("sort", "-value,-modificationTime");
                //with.Query("pagesize", "100");
                //with.Query("page","2");
                with.Query("group", "{vm}");
                with.Query("monitorName","cpu");
                with.Query("unit","%");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Console.WriteLine(response.Headers.ToJsonNullIgnore());


            var perfViews = response
                                        .Body
                                        .AsString()
                                        .FromJson<List<FsPerformanceView>>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);
            //Console.WriteLine(response.Body.AsString());
            Console.WriteLine(perfViews.ToJsonNullIgnore());

        }


        [TestMethod]
        public async Task GetPerformanceListFilterNotFoundTest()
        {
            var response = _browser.Get(_baseUrl, with =>
            {
                with.HttpRequest();
                //with.Query("sort", "-value,-modificationTime");
                //with.Query("pagesize", "100");
                //with.Query("page","2");
                with.Query("group", "nothgings");
            });
            Assert.AreEqual(HttpStatusCode.NoContent, response.StatusCode);
            //Console.WriteLine(response.Headers.ToJsonNullIgnore());


            var perfViews = response
                                        .Body
                                        .AsString()
                                        .FromJson<List<FsPerformanceView>>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);
            //Console.WriteLine(response.Body.AsString());
            Console.WriteLine(perfViews.ToJsonNullIgnore());

        }


        [TestMethod]
        public async Task GetPerformanceListSearchFilterTest()
        {
            var response = _browser.Get(_baseUrl, with =>
            {
                with.HttpRequest();
                //with.Query("sort", "-value,-modificationTime");
                //with.Query("pagesize", "100");
                //with.Query("page","2");
                with.Query("search", "{vm}");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Console.WriteLine(response.Headers.ToJsonNullIgnore());


            var perfViews = response
                                        .Body
                                        .AsString()
                                        .FromJson<List<FsPerformanceView>>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);
            //Console.WriteLine(response.Body.AsString());
            Console.WriteLine(perfViews.ToJsonNullIgnore());

        }

        [TestMethod]
        public async Task GetPerformanceListSearchNotFilterTest()
        {
            var response = _browser.Get(_baseUrl, with =>
            {
                with.HttpRequest();
                //with.Query("sort", "-value,-modificationTime");
                //with.Query("pagesize", "100");
                //with.Query("page","2");
                with.Query("group", "!{vm}");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Console.WriteLine(response.Headers.ToJsonNullIgnore());


            var perfViews = response
                                        .Body
                                        .AsString()
                                        .FromJson<List<FsPerformanceView>>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);
            //Console.WriteLine(response.Body.AsString());
            Console.WriteLine(perfViews.ToJsonNullIgnore());

        }

        [TestMethod]
        public async Task GetPerformanceListReplaceTest()
        {
            var response = _browser.Get(_baseUrl, with =>
            {
                with.HttpRequest();
                //with.Query("sort", "-value,-modificationTime");
                //with.Query("pagesize", "100");
                //with.Query("page","2");
                with.Query("replace", @"(.*)\.SCOMLAB\.local||$1");
                with.Query("replace", @"Microsoft.Windows.OperatingSystem");

            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Console.WriteLine(response.Headers.ToJsonNullIgnore());


            var perfViews = response
                                        .Body
                                        .AsString()
                                        .FromJson<List<FsPerformanceView>>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);
            //Console.WriteLine(response.Body.AsString());
            Console.WriteLine(perfViews.ToJsonNullIgnore());

        }


        [TestMethod]
        public async Task GetPropListTest()
        {
            var response = _browser.Get( _baseUrl + "/field/ObjectName", with =>
            {
                with.HttpRequest();
                with.Query("sort", "-value,-modificationTime");
                with.Query("pagesize", "100");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response
                                        .Body
                                        .AsString()
                                        .FromJson<List<string>>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);
            //Console.WriteLine(response.Body.AsString());
            Console.WriteLine(dataItem.ToJsonNullIgnore());

        }

        [TestMethod]
        public async Task GetPropListSearchTest()
        {
            var response = _browser.Get(_baseUrl + "/field/ObjectName/Network", with =>
            {
                with.HttpRequest();
                with.Query("sort", "-value,-modificationTime");
                with.Query("pagesize", "100");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response
                                        .Body
                                        .AsString()
                                        .FromJson<List<string>>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);
            //Console.WriteLine(response.Body.AsString());
            Console.WriteLine(dataItem.ToJsonNullIgnore());
        }

        [TestMethod]
        public async Task GetPropGroupListTest()
        {
            var response = _browser.Get(_baseUrl + "/field/group", with =>
            {
                with.HttpRequest();
                with.Query("sort", "-value,-modificationTime");
                with.Query("pagesize", "100");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, response.Body.AsString());

            var dataItem = response
                                        .Body
                                        .AsString()
                                        .FromJson<List<string>>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);
            //Console.WriteLine(response.Body.AsString());
            Console.WriteLine(dataItem.ToJsonNullIgnore());
        }

        [TestMethod]
        public async Task GetPropGroupListSearchTest()
        {
            var response = _browser.Get(_baseUrl + "/field/group/sql", with =>
            {
                with.HttpRequest();
                with.Query("sort", "-value,-modificationTime");
                with.Query("pagesize", "100");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, response.Body.AsString());

            var dataItem = response
                                        .Body
                                        .AsString()
                                        .FromJson<List<string>>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);
            //Console.WriteLine(response.Body.AsString());
            Console.WriteLine(dataItem.ToJsonNullIgnore());
        }
        [TestMethod]
        public async Task GetUrlTest()
        {
            var response = _browser.Get(_baseUrl+ "/urlTest" , with =>
            {
                with.HttpRequest();
                with.Query("sort", "-value,-modificationTime");
                with.Query("pagesize", "100");
            });

            Console.WriteLine(response.Body.AsString());
           
        }
        }
        
}

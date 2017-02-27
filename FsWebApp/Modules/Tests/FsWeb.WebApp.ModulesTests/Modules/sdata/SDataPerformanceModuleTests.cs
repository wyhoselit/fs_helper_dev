using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;
using FsWeb.WebApp.Modules;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nancy;
using Nancy.Json;
using Nancy.Testing;

namespace FsWeb.WebAppTests
{
    #region

    

    #endregion

    [TestClass]
    public class SDataPerformanceModuleTests
    {
        private static IWebAppRepository _webAppRepo;
        private static IFsDashboardRepository _fsdbRepo;
        private Browser _browser;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = string.Empty;
            ;
            dbPath = Path.Combine("App_Data", "webAppConfig.db");
            dbPath = @"E:\WebApp\FsWebApp\App_Data\webAppDb.db";


            //if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppRepository(dbPath);

            _fsdbRepo = new FsDashboardRepository(_webAppRepo);
            var bootStrapper = new ConfigurableBootstrapper(
                w =>
                {
                    w.Module<SDataPerformanceModule>();
                    w.Dependencies(_webAppRepo);
                    w.Dependencies(_fsdbRepo);
                }
                );
            JsonSettings.MaxJsonLength = int.MaxValue;
            _browser = new Browser(bootStrapper);
        }

        [TestMethod]
        public void GettopNPerfViewTest()
        {
            var response = _browser.Get("/sdata/performance/topNPerfView");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            //
            Console.WriteLine(response.Body.AsString());


            var dataItem = response.Body.AsString().FromJson<StatusDataItem>();

            var data = dataItem.Value.ToString();
            var dataDic = data.FromJson<string[,]>();

            Console.WriteLine(dataDic.ToJson());
        }

        [TestMethod]
        public void GettopNPerfAnalysisViewTest()
        {
            var response = _browser.Get("/sdata/performance/topNPerfAnalysisView");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            //
            //Console.WriteLine(response.Body.AsString());


            var dataItem = response.Body.AsString().FromJson<StatusDataItem>();

            var data = dataItem.Value.ToString().FromJson<TopNPerfAnalysisView>();

            Console.WriteLine(data.TotalCount);
            //foreach (var perfView in data.PerformanceView.Take(10))
            //{

            //    Console.WriteLine(perfView.ToJsonNullIgnore());
            //}

            Console.WriteLine(data.TopNArray.ToJson());
        }

        [TestMethod]
        public void GettopNPerfAnalysisViewTestRequestBindTest()
        {
            var response = _browser.Get("/sdata/performance/topNPerfAnalysisView", with =>
            {
                with.HttpRequest();
                with.Query("sort", "-value,-modificationTime");
                with.Query("pagesize", "100");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response
                .Body
                .AsString()
                .FromJson<StatusDataItem>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);

            var data = dataItem.Value.ToString().FromJson<TopNPerfAnalysisView>();

            Console.WriteLine(data.TotalCount);
            foreach (var perfView in data.PerformanceView.Take(10))
            {
                Console.WriteLine(perfView.ToJsonNullIgnore());
            }
        }

        [TestMethod]
        public void GettopNPerfAnalysisViewFilterTestRequestBindTest()
        {
            var response = _browser.Get("/sdata/performance/topNPerfAnalysisView", with =>
            {
                with.HttpRequest();
                with.Query("sort", "-value,-modificationTime");
                with.Query("pagesize", "100");
                with.Query("sourceConnector", "netiq");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response
                .Body
                .AsString()
                .FromJson<StatusDataItem>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);

            var data = dataItem.Value.ToString().FromJson<TopNPerfAnalysisView>();

            Console.WriteLine(data.TotalCount);
            foreach (var perfView in data.PerformanceView.Take(10))
            {
                Console.WriteLine(perfView.ToJsonNullIgnore());
            }
        }

        [TestMethod]
        public void GettopNPerfAnalysisViewFilterNullTestRequestBindTest()
        {
            var response = _browser.Get("/sdata/performance/topNPerfAnalysisView", with =>
            {
                with.HttpRequest();
                with.Query("sort", "-value,-modificationTime");
                with.Query("pagesize", "100");
                with.Query("sourceConnector", "dddd");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response
                .Body
                .AsString()
                .FromJson<StatusDataItem>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);

            var data = dataItem.Value.ToString().FromJson<TopNPerfAnalysisView>();

            Console.WriteLine(data.TotalCount);
            foreach (var perfView in data.PerformanceView.Take(10))
            {
                Console.WriteLine(perfView.ToJsonNullIgnore());
            }
        }

        [TestMethod]
        public void GettopNPerfAnalysisViewGetPropTestRequestBindTest()
        {
            var response = _browser.Get("/sdata/performance/topNPerfAnalysisView/Title", with =>
            {
                with.HttpRequest();
                with.Query("title", "This is title.");
                with.Query("sort", "-value,-modificationTime");
                with.Query("pagesize", "100");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response
                .Body
                .AsString()
                .FromJson<StatusDataItem>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);

            var data = dataItem.Value.ToString();

            Console.WriteLine(data);
        }

        [TestMethod]
        public void GettopNPerfAnalysisViewGetPropTop0TestRequestBindTest()
        {
            var response = _browser.Get("/sdata/performance/topNPerfAnalysisView/performanceView_0.ObjectName", with =>
            {
                with.HttpRequest();
                with.Query("sort", "-value,-modificationTime");
                //with.Query("pagesize", "100");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response
                .Body
                .AsString()
                .FromJson<StatusDataItem>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);

            var data = dataItem.Value.ToString();

            Console.WriteLine(data);
        }

        [TestMethod]
        public void GettopNPerfAnalysisViewGetPropTopTestRequestBindTest()
        {
            var response = _browser.Get("/sdata/performance/topNPerfAnalysisView/performanceView.ObjectName", with =>
            {
                with.HttpRequest();
                with.Query("sort", "-value,-modificationTime");
                with.Query("pagesize", "100");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response
                .Body
                .AsString()
                .FromJson<StatusDataItem>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);

            var data = dataItem.Value.ToString();

            Console.WriteLine(data);
        }

        [TestMethod]
        public void GettopNPerfAnalysisViewGetPropTopMultivalueTestRequestBindTest()
        {
            var response =
                _browser.Get(
                    "/sdata/performance/topNPerfAnalysisView/performanceView.ObjectName,performanceView.fullName",
                    with =>
                    {
                        with.HttpRequest();
                        with.Query("sort", "-value,-modificationTime");
                        //with.Query("pagesize", "100");
                    });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response
                .Body
                .AsString()
                .FromJson<StatusDataItem>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);

            var data = dataItem.Value.ToString();

            Console.WriteLine(data);
        }

        [TestMethod]
        public void GettopNPerfAnalysisViewGetPropTopMultiMixValueTestRequestBindTest()
        {
            var response =
                _browser.Get(
                    "/sdata/performance/topNPerfAnalysisView/performanceView.ObjectName,performanceView.fullName,analysisValue.median",
                    with =>
                    {
                        with.HttpRequest();
                        with.Query("sort", "-value,-modificationTime");
                        //with.Query("pagesize", "100");
                    });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response
                .Body
                .AsString()
                .FromJson<StatusDataItem>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);

            var data = dataItem.Value.ToString();

            Console.WriteLine(data);
        }

        [TestMethod]
        public void GettopNPerfAnalysisViewGetPropTopMultiMixTypeTestRequestBindTest()
        {
            var response = _browser.Get(
                "/sdata/performance/topNPerfAnalysisView/"
                    //+ "performanceView_2.ObjectName,performanceView_2.fullName,analysisValue.median"
                + "performanceView_11.displayName,analysisValue.median"
                , with =>
                {
                    with.HttpRequest();
                    with.Query("sort", "-value,-modificationTime");
                    //with.Query("pagesize", "100");
                });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response
                .Body
                .AsString()
                .FromJson<StatusDataItem>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);

            var data = dataItem.Value.ToString();

            Console.WriteLine(data);
        }

        [TestMethod]
        public void GettopNPerfAnalysisViewProblemTest()
        {
            var response = _browser.Get(
                "/sdata/performance/topNPerfAnalysisView/"
                    //+ "performanceView_2.ObjectName,performanceView_2.fullName,analysisValue.median"
                + "maintenanceCount"
                , with =>
                {
                    with.HttpRequest();
                    with.Query("sort", "-value,-modificationTime");
                    with.Query("title", "CPU Usage");
                    with.Query("serviceName", "CpuLoaded");
                    with.Query("unit", "%");
                    with.Query("replace", ":PROCESSOR.*");

                    //with.Query("pagesize", "100");
                });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response
                .Body
                .AsString()
                .FromJson<StatusDataItem>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);

            var data = dataItem.Value.ToString();

            Console.WriteLine(data);
        }

        [TestMethod]
        public void  DoubleFormatTest()
        {
            object propValue = 3.234324;
            //double propValue = 3.2324324;
            //int propValue = 3;
            Console.Write(propValue);
            var num = propValue.ToString().ParseOrDefault<double>();
            propValue = num.ToString("0.#").ParseOrDefault(num);

            Console.WriteLine("= {0}", propValue);
        }

        [TestMethod]
        public void GettopNPerfAnalysisViewValueFormatTest()
        {
            var response = _browser.Get(
                "/sdata/performance/topNPerfAnalysisView"
                //+"performanceView_2.ObjectName,performanceView_2.fullName,performanceView_2.Value"
                //+ "maintenanceCount"
                //+ "performanceView_2.Value"
                , with =>
                {
                    with.HttpRequest();
                    with.Query("sort", "-value,-modificationTime");
                    with.Query("title", "CPU Usage");
                    //with.Query("serviceName", "CpuLoaded");
                    with.Query("unit", "%");
                    with.Query("numFormat", "0.#");
                    with.Query("formula", "100-v");
                    //with.Query("replace", ":PROCESSOR.*");

                    //with.Query("pagesize", "100");
                });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response
                .Body
                .AsString()
                .FromJson<StatusDataItem>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);

            var data = dataItem.Value.ToString();

            Console.WriteLine(data);
        }

        [TestMethod]
        public void GettopNPerfAnalysisViewValueFormat2Test()
        {
            var response = _browser.Get(
                "/sdata/performance/topNPerfAnalysisView"
                //+"performanceView_2.ObjectName,performanceView_2.fullName,performanceView_2.Value"
                //+ "maintenanceCount"
                //+ "performanceView_2.Value"
                , with =>
                {
                    with.HttpRequest();
                    with.Query("sort", "-value,-modificationTime");
                    with.Query("title", "CPU Usage");
                    //with.Query("serviceName", "CpuLoaded");
                    //with.Query("unit", "%");
                    with.Query("objectName", @"""Free Space \(%\)""");
                    with.Query("numFormat", "0.#");
                    with.Query("formula", "100 - v");
                    //with.Query("replace", ":PROCESSOR.*");

                    //with.Query("pagesize", "100");
                });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response
                .Body
                .AsString()
                .FromJson<StatusDataItem>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);

            var data = dataItem.Value.ToString();

            Console.WriteLine(data);
        }
    } //ScomConfigTests
}
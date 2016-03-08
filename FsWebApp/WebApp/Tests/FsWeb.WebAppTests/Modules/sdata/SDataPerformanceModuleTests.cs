namespace FsWeb.WebAppTests
{
    #region

    using System;
    using System.CodeDom;
    using System.Collections.Generic;
    using System.Data.Entity.Core.Metadata.Edm;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsDashboard.Model.ViewModel;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;
    using FsWeb.Repository;
    using FsWeb.WebApp.Modules;
    using FsWeb.WebApp.Modules.Modules.Api;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using Nancy;
    using Nancy.Testing;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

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
            var dbPath = String.Empty;
            ;dbPath = Path.Combine("App_Data", "webAppConfig.db");
            dbPath = @"E:\WebApp\FsWebApp\App_Data\webAppDb.db";
            

            //if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo= new WebAppRepository(dbPath);
            
            _fsdbRepo = new FsDashboardRepository(_webAppRepo);
            var bootStrapper = new ConfigurableBootstrapper(
                w =>
                    {
                        w.Module<SDataPerformanceModule>();
                        w.Dependencies(_webAppRepo);
                        w.Dependencies(_fsdbRepo);
                        
                    }
                );
            Nancy.Json.JsonSettings.MaxJsonLength = int.MaxValue;
            _browser = new Browser(bootStrapper);
        }

        [TestMethod]
        public async Task GettopNPerfViewTest()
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
        public async Task GettopNPerfAnalysisViewTest()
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
        public async Task GettopNPerfAnalysisViewTestRequestBindTest()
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
        public async Task GettopNPerfAnalysisViewFilterTestRequestBindTest()
        {
            var response = _browser.Get("/sdata/performance/topNPerfAnalysisView", with =>
            {
                with.HttpRequest();
                with.Query("sort", "-value,-modificationTime");
                with.Query("pagesize", "100");
                with.Query("sourceConnector","netiq");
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
        public async Task GettopNPerfAnalysisViewFilterNullTestRequestBindTest()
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
        public async Task GettopNPerfAnalysisViewGetPropTestRequestBindTest()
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
        public async Task GettopNPerfAnalysisViewGetPropTop0TestRequestBindTest()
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
        public async Task GettopNPerfAnalysisViewGetPropTopTestRequestBindTest()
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
        public async Task GettopNPerfAnalysisViewGetPropTopMultivalueTestRequestBindTest()
        {
            var response = _browser.Get("/sdata/performance/topNPerfAnalysisView/performanceView.ObjectName,performanceView.fullName", with =>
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
        public async Task GettopNPerfAnalysisViewGetPropTopMultiMixValueTestRequestBindTest()
        {
            var response = _browser.Get("/sdata/performance/topNPerfAnalysisView/performanceView.ObjectName,performanceView.fullName,analysisValue.median", with =>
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
        public async Task GettopNPerfAnalysisViewGetPropTopMultiMixTypeTestRequestBindTest()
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
        public async Task GettopNPerfAnalysisViewProblemTest()
        {
            var response = _browser.Get(
                "/sdata/performance/topNPerfAnalysisView/"
                //+ "performanceView_2.ObjectName,performanceView_2.fullName,analysisValue.median"
                + "maintenanceCount"
                , with =>
                {
                    with.HttpRequest();
                    with.Query("sort", "-value,-modificationTime");
                    with.Query("title","CPU Usage");
                    with.Query("serviceName","CpuLoaded");
                    with.Query("unit","%");
                    with.Query("replace",":PROCESSOR.*");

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
        public async Task DoubleFormatTest()
        {
            object propValue = 3.234324;
            //double propValue = 3.2324324;
            //int propValue = 3;
            Console.Write(propValue);
            double num = propValue.ToString().ParseOrDefault<double>();
            propValue = num.ToString("0.#").ParseOrDefault(num);

            Console.WriteLine("= {0}", propValue);
        }


        [TestMethod]
        public async Task GettopNPerfAnalysisViewValueFormatTest()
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
                    with.Query("numFormat","0.#");
                    with.Query("formula","100-v");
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
        public async Task GettopNPerfAnalysisViewValueFormat2Test()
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

    }//ScomConfigTests
}
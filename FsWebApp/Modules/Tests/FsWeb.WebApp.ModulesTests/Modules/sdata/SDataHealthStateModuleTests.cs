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
    public class SDataHealthStateModuleTests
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
                    w.Module<SDataHealthStateModule>();
                    w.Dependencies(_webAppRepo);
                    w.Dependencies(_fsdbRepo);
                }
                );
            JsonSettings.MaxJsonLength = int.MaxValue;
            _browser = new Browser(bootStrapper);
        }

        [TestMethod]
        public void GettopNstateAnalysisView_GetJsonTest()
        {
            var response = _browser.Get("/sdata/healthstate/topNstateAnalysisView.json");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            //
            Console.WriteLine(response.Body.AsString());
            var returnString = response.Body.AsString();

            var dataItem = returnString.FromJson<StatusDataItem>();

            var data = dataItem.Value.ToString().FromJson<TopNHealthStateAnalysisView>();

            Console.WriteLine(data.TotalCount);
            foreach (var healthState in data.HealthStateView.Take(10))
            {
                Console.WriteLine(healthState.ToJsonNullIgnore());
            }
        }
        [Ignore]
        [TestMethod]
        public void GettopNstateAnalysisView_GetXmlTest()
        {
            var response = _browser.Get("/sdata/healthstate/topNstateAnalysisView.xml");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            //
            Console.WriteLine(response.Body.AsString());
            var returnString = response.Body.AsString();

            var dataItem = returnString.FromJson<StatusDataItem>();

            var data = dataItem.Value.ToString().FromJson<TopNHealthStateAnalysisView>();

            Console.WriteLine(data.TotalCount);
            foreach (var healthState in data.HealthStateView.Take(10))
            {
                Console.WriteLine(healthState.ToJsonNullIgnore());
            }
        }
        [TestMethod]
        public void GettopNstateAnalysisViewSortByTest()
        {
            var response = _browser.Get("/sdata/healthstate/topNstateAnalysisView", with =>
            {
                with.HttpRequest();
                with.Query("sort", "group,healthState");
                with.Query("pagesize", "100");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response
                .Body
                .AsString()
                .FromJson<StatusDataItem>();
            //Assert.AreEqual(true, opStatus.Status, opStatus.Message);

            var data = dataItem.Value.ToString().FromJson<TopNHealthStateAnalysisView>();

            Console.WriteLine(data.TotalCount);
            foreach (var healthState in data.HealthStateView.Take(10))
            {
                Console.WriteLine(healthState.ToJsonNullIgnore());
            }
        }
    } //ScomConfigTests
}
namespace FsWeb.WebAppTests
{
    #region

    using System;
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
            var dbPath = String.Empty;
            ;dbPath = Path.Combine("App_Data", "webAppConfig.db");
            dbPath = @"E:\WebApp\FsWebApp\App_Data\webAppDb.db";
            

            //if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo= new WebAppRepository(dbPath);
            
            _fsdbRepo = new FsDashboardRepository(_webAppRepo);
            var bootStrapper = new ConfigurableBootstrapper(
                w =>
                    {
                        w.Module<SDataHealthStateModule>();
                        w.Dependencies(_webAppRepo);
                        w.Dependencies(_fsdbRepo);
                        
                    }
                );
            Nancy.Json.JsonSettings.MaxJsonLength = int.MaxValue;
            _browser = new Browser(bootStrapper);
        }

        [TestMethod]
        public async Task GettopNstateAnalysisViewTest()
        {
            var response = _browser.Get("/sdata/healthstate/topNstateAnalysisView");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            //
            //Console.WriteLine(response.Body.AsString());


            var dataItem = response.Body.AsString().FromJson<StatusDataItem>();

            var data = dataItem.Value.ToString().FromJson<TopNHealthStateAnalysisView>();
            
            Console.WriteLine(data.TotalCount);
            foreach (var healthState in data.HealthStateView.Take(10))
            {
                Console.WriteLine(healthState.ToJsonNullIgnore());
            }
            
        }
        [TestMethod]
        public async Task GettopNstateAnalysisViewSortByTest()
        {
            var response = _browser.Get("/sdata/healthstate/topNstateAnalysisView", with =>
                                            {
                                                with.HttpRequest();
                                                with.Query("sort", "group,alertState");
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



    }//ScomConfigTests
}
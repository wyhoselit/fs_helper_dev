using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nancy;
using Nancy.Json;
using Nancy.Testing;

namespace FsWeb.WebApp.Modules.Modules.sdata.Tests
{
    [TestClass]
    public class SDataAlertModuleTests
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
                    w.Module<SDataAlertModule>();
                    w.Dependencies(_webAppRepo);
                    w.Dependencies(_fsdbRepo);
                }
                );
            JsonSettings.MaxJsonLength = int.MaxValue;
            _browser = new Browser(bootStrapper);
        }

        [TestMethod]
        public void SDataAlertModuleTest()
        {
            var response = _browser.Get("/sdata/alert/tv.json");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            //
            //Console.WriteLine(response.Body.AsString());


            var dataItem = response.Body.AsString().FromJson<StatusDataItem>();

            var data = dataItem.Value.ToString().FromJson<List<FsAlertView>>();

            Console.WriteLine(data.Count);
            foreach (var alertView in data.Take(10))
            {
                Console.WriteLine(alertView.ToJsonNullIgnore());
            }
        }

    }
}
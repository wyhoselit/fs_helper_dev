using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsWeb.WebApp.Modules.TstarTel.sdata;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CsQuery.ExtensionMethods;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;
using FsWeb.Models.ViewModels;
using FsWeb.Repository;
using FsWeb.Repository.Nagios.Helpers;
using Nancy;
using Nancy.Json;
using Nancy.Testing;

namespace FsWeb.WebApp.Modules.TstarTel.sdata.Tests
{
    [TestClass()]
    public class TstarTelSdataModulesTests
    {


        [TestMethod()]
        public void TstarTelSdataModulesEstoreTest()
        {
            var response = _browser.Get("/sdata/tstartel/estore.json", with =>
            {
                with.HttpRequest();
                with.Query("fields", "row,GroupByName,healthState,healthStateColor,displayname,monitorName,updateTimeDisplay,modificationTime,isAvailableColor,url");
                with.Query("pagesize", "10");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response.Body
                                    .AsString()
                                    ?.FromJson<StatusDataItem>();
            var data = dataItem?.Value.ToString();
            //Console.WriteLine(data);

            var dataDic = data.FromJson<TopNAnalysisView>();

            //Console.WriteLine(dataDic.ToJson());
            var array = dataDic.TopNArray.To2DArrayString();

            Console.WriteLine(array.ToJson());
        }
        [TestMethod()]
        public void TstarTelSdataModulesPosFosFormatFieldsTest()
        {
            var response = _browser.Get("/sdata/tstartel/posfos.json", with =>
            {
                with.HttpRequest();
                //with.Query("fields", "row,GroupByName,healthState,healthStateColor,displayname,monitorName,updateTimeDisplay,modificationTime,isAvailableColor,url");
                with.Query("pagesize", "10");
            });
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var dataItem = response.Body
                                            .AsString()
                                            ?.FromJson<StatusDataItem>();
            var data = dataItem?.Value.ToString();
            //Console.WriteLine(data);

            var dataDic = data.FromJson<TopNAnalysisView>();

            //Console.WriteLine(dataDic.ToJson());
            var array = dataDic.TopNArray.To2DArrayString();

            Console.WriteLine(array.ToJson());
        }

        [TestMethod()]
        public void TstarTelSdataModulesCpuTest()
        {
            var response = _browser.Get("/sdata/tstartel/cpu.json");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            //
            Console.WriteLine(response.Body.AsString());

            var dataItem = response.Body
                                            .AsString()
                                            ?.FromJson<StatusDataItem>();

            var data = dataItem?.Value.ToString();
            var dataDic = data.FromJson<TopNAnalysisView>();

            Console.WriteLine(dataDic.ToJson());
            var array = dataDic.TopNArray.To2DArrayString();

            Console.WriteLine(array.ToJsonNullIgnore());
        }



        private static void SaveNagiosConfig()
        {
            var nagiosConfig = new NagiosConnectorConfigView
            {
                Active = true,
                MysqlServer = "10.2.10.60",
                MysqlDatabase = "nagios",
                MysqlPort = 3306,
                MysqlUsername = "nagios",
                MysqlPassword = "nagios",
                CollectPerformance = true,
                CollectHealthState = true
            };
            if (nagiosConfig.IsComplete())
            {
                _webAppRepo.SaveNagiosConfiguration(nagiosConfig);
            }
        }

        private static IWebAppRepository _webAppRepo;

        private static IFsDashboardRepository _fsdbRepo;

        private Browser _browser;
        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = String.Empty;
            ;
            dbPath = Path.Combine("App_Data", "webAppConfig.db");
            // dbPath = @"E:\WebApp\FsWebApp\App_Data\webAppDb.db";

            if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppRepository(dbPath);

            SaveNagiosConfig();



            _fsdbRepo = new FsDashboardRepository(_webAppRepo);
            var fsRepoConfig = _webAppRepo.GetFsDashboardConfig();
            fsRepoConfig["AutoUpdateCache"] = false.ToString();
            _webAppRepo.SaveFsDashboardConfig(fsRepoConfig);

            _fsdbRepo.Configuration.AutoUpdateCache = false;
            var bootStrapper = new ConfigurableBootstrapper(
                w =>
                {
                    w.Module<TstarTelSdataModules>();
                    w.Dependencies(_webAppRepo);
                    w.Dependencies(_fsdbRepo);
                });
            JsonSettings.MaxJsonLength = int.MaxValue;
            _browser = new Browser(bootStrapper
                         , defaults: to => to.Accept("application/json"));
        }

    }
}
using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsWeb.WebApp.Modules.Fpg.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;

namespace FsWeb.WebApp.Modules.Fpg.Extensions.Tests
{
    [TestClass()]
    public class FpgExtensionsTests
    {
        private static IWebAppRepository _webAppRepo;

        private static IFsDashboardRepository _fsdbRepo;

        //private Browser _browser;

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
            //var bootStrapper = new ConfigurableBootstrapper(
            //    w =>
            //    {
            //        w.Module<SdataFpgModule>();
            //        w.Dependencies(_webAppRepo);
            //        w.Dependencies(_fsdbRepo);
            //    });
            //JsonSettings.MaxJsonLength = int.MaxValue;
            //_browser = new Browser(bootStrapper);
        }


        [TestMethod()]
        public void ToWinRtDataTableFormatTest()
        {
            var filter = new FsDbPerformanceFilter()
            {
                MonitorName = "winrt"
            };

            var perfView = _fsdbRepo
                .GetFsPerformanceViews(filter)
                ;
            var config = new ApiRequestConfig()
            {
                OnLineColor = "Green",
                OffLineColor = "Red",
                //Sort = "alertState,-modificationTime"
                Fields = "displayName,alertState,step 1".Split(",")
            };
            var winrtFormat = perfView.AsQueryable().ToWinRtDataTableFormat(config);

            Console.WriteLine(winrtFormat.ToJson());
        }
    }
}
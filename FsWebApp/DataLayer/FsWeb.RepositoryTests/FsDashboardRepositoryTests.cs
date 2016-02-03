using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsWeb.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FsWeb.Repository.Tests
{
    using System.IO;

    using Foreshow.Helper;

    using FsDashboard.Repository.Models;
    using FsDashboard.Repository.Models.ViewModel;

    using FsWeb.Models;
    using FsWeb.Repository.Helpers.FsDashboard;

    using MySql.Data.Entity;

    [TestClass()]
    public class FsDashboardRepositoryTests
    {
        private static IWebAppRepository _webAppRepo;

        private static IFsDashboardRepository _fsDashboardRepo;
        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppConfig.db");
            if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppRepository(dbPath);

            if (File.Exists(_webAppRepo.ToDashboardConfiguration().SQLiteCachePath)) File.Delete(_webAppRepo.ToDashboardConfiguration().SQLiteCachePath);

           
            var nagiosConnector = new NagiosConnectorConfiguration
                                      {
                                          Active = true,
                                          //CacheFolder = _webAppRepo.Configuration.WebAppCachePath.GetFolder(),
                                          CacheDatabaseMinute = 2,
                                          Database = "nagios",
                                          Server = "localhost",
                                          Port = 3306,
                                          UserName = "nagios",
                                          Password = "nagios"
                                      };
            _webAppRepo.SaveNagiosConfiguration(nagiosConnector);
            _fsDashboardRepo = new FsDashboardRepository(_webAppRepo);
        }

        [TestMethod]
        public async Task GetFsDashboardStateTest()
        {
            TopNHealthStateAnalysisView stateAnalysisViews = _fsDashboardRepo.GetTopNHealthStateAnalysisView();
        
            Assert.AreNotEqual(0, stateAnalysisViews.TotalCount);
            Console.WriteLine(stateAnalysisViews.TotalCount);
        }

        [TestMethod]
        public async Task GetFsDbHealthStateListTest()
        {
            FsDbHealthStateList stateList = _fsDashboardRepo.GetFsDbHealthStateList(new List<FsDbHealthStateFilter>());
        
            Assert.AreNotEqual(0, stateList.Count);

            foreach (var state in stateList.Take(10))
            {
                Console.WriteLine(state.ToJsonNullIgnore());
            }
        }

        [TestMethod]
        public async Task GetFsHealthStateViewTest()
        {
            var filters = new List<FsDbHealthStateFilter>();

            List<FsHealthStateView> stateView = _fsDashboardRepo.GetFsHealthStateViews(filters);

            Assert.AreNotEqual(0, stateView.Count);

            foreach (var state in stateView.Take(10))
            {
                Console.WriteLine(state.ToJsonNullIgnore());
            }
        }
    }
}

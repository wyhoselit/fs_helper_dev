using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsWeb.Models;
using FsWeb.Repository;
using FsWeb.Repository.Helpers.FsDashboard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.RepositoryTests.ExtraData
{
    [TestClass]
    public class FsDashboardRepositoryExtraDataTests
    {
        private static IWebAppRepository _webAppRepo;

        private static IFsDashboardRepository _fsDashboardRepo;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "ExtraDataConfig.db");
            if (File.Exists(dbPath))
            {
                File.Delete(dbPath);
            }
            _webAppRepo = new WebAppRepository(dbPath);

            if (File.Exists(_webAppRepo.ToDashboardConfiguration().SQLiteCachePath))
            {
                File.Delete(_webAppRepo.ToDashboardConfiguration().SQLiteCachePath);
            }
            _webAppRepo.SaveExtraDataConnectorSetting(new GeneralConnectorConfiguation
            {
                Active = false,
                Config = "http://d1.foreshow.com.tw/fswebapp/extra/perfExtra.csv"
            });

            _webAppRepo.SaveExtraDataConnectorSetting(new GeneralConnectorConfiguation
            {
                Active = true,
                Config = "http://d1.foreshow.com.tw/fswebapp/extra/healthExtra.csv"
            });


            _webAppRepo.SaveExtraDataConnectorSetting(new GeneralConnectorConfiguation
            {
                Active = false,
                Config = @"E:\Temp\healthExtra.csv"
            });


            _webAppRepo.SaveExtraDataConnectorSetting(new GeneralConnectorConfiguation
            {
                Active = true,
                Config = @"E:\Temp\perfExtra.csv"
            });
            _fsDashboardRepo = new FsDashboardRepository(_webAppRepo);
        }

        [TestMethod]
        public void GetAllExtraDataTest()
        {
            var extraData = _fsDashboardRepo.GetAllExtraDataList();
            Assert.AreNotEqual(0, extraData.Count);
            Console.WriteLine($"# of Extra Data={extraData.Count}");
            extraData
                .Take(10)
                .ToList()
                .ForEach(x => Console.WriteLine(x.ToJsonNullIgnore()));
        }
    }
}

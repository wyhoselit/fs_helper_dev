using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsWeb.Repository.Helpers.FsDashboard;
using FsWeb.Repository.Netiq.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FsWeb.Repository.Netiq.Helpers.Tests
{
    using Foreshow.Helper;
    using Foreshow.Helper.Repository.Model;

    using FsHelper.Netiq.Model;

    using FsWeb.Models;

    using FSHelper.Scom.Model;

    [TestClass()]
    public class NetiqEngineTests
    {

        private NetiqEngine _netiqEngine;
        private static IWebAppRepository _webAppRepo;

        private static IFsDashboardRepository _fsDashboardRepo;

        [TestInitialize]
        public void TestInit()
        {
           
        var dbSetting = new DbSetting()
            {
                DataSource = ".",
                Database = "QdbDemo",
                IntegratedSecuity = false,
                UserName = "dashboard",
                Password = "dashboard"
            };
            var config = new NetiqConfiguration(dbSetting);

            _netiqEngine = new NetiqEngine(config);

            var dbPath = Path.Combine("App_Data", "webAppConfig.db");
            if (File.Exists(dbPath))
            {
                File.Delete(dbPath);
            }
            _webAppRepo = new WebAppRepository(dbPath);

            if (File.Exists(_webAppRepo.ToDashboardConfiguration().SQLiteCachePath))
            {
                File.Delete(_webAppRepo.ToDashboardConfiguration().SQLiteCachePath);
            }
            var netiqConnector = new NetiqConnectorConfiguration
            {
                Active = true,
                NetiqDbDataSource = ".",
                NetiqDbDatabase = "QDBFPG",
                NetiqDbIntegratedSerurity = false,
                NetiqDbUsername = "dashboard",
                NetiqDbPassword = "dashboard",
                CollectPerformance = true
            };
            _webAppRepo.SaveNetiqConnectorConfig(netiqConnector);

            _fsDashboardRepo = new FsDashboardRepository(_webAppRepo);

        }

        [TestMethod]
        public async Task GetFsDashboardPerfTest()
        {
            var perfAnalysisView = _fsDashboardRepo.GetFsPerformanceViews();

            //Assert.AreNotEqual(0, perfAnalysisView.TotalCount);
            //Console.WriteLine(perfAnalysisView.TotalCount);
            Console.WriteLine(perfAnalysisView.Count);
        }

        [TestMethod]
        public void GetAllPerformanceDataTest()
        {
            var perfData = _netiqEngine.GetAllPerformance();
            Assert.AreNotEqual(0, perfData.Count);
            Console.WriteLine("PerfData State: " + perfData.Count);
            foreach (var perf in perfData
                                                    .Take(10))
            {
                Console.WriteLine(perf.ToJsonNullIgnore());
            }
        }

        //[TestMethod]
        //public async Task NetiqAutoMapperTest()
        //{
        //    var connector = new NetiqConnectorConfiguration()
        //    {
        //        NetiqDbDataSource = ".",
        //        NetiqDbDatabase = "QDBdemo",
        //        NetiqDbIntegratedSerurity = false,
        //        NetiqDbUsername = "dashboard",
        //        NetiqDbPassword = "dashboard".Encrypt()
        //    };
        //    var netiqConfigFromConnector =
        //        NetiqAutoMapperConfig.Mapper.Map<NetiqConnectorConfiguration, NetiqConfiguration>(connector);
        //    Console.WriteLine("Netiq Config: ".Add(netiqConfigFromConnector.ToJsonNullIgnore()));

        //    Assert.AreEqual(connector.NetiqDbDataSource, netiqConfigFromConnector.NetiqDb.DataSource);
        //    Assert.AreEqual(
        //        connector.NetiqDbPassword.Decrypt(),
        //        netiqConfigFromConnector.NetiqDb.Password);

        //    var netiqConnectorFromConfig =
        //        NetiqAutoMapperConfig.Mapper.Map<NetiqConfiguration, NetiqConnectorConfiguration>(
        //            netiqConfigFromConnector);
        //    Console.WriteLine("NetiqConnector: ".Add(netiqConnectorFromConfig.ToJsonNullIgnore()));
        //    Assert.AreEqual(connector.NetiqDbPassword, netiqConnectorFromConfig.NetiqDbPassword);


        //}
        
    }
}

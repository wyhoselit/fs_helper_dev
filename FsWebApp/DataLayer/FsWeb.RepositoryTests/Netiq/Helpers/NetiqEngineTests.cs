using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

        [TestMethod]
        public async Task NetiqAutoMapperTest()
        {
            var connector = new NetiqConnectorConfiguration()
                                {
                                    NetiqDbDataSource = ".",
                                    NetiqDbDatabase = "QDBdemo",
                                    NetiqDbIntegratedSerurity = false,
                                    NetiqDbUsername = "dashboard",
                                    NetiqDbPassword = "dashboard".Encrypt()
                                };
            var netiqConfigFromConnector =
                NetiqAutoMapperConfig.Mapper.Map<NetiqConnectorConfiguration, NetiqConfiguration>(connector);
            Console.WriteLine("Netiq Config: ".Add(netiqConfigFromConnector.ToJsonNullIgnore()));

            Assert.AreEqual(connector.NetiqDbDataSource, netiqConfigFromConnector.NetiqDb.DataSource);
            Assert.AreEqual(
                connector.NetiqDbPassword.Decrypt(),
                netiqConfigFromConnector.NetiqDb.Password);

            var netiqConnectorFromConfig =
                NetiqAutoMapperConfig.Mapper.Map<NetiqConfiguration, NetiqConnectorConfiguration>(
                    netiqConfigFromConnector);
            Console.WriteLine("NetiqConnector: ".Add(netiqConnectorFromConfig.ToJsonNullIgnore()));
            Assert.AreEqual(connector.NetiqDbPassword, netiqConnectorFromConfig.NetiqDbPassword);

        
        }
}
}

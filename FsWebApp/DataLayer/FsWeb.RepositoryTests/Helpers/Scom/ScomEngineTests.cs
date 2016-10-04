namespace FsWeb.RepositoryTests.Helpers.Scom
{
    #region

    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository.Model;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;
    using FsWeb.Repository.Nagios.Helpers;
    using FsWeb.Repository.Scom.Helpers;

    using FSHelper.Nagios.Model;
    using FSHelper.Scom.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    ///     Summary description for ScomEngineTests
    /// </summary>
    [TestClass]
    public class ScomEngineTests
    {
        
        private ScomEngine _scomEngine;

        [TestInitialize]
        public void TestInit()
        {
            var dbSetting = new DbSetting()
            {
                DataSource = ".",
                Database = "OperationsManagerTrend",
                IntegratedSecuity = false,
                UserName = "dashboard",
                Password = "dashboard"
            };
            var scomConfig = new ScomConfiguration(dbSetting);

            _scomEngine = new ScomEngine(scomConfig);
        }

        [TestMethod]
        public void GetAllScomPerformanceDataTest()
        {
            var perfData = _scomEngine.GetAllScomPerformance();
            Assert.AreNotEqual(0, perfData.Count);
            Console.WriteLine("PerfData State: " + perfData.Count);
            foreach (var perf in perfData
                                                    .Take(10))
            {
                Console.WriteLine(perf.ToJsonNullIgnore());
            }
        }


        //[TestMethod]
        //public void ScomAutoMapper_IsValidsTests()
        //{
        //    ScomAutoMapperConfig.Mapper.ConfigurationProvider.AssertConfigurationIsValid();
        //}



        //[TestMethod]
        //public async Task ScomAutoMapperTest()
        //{
        //    var scomConnector = new ScomConnectorConfiguration()
        //                       {
        //                           ScomDbDataSource = ".",
        //                           ScomDbDatabase = "OperationsManagerTrend",
        //                           ScomDbIntegratedSerurity = false,
        //                           ScomDbUsername = "dashboard",
        //                           ScomDbPassword = "dashboard".Encrypt()
        //                       };

        //    //Console.WriteLine("scomConnector:" + scomView.ToJsonNullIgnore());

        //    //var scomConnector =
        //    //    ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfigView, ScomConnectorConfiguration>(scomView);
        //    //Console.WriteLine("scomConnector: ".Add(scomConnector.ToJsonNullIgnore()));

        //    //Assert.AreEqual(scomView.ScomDbDataSource, scomConnector.ScomDbDataSource);
        //    //Assert.AreEqual(
        //    //    scomView.ScomDbPassword,
        //    //    scomConnector.ScomDbPassword.Decrypt(scomConnector.ScomDbDataSource));

        //    var scomConfigFromConnector =
        //        ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfiguration, ScomConfiguration>(scomConnector);
        //    Console.WriteLine("ScomConfig: ".Add(scomConfigFromConnector.ToJsonNullIgnore()));

        //    Assert.AreEqual(scomConnector.ScomDbDataSource, scomConfigFromConnector.ScomDb.DataSource);
        //    Assert.AreEqual(
        //        scomConnector.ScomDbPassword.Decrypt(),
        //        scomConfigFromConnector.ScomDb.Password);

        //    var scomConnectorFromConfig =
        //        ScomAutoMapperConfig.Mapper.Map<ScomConfiguration, ScomConnectorConfiguration>(scomConfigFromConnector);
        //    Console.WriteLine("ScomConnector: ".Add(scomConnectorFromConfig.ToJsonNullIgnore()));

        //    Assert.AreEqual(scomConnectorFromConfig.ScomDbDataSource, scomConnector.ScomDbDataSource);
        //    Assert.AreEqual(scomConnectorFromConfig.ScomDbPassword, scomConnector.ScomDbPassword);

        //    //var scomConfigFromConnectorView =
        //    //    ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfigView, ScomConfiguration>(scomView);
        //    //Console.WriteLine("ScomConfig: ".Add(scomConfigFromConnectorView.ToJsonNullIgnore()));

        //    //Assert.AreEqual(scomView.ScomDbDataSource, scomConfigFromConnectorView.ScomDb.DataSource);
        //    //Assert.AreEqual(scomView.ScomDbPassword, scomConfigFromConnectorView.ScomDb.Password);

        //    //var scomConnectorViewFromConfig =
        //    //    ScomAutoMapperConfig.Mapper.Map<ScomConfiguration, ScomConnectorConfigView>(scomConfigFromConnectorView);
        //    //Console.WriteLine("scomConnectorViewFromConfig: ".Add(scomConnectorViewFromConfig.ToJsonNullIgnore()));

        //    //Assert.AreEqual(scomView.ScomDbDataSource, scomConnectorViewFromConfig.ScomDbDataSource);
        //    //Assert.AreEqual(scomView.ScomDbPassword, scomConnectorViewFromConfig.ScomDbPassword);
        //}
    }
}